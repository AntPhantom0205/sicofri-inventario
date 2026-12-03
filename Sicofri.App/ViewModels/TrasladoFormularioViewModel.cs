using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Helpers;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Productos;
using Sicofri.Shared.Dtos.Traslados;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Formulario para trasladar kilos de un lote a otra ubicacion.
/// - Desde la bitacora: se elige la ubicacion de origen y después el lote.
/// - Desde "Editar lote": recibe "idProducto" y el origen queda fijo.
/// </summary>
public partial class TrasladoFormularioViewModel : ViewModelBase, IQueryAttributable
{
    private readonly ITrasladoService _traslados;
    private readonly IProductoService _productos;
    private readonly IInventarioService _inventario;

    private int? _idProductoFijo;
    private bool _cargado;

    /// <summary>
    /// El lote que llega desde "Editar lote". Null si el origen se elige.
    /// </summary>
    private ProductoDto? _loteFijo;

    /// <summary>
    /// Las 6 ubicaciones, para armar las listas de origen y destino.
    /// </summary>
    private List<OpcionUbicacion> _todasLasUbicaciones = new();

    public TrasladoFormularioViewModel(ITrasladoService traslados, IProductoService productos,
        IInventarioService inventario, INavegacionService navegacion)
        : base(navegacion)
    {
        _traslados = traslados;
        _productos = productos;
        _inventario = inventario;

        TextoOrigenFijo = string.Empty;
        TextoDisponible = string.Empty;
        Cantidad = string.Empty;
        VistaPrevia = string.Empty;
        MensajeError = string.Empty;
    }//Fin del metodo constructor

    //Listas de los selectores

    public ObservableCollection<OpcionUbicacion> Origenes { get; } = new();
    public ObservableCollection<OpcionLote> Lotes { get; } = new();
    public ObservableCollection<OpcionUbicacion> Destinos { get; } = new();

    //Origen

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OrigenElegible))]
    public partial bool OrigenFijo { get; set; }

    public bool OrigenElegible => !OrigenFijo;

    [ObservableProperty]
    public partial string TextoOrigenFijo { get; set; }

    [ObservableProperty]
    public partial OpcionUbicacion? UbicacionOrigen { get; set; }

    [ObservableProperty]
    public partial OpcionLote? LoteSeleccionado { get; set; }

    /// <summary>
    /// Se muestra cuando la ubicacion de origen elegida no tiene lotes.
    /// </summary>
    [ObservableProperty]
    public partial bool SinLotes { get; set; }

    /// <summary>
    /// El lote que se va a trasladar, venga de donde venga.
    /// </summary>
    private ProductoDto? LoteOrigen => _loteFijo ?? LoteSeleccionado?.Lote;

    [ObservableProperty]
    public partial string TextoDisponible { get; set; }

    //Destino y cantidad

    [ObservableProperty]
    public partial OpcionUbicacion? UbicacionDestino { get; set; }

    [ObservableProperty]
    public partial string Cantidad { get; set; }

    [ObservableProperty]
    public partial string VistaPrevia { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    //Parametros y carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idProducto", out var valor) && valor is int idProducto)
            _idProductoFijo = idProducto;
    }//Fin del metodo ApplyQueryAttributes

    public async Task AlAparecerAsync()
    {
        if (_cargado)
            return;

        await EjecutarAsync(async () =>
        {
            var resumen = await _inventario.ObtenerResumenAsync();
            _todasLasUbicaciones = resumen
                .Select(u => new OpcionUbicacion(u.IdUbicacion, u.Nombre))
                .ToList();

            if (_idProductoFijo is int id)
            {
                // Viene de "Editar lote": el origen ya está decidido.
                var lote = await _productos.ObtenerAsync(id);
                _loteFijo = lote;
                OrigenFijo = true;
                TextoOrigenFijo = new OpcionLote(lote).ToString() + $"\nen {lote.NombreUbicacion}";
                ActualizarDestinos(lote.IdUbicacion);
                ActualizarDisponible();
            }
            else
            {
                foreach (var ubicacion in _todasLasUbicaciones)
                    Origenes.Add(ubicacion);
            }

            _cargado = true;
        });
    }//Fin del metodo AlAparecerAsync

    //Reacciones

    partial void OnUbicacionOrigenChanged(OpcionUbicacion? value)
    {
        if (value is not null)
            CargarLotesCommand.Execute(value);
    }//Fin del metodo OnUbicacionOrigenChanged

    partial void OnLoteSeleccionadoChanged(OpcionLote? value)
    {
        ActualizarDisponible();
        ActualizarVistaPrevia();
    }//Fin del metodo OnLoteSeleccionadoChanged

    partial void OnUbicacionDestinoChanged(OpcionUbicacion? value)
    {
        MensajeError = string.Empty;
        ActualizarVistaPrevia();
    }//Fin del metodo OnUbicacionDestinoChanged

    partial void OnCantidadChanged(string value)
    {
        // El error anterior ya no aplica: el usuario esta corrigiendo.
        MensajeError = string.Empty;
        ActualizarVistaPrevia();
    }//Fin del metodo OnCantidadChanged

    /// <summary>
    /// Al elegir el origen: se traen sus lotes y se arma la lista de destinos sin el.
    /// </summary>
    [RelayCommand]
    private async Task CargarLotesAsync(OpcionUbicacion origen)
    {
        LoteSeleccionado = null;
        Lotes.Clear();
        SinLotes = Lotes.Count == 0;

        // Si hay un solo lote, se elige solo.
        if (Lotes.Count == 1)
            LoteSeleccionado = Lotes[0];
        ActualizarDestinos(origen.IdUbicacion);

        await EjecutarAsync(async () =>
        {
            var lotes = await _productos.BuscarAsync(null, origen.IdUbicacion);
            foreach (var lote in lotes)
                Lotes.Add(new OpcionLote(lote));

            SinLotes = Lotes.Count == 0;
        });
    }//Fin del metodo CargarLotesAsync

    /// <summary>
    /// Todas las ubicaciones menos la de origen: no tiene sentido trasladar al mismo 
    /// lugar.
    /// </summary>
    private void ActualizarDestinos(int? idOrigen)
    {
        UbicacionDestino = null;
        Destinos.Clear();

        foreach (var ubicacion in _todasLasUbicaciones.Where(u => u.IdUbicacion != idOrigen))
            Destinos.Add(ubicacion);
    }//Fin del metodo ActualizarDestinos

    private void ActualizarDisponible()
    {
        var lote = LoteOrigen;
        TextoDisponible = lote is null ? string.Empty : $"Disponible: {lote.Cantidad:N2} kg";
    }//Fin del metodo ActualizarDisponible

    /// <summary>
    /// Explica en palabras como quedan las dos ubicaciones.
    /// </summary>
    private void ActualizarVistaPrevia()
    {
        var lote = LoteOrigen;

        if (lote is null || UbicacionDestino is null
            || !Kilos.IntentarLeer(Cantidad, out decimal cantidad)
            || cantidad <= 0 || cantidad > lote.Cantidad)
        {
            VistaPrevia = string.Empty;
            return;
        }

        decimal resto = lote.Cantidad - cantidad;

        VistaPrevia = resto == 0
            ? $"Se moverán los {cantidad:N2} kg a {UbicacionDestino.Nombre}. En {lote.NombreUbicacion} ya no quedará de este lote."
            : $"Quedarán {resto:N2} kg en {lote.NombreUbicacion} y pasarán {cantidad:N2} kg a {UbicacionDestino.Nombre}.";
    }

    //Acciones

    /// <summary>
    /// Pone en la cantidad todo lo disponible del lote.
    /// </summary>
    [RelayCommand]
    private void UsarTodo()
    {
        if (LoteOrigen is ProductoDto lote)
            Cantidad = Kilos.ATexto(lote.Cantidad);
    }//Fin del metodo UsarTodo

    [RelayCommand]
    private async Task TrasladarAsync()
    {
        MensajeError = string.Empty;

        var errores = Validar(out decimal cantidad);
        if (errores.Count > 0)
        {
            MensajeError = "Revise lo siguiente:\n• " + string.Join("\n• ", errores);
            return;
        }

        var lote = LoteOrigen!;
        var destino = UbicacionDestino!;

        await EjecutarAsync(async () =>
        {
            await _traslados.TrasladarAsync(new CrearTrasladoRequest(
                IdProducto: lote.IdProducto,
                IdUbicacionDestino: destino.IdUbicacion!.Value,
                Cantidad: cantidad));

            await Navegacion.MostrarMensajeAsync("Traslado realizado",
                $"Se trasladaron {cantidad:N2} kg de {lote.Nombre} a {destino.Nombre}.");

            // Si vino de "Editar lote", ese formulario tiene la cantidad vieja:
            // se vuelve DOS pantallas, hasta la lista, para no dejarlo abierto con datos desactualizados.
            await Navegacion.IrAAsync(OrigenFijo ? "../.." : "..");
        }, alError: mensaje => MensajeError = mensaje);
    }//Fin del metodo TrasladarAsync

    private List<string> Validar(out decimal cantidad)
    {
        var errores = new List<string>();
        cantidad = 0;

        if (OrigenElegible && UbicacionOrigen is null)
            errores.Add("Seleccione la ubicación de origen.");

        if (LoteOrigen is null)
            errores.Add("Seleccione el lote que desea trasladar.");

        if (UbicacionDestino is null)
            errores.Add("Seleccione la ubicación de destino.");

        if (!Kilos.IntentarLeer(Cantidad, out cantidad))
            errores.Add("Digite una cantidad válida en kilogramos (por ejemplo, 5.5).");
        else if (cantidad <= 0)
            errores.Add("La cantidad debe ser mayor a 0 kg.");
        else if (LoteOrigen is ProductoDto lote && cantidad > lote.Cantidad)
            errores.Add($"No hay suficiente producto. Disponible: {lote.Cantidad:N2} kg.");

        return errores;
    }//Fin del metodo Validar
}//Fin de la clase TrasladoFormularioViewModel