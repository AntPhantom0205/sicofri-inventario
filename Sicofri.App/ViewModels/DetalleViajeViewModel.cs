using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Detalle de un viaje con su avance. Los botones dependen del estado y de quien mira:
/// modificar y eliminar (Programado), iniciar (Programado) y entregar (En curso).
/// </summary>
public partial class DetalleViajeViewModel : ViewModelBase, IQueryAttributable
{
    private readonly IViajeService _viajes;
    private readonly int? _idUsuarioActual;
    private readonly bool _esJefe;
    private readonly bool _esAdministrativo;
    private int? _idViaje;

    public DetalleViajeViewModel(IViajeService viajes, ISesionService sesion, INavegacionService navegacion)
        : base(navegacion)
    {
        _viajes = viajes;
        _idUsuarioActual = sesion.Actual?.IdUsuario;
        _esJefe = sesion.TieneRol(Rol.Jefe);
        _esAdministrativo = _esJefe || sesion.TieneRol(Rol.Secretaria);

        Titulo = "Viaje";
        TextoEncargados = string.Empty;
        TextoAvance = string.Empty;
        TextoInicio = string.Empty;
        TextoFin = string.Empty;
    }//Fin del constructor

    [ObservableProperty]
    public partial ViajeDto? Viaje { get; set; }

    public ObservableCollection<PedidoEnViajeItem> Pedidos { get; } = new();

    [ObservableProperty] public partial string Titulo { get; set; }
    [ObservableProperty] public partial string TextoEncargados { get; set; }
    [ObservableProperty] public partial string TextoAvance { get; set; }

    /// <summary>De 0 a 1, para la ProgressBar.</summary>
    [ObservableProperty] public partial double Progreso { get; set; }

    [ObservableProperty] public partial string TextoInicio { get; set; }
    [ObservableProperty] public partial string TextoFin { get; set; }

    [ObservableProperty] public partial bool PuedeIniciar { get; set; }
    [ObservableProperty] public partial bool PuedeModificar { get; set; }
    [ObservableProperty] public partial bool PuedeEliminar { get; set; }

    //Carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idViaje", out var valor) && valor is int idViaje)
            _idViaje = idViaje;
    }//Fin del metodo ApplyQueryAttributes

    /// <summary>
    /// Se recarga cada vez que aparece (por ejemplo, al volver de modificarlo).
    /// </summary>
    public async Task AlAparecerAsync()
    {
        if (_idViaje is not int id)
            return;

        await EjecutarAsync(async () => MostrarViaje(await _viajes.ObtenerAsync(id)));
    }//Fin del metodo AlAparecerAsync

    /// <summary>
    /// Muestra el viaje y decide que botones ve quien esta mirando.
    /// </summary>
    private void MostrarViaje(ViajeDto viaje)
    {
        Viaje = viaje;
        Titulo = viaje.Numero;

        bool esEncargado = viaje.Encargados.Any(e => e.IdUsuario == _idUsuarioActual);
        bool programado = viaje.Estado == EstadoViaje.Programado;
        bool enCurso = viaje.Estado == EstadoViaje.EnCurso;

        // Las mismas reglas que la API (ViajesController y ViajeService).
        PuedeModificar = programado && (_esAdministrativo || esEncargado);
        PuedeEliminar = programado && _esAdministrativo;
        PuedeIniciar = programado && (_esJefe || esEncargado);
        bool puedeEntregar = enCurso && (_esJefe || esEncargado);

        TextoEncargados = string.Join(", ", viaje.Encargados.Select(e => e.Nombre));
        TextoAvance = $"{viaje.PedidosEntregados} de {viaje.TotalPedidos} entregado(s) · {viaje.TotalKg:N2} kg";
        Progreso = viaje.TotalPedidos == 0 ? 0 : (double)viaje.PedidosEntregados / viaje.TotalPedidos;

        TextoInicio = viaje.FechaHoraInicio is DateTimeOffset inicio ? $"Salió: {inicio:dd/MM/yyyy HH:mm}" : string.Empty;
        TextoFin = viaje.FechaHoraFin is DateTimeOffset fin ? $"Terminó: {fin:dd/MM/yyyy HH:mm}" : string.Empty;

        Pedidos.Clear();
        foreach (var pedido in viaje.Pedidos)
            Pedidos.Add(new PedidoEnViajeItem(viaje.IdViaje, pedido, puedeEntregar && pedido.Estado == EstadoPedido.EnViaje));
    }//Fin del metodo MostrarViaje

    //Acciones

    [RelayCommand]
    private async Task IniciarAsync()
    {
        if (Viaje is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync("Iniciar viaje",
            $"¿Iniciar el viaje {Viaje.Numero}? Sus {Viaje.TotalPedidos} pedido(s) pasarán a «En viaje».");
        if (!confirmado)
            return;

        await EjecutarAsync(async () => MostrarViaje(await _viajes.IniciarAsync(Viaje.IdViaje)));
    }//Fin del metodo IniciarAsync

    [RelayCommand]
    private async Task EntregarAsync(PedidoEnViajeItem item)
    {
        if (Viaje is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync("Confirmar entrega",
            $"¿Marcar {item.Pedido.Numero} de {item.Pedido.Cliente} como entregado? Esta acción no se puede deshacer.");
        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            var viaje = await _viajes.EntregarPedidoAsync(Viaje.IdViaje, item.Pedido.IdPedido);
            MostrarViaje(viaje);

            if (viaje.Estado == EstadoViaje.Finalizado)
            {
                await Navegacion.MostrarMensajeAsync("Viaje finalizado",
                    $"Se entregó el último pedido. El viaje {viaje.Numero} quedó finalizado.");
            }
        });
    }//Fin del metodo EntregarAsync

    [RelayCommand]
    private Task ModificarAsync()
    {
        if (Viaje is null)
            return Task.CompletedTask;

        return Navegacion.IrAAsync("formularioviaje", new Dictionary<string, object>
        {
            ["idViaje"] = Viaje.IdViaje
        });
    }//Fin del metodo ModificarAsync

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (Viaje is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync("Eliminar viaje",
             $"¿Eliminar el viaje {Viaje.Numero}? Sus pedidos quedarán libres para otro viaje.",
             esPeligroso: true);
        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            await _viajes.EliminarAsync(Viaje.IdViaje);
            await Navegacion.MostrarMensajeAsync("Viaje eliminado", "Sus pedidos quedaron libres.");
            await Navegacion.IrAAsync("..");
        });
    }//Fin del metodo Eliminar
}//Fin de la clase DetalleViajeViewModel