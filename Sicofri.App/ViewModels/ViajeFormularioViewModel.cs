using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Pedidos;
using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Programar o modificar un viaje: fecha, de 1 a 3 encargados y los pedidos que lleva.
/// Solo se ofrecen pedidos Armados libres (o ya de este viaje) que no se entregan antes de la fecha del viaje.
/// </summary>
public partial class ViajeFormularioViewModel : ViewModelBase, IQueryAttributable
{
    // Mismos limites que ViajeService de la API.
    private const int MinimoEncargados = 1;
    private const int MaximoEncargados = 3;

    /// <summary>
    /// La API devuelve como maximo 100 por pagina; alcanza para los pedidos Armados de Calimar.
    /// </summary>
    private const int MaximoPedidosArmados = 100;

    private readonly IViajeService _viajes;
    private readonly IPedidoService _pedidos;

    private int? _idViaje;
    private bool _cargado;
    private bool _listo;

    /// <summary>
    /// Todos los pedidos que podrian ir en este viaje, sin filtrar por fecha.
    /// </summary>
    private List<PedidoResumenDto> _candidatos = new();

    public ViajeFormularioViewModel(IViajeService viajes, IPedidoService pedidos, INavegacionService navegacion)
        : base(navegacion)
    {
        _viajes = viajes;
        _pedidos = pedidos;

        Titulo = "Programar viaje";
        TextoBotonGuardar = "Programar viaje";
        TextoEncargados = string.Empty;
        AvisoPedidos = string.Empty;
        MensajeError = string.Empty;
        FechaViaje = DateTime.Today;
    }

    public ObservableCollection<EmpleadoSeleccionable> Empleados { get; } = new();
    public ObservableCollection<PedidoSeleccionable> Pedidos { get; } = new();

    public DateTime Hoy => DateTime.Today;

    [ObservableProperty]
    public partial string Titulo { get; set; }

    [ObservableProperty]
    public partial string TextoBotonGuardar { get; set; }

    [ObservableProperty]
    public partial DateTime? FechaViaje { get; set; }

    /// <summary>"2 seleccionado(s), maximo 3".</summary>
    [ObservableProperty]
    public partial string TextoEncargados { get; set; }

    [ObservableProperty]
    public partial bool EncargadosExcedidos { get; set; }

    [ObservableProperty]
    public partial bool SinPedidos { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneAvisoPedidos))]
    public partial string AvisoPedidos { get; set; }

    public bool TieneAvisoPedidos => !string.IsNullOrEmpty(AvisoPedidos);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    //Carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idViaje", out var valor) && valor is int idViaje)
            _idViaje = idViaje;
    }//Fin del metodo ApplyQueryAttributes

    public async Task AlAparecerAsync()
    {
        if (_cargado)
            return;

        await EjecutarAsync(async () =>
        {
            var tareaEmpleados = _viajes.ObtenerEmpleadosAsync();
            var tareaPedidos = _pedidos.BuscarAsync(EstadoPedido.Armado, null, 1, MaximoPedidosArmados);
            await Task.WhenAll(tareaEmpleados, tareaPedidos);

            // Al modificar: lo que ya tiene el viaje viene marcado.
            ViajeDto? viaje = _idViaje is int id ? await _viajes.ObtenerAsync(id) : null;
            var encargadosActuales = viaje?.Encargados.Select(e => e.IdUsuario).ToHashSet() ?? new HashSet<int>();
            var pedidosActuales = viaje?.Pedidos.Select(p => p.IdPedido).ToHashSet() ?? new HashSet<int>();

            if (viaje is not null)
            {
                Titulo = $"Modificar {viaje.Numero}";
                TextoBotonGuardar = "Guardar cambios";
                FechaViaje = viaje.Fecha.ToDateTime(TimeOnly.MinValue);
            }

            foreach (var empleado in await tareaEmpleados)
            {
                var item = new EmpleadoSeleccionable(empleado.IdUsuario, empleado.Nombre)
                {
                    Seleccionado = encargadosActuales.Contains(empleado.IdUsuario)
                };
                item.PropertyChanged += AlCambiarEmpleado;
                Empleados.Add(item);
            }

            // Pedidos Armados libres, o que ya son de este viaje.
            _candidatos = (await tareaPedidos).Elementos
                .Where(p => p.IdViaje is null || p.IdViaje == _idViaje)
                .OrderBy(p => p.FechaEntrega)
                .ToList();

            ConstruirPedidos(pedidosActuales);
            ActualizarTextoEncargados();

            _cargado = true;
            _listo = true;
        });
    }//Fin del metodo AlparecerAsync

    //Encargados

    /// <summary>
    /// Se ejecuta cada vez que se marca o desmarca la casilla de un empleado.
    /// </summary>
    private void AlCambiarEmpleado(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EmpleadoSeleccionable.Seleccionado))
        {
            MensajeError = string.Empty;
            ActualizarTextoEncargados();
        }
    }//Fin del metodo AlCambiarEmpleado

    private void ActualizarTextoEncargados()
    {
        int cantidad = Empleados.Count(e => e.Seleccionado);
        EncargadosExcedidos = cantidad > MaximoEncargados;
        TextoEncargados = EncargadosExcedidos
            ? $"Seleccionó {cantidad}: el máximo es {MaximoEncargados} encargados."
            : $"{cantidad} seleccionado(s), máximo {MaximoEncargados}.";
    }//Fin del metodo ActualizarTextoEncargados

    //Pedidos

    /// <summary>
    /// Arma la lista de pedidos para la fecha del viaje: la API no acepta pedidos que se
    /// entregan antes del viaje. Conserva marcados los que sigan siendo validos.
    /// </summary>
    private void ConstruirPedidos(HashSet<int> marcados)
    {
        var fecha = DateOnly.FromDateTime(FechaViaje ?? DateTime.Today);
        int quitados = 0;

        Pedidos.Clear();
        foreach (var pedido in _candidatos)
        {
            if (pedido.FechaEntrega < fecha)
            {
                if (marcados.Contains(pedido.IdPedido))
                    quitados++;
                continue;
            }

            Pedidos.Add(new PedidoSeleccionable(pedido) { Seleccionado = marcados.Contains(pedido.IdPedido) });
        }

        SinPedidos = Pedidos.Count == 0;
        AvisoPedidos = quitados > 0
            ? $"Se quitaron {quitados} pedido(s) que se entregan antes de la fecha del viaje."
            : string.Empty;
    }//Fin del metodo ConstruirPedidos

    partial void OnFechaViajeChanged(DateTime? value)
    {
        MensajeError = string.Empty;

        if (!_listo)
            return;

        var marcados = Pedidos.Where(p => p.Seleccionado).Select(p => p.Pedido.IdPedido).ToHashSet();
        ConstruirPedidos(marcados);
    }//Fin del metodo OnFechaViajeChanged

    //Guardar

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;

        var idsEncargados = Empleados.Where(e => e.Seleccionado).Select(e => e.IdUsuario).ToList();
        var idsPedidos = Pedidos.Where(p => p.Seleccionado).Select(p => p.Pedido.IdPedido).ToList();

        var errores = new List<string>();

        if (FechaViaje is null)
            errores.Add("Seleccione la fecha del viaje.");
        else if (FechaViaje.Value.Date < DateTime.Today)
            errores.Add("La fecha del viaje no puede ser una fecha pasada.");

        if (idsEncargados.Count < MinimoEncargados)
            errores.Add("Seleccione al menos un empleado encargado.");
        else if (idsEncargados.Count > MaximoEncargados)
            errores.Add($"El viaje puede tener máximo {MaximoEncargados} encargados.");

        if (idsPedidos.Count == 0)
            errores.Add("Seleccione al menos un pedido.");

        if (errores.Count > 0)
        {
            MensajeError = "Revise lo siguiente:\n• " + string.Join("\n• ", errores);
            return;
        }

        var fecha = DateOnly.FromDateTime(FechaViaje!.Value);

        await EjecutarAsync(async () =>
        {
            if (_idViaje is int id)
            {
                var viaje = await _viajes.ActualizarAsync(id, new ActualizarViajeRequest(
                    Fecha: fecha, IdsEncargados: idsEncargados, IdsPedidos: idsPedidos));

                await Navegacion.MostrarMensajeAsync("Viaje actualizado",
                    $"Los cambios de {viaje.Numero} se guardaron.");

                await Navegacion.IrAAsync("..");
            }
            else
            {
                var viaje = await _viajes.CrearAsync(new CrearViajeRequest(
                    Fecha: fecha, IdsEncargados: idsEncargados, IdsPedidos: idsPedidos));

                await Navegacion.MostrarMensajeAsync("Viaje programado",
                    $"Se programó el viaje {viaje.Numero} para el {viaje.Fecha:dd/MM/yyyy} con {viaje.TotalPedidos} pedido(s).");

                await Navegacion.IrAAsync("../detalleviaje", new Dictionary<string, object>
                {
                    ["idViaje"] = viaje.IdViaje
                });
            }
        }, alError: mensaje => MensajeError = mensaje);
    }//Fin de GuardarAsync
}//Fin de la clase ViajeFormViewModel