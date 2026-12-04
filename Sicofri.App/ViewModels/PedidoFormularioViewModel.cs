using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Helpers;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Pedidos;
using Sicofri.Shared.Dtos.Productos;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Armar un pedido nuevo o modificar uno Armado, linea por linea.
/// Los lotes se ofrecen ordenados por caducidad (FEFO) y sin los que vencen antes de la entrega.
/// </summary>
public partial class PedidoFormularioViewModel : ViewModelBase, IQueryAttributable
{
    /// <summary>Mismo maximo que PedidoService de la API.</summary>
    private const int MaximoLineas = 50;

    private readonly IPedidoService _pedidos;
    private readonly IClienteService _clientes;
    private readonly IProductoService _productos;
    private readonly IInventarioService _inventario;

    private int? _idPedido;
    private bool _cargado;
    private bool _listo;

    /// <summary>
    /// Al modificar: los kilos que el pedido ya tenia apartados de cada lote.
    /// Cuentan como disponibles, igual que "kilosQueSeDevuelven" en la API.
    /// </summary>
    private Dictionary<int, decimal> _apartados = new();

    public PedidoFormularioViewModel(IPedidoService pedidos, IClienteService clientes,
        IProductoService productos, IInventarioService inventario, INavegacionService navegacion)
        : base(navegacion)
    {
        _pedidos = pedidos;
        _clientes = clientes;
        _productos = productos;
        _inventario = inventario;

        Titulo = "Armar pedido";
        TextoBotonGuardar = "Armar pedido";
        CantidadAgregar = string.Empty;
        TextoDisponible = string.Empty;
        TextoTotal = string.Empty;
        AvisoFecha = string.Empty;
        ErrorLinea = string.Empty;
        MensajeError = string.Empty;
        FechaEntrega = DateTime.Today;
    }

    public ObservableCollection<OpcionCliente> Clientes { get; } = new();
    public ObservableCollection<OpcionUbicacion> Ubicaciones { get; } = new();
    public ObservableCollection<OpcionLote> LotesDisponibles { get; } = new();
    public ObservableCollection<LineaEnFormulario> Lineas { get; } = new();

    public DateTime Hoy => DateTime.Today;

    //Encabezado

    [ObservableProperty]
    public partial string Titulo { get; set; }

    [ObservableProperty]
    public partial string TextoBotonGuardar { get; set; }

    [ObservableProperty]
    public partial bool EsEdicion { get; set; }

    [ObservableProperty]
    public partial OpcionCliente? ClienteSeleccionado { get; set; }

    [ObservableProperty]
    public partial DateTime? FechaEntrega { get; set; }

    [ObservableProperty]
    public partial string TextoTotal { get; set; }

    /// <summary>
    /// Lineas que vencen antes de la fecha de entrega (por ejemplo, si se cambio la fecha).
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneAvisoFecha))]
    public partial string AvisoFecha { get; set; }

    public bool TieneAvisoFecha => !string.IsNullOrEmpty(AvisoFecha);

    //Agregar producto

    [ObservableProperty]
    public partial OpcionUbicacion? UbicacionAgregar { get; set; }

    [ObservableProperty]
    public partial OpcionLote? LoteAgregar { get; set; }

    [ObservableProperty]
    public partial bool SinLotes { get; set; }

    [ObservableProperty]
    public partial string TextoDisponible { get; set; }

    [ObservableProperty]
    public partial string CantidadAgregar { get; set; }

    /// <summary>
    /// Error de "Agregar al pedido": se muestra junto a esa seccion, no al final.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneErrorLinea))]
    public partial string ErrorLinea { get; set; }

    public bool TieneErrorLinea => !string.IsNullOrEmpty(ErrorLinea);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    //Carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idPedido", out var valor) && valor is int idPedido)
            _idPedido = idPedido;
    }//Fin del metodo ApplyQueryAttributes

    public async Task AlAparecerAsync()
    {
        if (_cargado)
            return;

        await EjecutarAsync(async () =>
        {
            var tareaClientes = _clientes.BuscarAsync(null, null);
            var tareaUbicaciones = _inventario.ObtenerResumenAsync();
            await Task.WhenAll(tareaClientes, tareaUbicaciones);

            foreach (var cliente in (await tareaClientes).OrderBy(c => c.Nombre))
                Clientes.Add(new OpcionCliente(cliente));

            foreach (var ubicacion in await tareaUbicaciones)
                Ubicaciones.Add(new OpcionUbicacion(ubicacion.IdUbicacion, ubicacion.Nombre));

            if (_idPedido is int id)
                CargarPedido(await _pedidos.ObtenerAsync(id));

            ActualizarTotal();
            _cargado = true;
            _listo = true;
        });
    }//Fin del metodo AlAparecerAsync

    /// <summary>
    /// Modo modificar: se llenan el encabezado y las lineas con el pedido actual.
    /// </summary>
    private void CargarPedido(PedidoDto pedido)
    {
        EsEdicion = true;
        Titulo = $"Modificar {pedido.Numero}";
        TextoBotonGuardar = "Guardar cambios";

        ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Cliente.IdCliente == pedido.IdCliente);
        FechaEntrega = pedido.FechaEntrega.ToDateTime(TimeOnly.MinValue);

        _apartados = pedido.Lineas
            .GroupBy(l => l.IdProducto)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Cantidad));

        foreach (var linea in pedido.Lineas)
        {
            Lineas.Add(new LineaEnFormulario
            {
                IdProducto = linea.IdProducto,
                Producto = linea.Producto,
                CodigoLote = linea.CodigoLote,
                Ubicacion = linea.UbicacionOrigen,
                FechaCaducidad = linea.FechaCaducidad,
                Cantidad = linea.Cantidad
            });
        }
    }//Fin del metodo CargarPedido

    //Selector de lotes

    partial void OnUbicacionAgregarChanged(OpcionUbicacion? value)
    {
        if (value is not null)
            CargarLotesCommand.Execute(value);
    }//Fin del metodo OnUbicacionAgregarChanged

    /// <summary>
    /// Lotes de la ubicacion que sirven para este pedido:
    /// no vencen antes de la entrega, no estan ya en el pedido y tienen kilos disponibles.
    /// </summary>
    [RelayCommand]
    private async Task CargarLotesAsync(OpcionUbicacion ubicacion)
    {
        LoteAgregar = null;
        LotesDisponibles.Clear();
        SinLotes = false;
        ErrorLinea = string.Empty;

        await EjecutarAsync(async () =>
        {
            var lotes = await _productos.BuscarAsync(null, ubicacion.IdUbicacion, incluirAgotados: EsEdicion);

            var entrega = FechaEntregaComoFecha();
            var yaEnElPedido = Lineas.Select(l => l.IdProducto).ToHashSet();

            var utiles = lotes
                .Where(l => l.FechaCaducidad >= entrega)
                .Where(l => !yaEnElPedido.Contains(l.IdProducto))
                .Where(l => Disponible(l) > 0)
                .OrderBy(l => l.FechaCaducidad); // FEFO: el que vence primero, primero

            foreach (var lote in utiles)
                LotesDisponibles.Add(new OpcionLote(lote));

            SinLotes = LotesDisponibles.Count == 0;

            if (LotesDisponibles.Count == 1)
                LoteAgregar = LotesDisponibles[0];
        });
    }//Fin del metodo CargarLotesAsync

    partial void OnLoteAgregarChanged(OpcionLote? value)
    {
        ErrorLinea = string.Empty;

        if (value is null)
        {
            TextoDisponible = string.Empty;
            return;
        }

        decimal apartado = _apartados.GetValueOrDefault(value.Lote.IdProducto, 0);
        decimal disponible = Disponible(value.Lote);

        TextoDisponible = apartado > 0
            ? $"Disponible: {disponible:N2} kg (incluye {apartado:N2} kg que este pedido ya tenía apartados)"
            : $"Disponible: {disponible:N2} kg";
    }//Fin del metodo OnLoteAgregarChanged

    /// <summary>Al elegir otro cliente, el error anterior ya no aplica.</summary>
    partial void OnClienteSeleccionadoChanged(OpcionCliente? value) => MensajeError = string.Empty;

    partial void OnCantidadAgregarChanged(string value) => ErrorLinea = string.Empty;

    /// <summary>
    /// Lo que hay en el lote, mas lo que este mismo pedido tenia apartado de el.
    /// </summary>
    private decimal Disponible(ProductoDto lote)
    {
        return lote.Cantidad + _apartados.GetValueOrDefault(lote.IdProducto, 0);
    }//Fin del metodo Disponible

    //Agregar y quitar lineas

    [RelayCommand]
    private void UsarTodo()
    {
        if (LoteAgregar is not null)
            CantidadAgregar = Kilos.ATexto(Disponible(LoteAgregar.Lote));
    }//Fin del metodo UsarTodo

    [RelayCommand]
    private void AgregarLinea()
    {
        var errores = new List<string>();

        if (LoteAgregar is null)
            errores.Add("Seleccione la ubicación y el lote que desea agregar.");

        if (!Kilos.IntentarLeer(CantidadAgregar, out decimal cantidad))
            errores.Add("Digite una cantidad válida en kilogramos (por ejemplo, 5.5).");
        else if (cantidad <= 0)
            errores.Add("La cantidad debe ser mayor a 0 kg.");
        else if (decimal.Round(cantidad, 2) != cantidad)
            errores.Add("La cantidad admite máximo 2 decimales.");
        else if (LoteAgregar is not null && cantidad > Disponible(LoteAgregar.Lote))
            errores.Add($"No hay suficiente producto. Disponible: {Disponible(LoteAgregar.Lote):N2} kg.");

        if (Lineas.Count >= MaximoLineas)
            errores.Add($"Un pedido puede tener máximo {MaximoLineas} productos.");

        if (errores.Count > 0)
        {
            ErrorLinea = string.Join("\n", errores);
            return;
        }

        var opcion = LoteAgregar!;
        var lote = opcion.Lote;

        Lineas.Add(new LineaEnFormulario
        {
            IdProducto = lote.IdProducto,
            Producto = lote.Nombre,
            CodigoLote = lote.CodigoLote,
            Ubicacion = lote.NombreUbicacion,
            FechaCaducidad = lote.FechaCaducidad,
            Cantidad = cantidad
        });

        // El lote sale del selector: no se puede repetir en el mismo pedido.
        LoteAgregar = null;
        LotesDisponibles.Remove(opcion);
        SinLotes = LotesDisponibles.Count == 0;
        CantidadAgregar = string.Empty;

        MensajeError = string.Empty;
        ActualizarTotal();
        RevisarFechas();

    }//Fin del metodo AgregarLinea

    [RelayCommand]
    private void QuitarLinea(LineaEnFormulario linea)
    {
        MensajeError = string.Empty;
        Lineas.Remove(linea);
        ActualizarTotal();
        RevisarFechas();

        // Si la linea era de la ubicacion que esta abierta, su lote vuelve al selector.
        if (UbicacionAgregar is not null)
            CargarLotesCommand.Execute(UbicacionAgregar);
    }//Fin del metodo QuitarLinea

    //Fecha de entrega

    partial void OnFechaEntregaChanged(DateTime? value)
    {
        MensajeError = string.Empty;

        if (!_listo)
            return;

        RevisarFechas();

        // Con otra fecha cambian los lotes que sirven.
        if (UbicacionAgregar is not null)
            CargarLotesCommand.Execute(UbicacionAgregar);
    }//Fin del metodo OnFechaEntregaChanged

    /// <summary>
    /// Avisa qué lineas ya agregadas vencen antes de la fecha de entrega.
    /// </summary>
    private void RevisarFechas()
    {
        var entrega = FechaEntregaComoFecha();
        var vencen = Lineas.Where(l => l.FechaCaducidad < entrega).ToList();

        AvisoFecha = vencen.Count == 0
            ? string.Empty
            : "Estos productos vencen antes de la fecha de entrega. Quítelos o cambie la fecha:\n• " +
              string.Join("\n• ", vencen.Select(l => $"{l.Producto} ({l.Ubicacion}), vence {l.FechaCaducidad:dd/MM/yyyy}"));
    }//Fin del metodo RevisarFechas

    private DateOnly FechaEntregaComoFecha()
    {
        return DateOnly.FromDateTime(FechaEntrega ?? DateTime.Today);
    }//Fin del metodo FechaEntregaComoFecha

    private void ActualizarTotal()
    {
        TextoTotal = Lineas.Count == 0
            ? "Todavía no hay productos en el pedido."
            : $"Total: {Lineas.Sum(l => l.Cantidad):N2} kg · {Lineas.Count} producto(s)";
    }//Fin del metodo ActualizarTotal

    //Guardar

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;

        var errores = new List<string>();

        if (ClienteSeleccionado is null)
            errores.Add("Seleccione el cliente.");

        if (FechaEntrega is null)
            errores.Add("Seleccione la fecha de entrega.");
        else if (FechaEntrega.Value.Date < DateTime.Today)
            errores.Add("La fecha de entrega no puede ser una fecha pasada.");

        if (Lineas.Count == 0)
            errores.Add("Agregue al menos un producto al pedido.");

        if (TieneAvisoFecha)
            errores.Add("Hay productos que vencen antes de la fecha de entrega (vea el aviso en naranja).");

        if (errores.Count > 0)
        {
            MensajeError = "Revise lo siguiente:\n• " + string.Join("\n• ", errores);
            return;
        }

        int idCliente = ClienteSeleccionado!.Cliente.IdCliente;
        var entrega = FechaEntregaComoFecha();
        var lineas = Lineas
            .Select(l => new LineaPedidoRequest(IdProducto: l.IdProducto, Cantidad: l.Cantidad))
            .ToList();

        await EjecutarAsync(async () =>
        {
            if (_idPedido is int id)
            {
                var pedido = await _pedidos.ActualizarAsync(id, new ActualizarPedidoRequest(
                    IdCliente: idCliente, FechaEntrega: entrega, Lineas: lineas));

                await Navegacion.MostrarMensajeAsync("Pedido actualizado",
                    $"Los cambios de {pedido.Numero} se guardaron y los kilos se recalcularon en sus lotes.");

                await Navegacion.IrAAsync("..");
            }
            else
            {
                var pedido = await _pedidos.CrearAsync(new CrearPedidoRequest(
                    IdCliente: idCliente, FechaEntrega: entrega, Lineas: lineas));

                await Navegacion.MostrarMensajeAsync("Pedido armado",
                    $"Se armó el pedido {pedido.Numero} para {pedido.Cliente} ({pedido.TotalKg:N2} kg). " +
                    "Los kilos ya se descontaron del inventario.");

                // Se cierra el formulario y se abre el detalle del pedido nuevo en su lugar.
                await Navegacion.IrAAsync("../detallepedido", new Dictionary<string, object>
                {
                    ["idPedido"] = pedido.IdPedido
                });
            }
        }, alError: mensaje => MensajeError = mensaje);
    }//Fin del metodo GuardarAsync
}//Fin de la clase PedidoFormularioViewModel