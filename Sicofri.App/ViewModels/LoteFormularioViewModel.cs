using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Productos;
using Sicofri.Shared.Enums;
using Sicofri.App.Helpers;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Formulario para registrar un lote nuevo o editar uno existente.
/// Si recibe "idProducto" edita; si no, registra (y puede recibir "idUbicacion" para preseleccionarla).
/// </summary>
public partial class LoteFormularioViewModel : ViewModelBase, IQueryAttributable
{
    /// <summary>
    /// Igual a ReglasCaducidad.DiasVidaFresco de la API. Solo se usa para la vista previa:
    /// la fecha que vale es la que calcula la API.
    /// </summary>
    private const int DiasVidaFresco = 3;

    private readonly IProductoService _productos;
    private readonly IInventarioService _inventario;
    private readonly ISesionService _sesion;

    private int? _idProducto;
    private int? _idUbicacionInicial;
    private bool _cargado;

    /// <summary>
    /// El lote como estaba al abrir el formulario (para el mensaje de eliminar).
    /// </summary>
    private ProductoDto? _loteOriginal;

    public LoteFormularioViewModel(IProductoService productos, IInventarioService inventario,
        ISesionService sesion, INavegacionService navegacion)
        : base(navegacion)
    {
        _productos = productos;
        _inventario = inventario;
        _sesion = sesion;

        Titulo = "Registrar lote";
        Nombre = string.Empty;
        NombreProveedor = string.Empty;
        CodigoLote = string.Empty;
        Cantidad = string.Empty;
        NombreUbicacionActual = string.Empty;
        CaducidadCalculada = string.Empty;
        MensajeError = string.Empty;

        FechaIngreso = DateTime.Today;
        FechaProduccion = DateTime.Today;
        MesesVidaUtil = 6;
        FechaCaducidad = DateTime.Today;

        // Va de ultimo porque dispara la vista previa, que usa las fechas de arriba.
        TipoSeleccionado = TiposLote[0];
    }//Fin del metodo LoteFormularioViewModel

    //Listas para los selectores

    public List<OpcionTipoLote> TiposLote { get; } = new()
    {
        new(TipoLote.Empacado, "Empacado (con etiqueta)"),
        new(TipoLote.Fresco, "Fresco"),
        new(TipoLote.CongeladoPropio, "Congelado propio")
    };

    /// <summary>
    /// De 1 a 24 meses, el mismo rango que acepta la API.
    /// </summary>
    public List<int> MesesDisponibles { get; } = Enumerable.Range(1, 24).ToList();

    public ObservableCollection<OpcionUbicacion> Ubicaciones { get; } = new();

    /// <summary>
    /// Limite de los DatePicker: no se permiten fechas futuras de ingreso ni de
    /// produccion.
    /// </summary>
    public DateTime Hoy => DateTime.Today;

    //Modo del formulario

    [ObservableProperty]
    public partial string Titulo { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsNuevo))]
    public partial bool EsEdicion { get; set; }

    public bool EsNuevo => !EsEdicion;

    /// <summary>Solo en edicion y solo para Jefe y Secretaria.</summary>
    [ObservableProperty]
    public partial bool PuedeEliminar { get; set; }

    //Campos

    [ObservableProperty]
    public partial string Nombre { get; set; }

    [ObservableProperty]
    public partial string NombreProveedor { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEmpacado))]
    [NotifyPropertyChangedFor(nameof(EsCongeladoPropio))]
    [NotifyPropertyChangedFor(nameof(MuestraCaducidadCalculada))]
    public partial OpcionTipoLote? TipoSeleccionado { get; set; }

    public bool EsEmpacado => TipoSeleccionado?.Tipo == TipoLote.Empacado;

    public bool EsCongeladoPropio => TipoSeleccionado?.Tipo == TipoLote.CongeladoPropio;

    /// <summary>
    /// Fresco y congelado propio no se digitan: se calculan.
    /// </summary>
    public bool MuestraCaducidadCalculada => TipoSeleccionado is not null && !EsEmpacado;

    [ObservableProperty]
    public partial string CodigoLote { get; set; }

    /// <summary>
    /// Se guarda como texto para poder aceptar "12.5" y "12,5".
    /// </summary>
    [ObservableProperty]
    public partial string Cantidad { get; set; }

    [ObservableProperty]
    public partial OpcionUbicacion? UbicacionSeleccionada { get; set; }

    /// <summary>
    /// En edicion, la ubicacion solo se muestra (se cambia con un traslado).
    /// </summary>
    [ObservableProperty]
    public partial string NombreUbicacionActual { get; set; }

    [ObservableProperty]
    public partial DateTime? FechaIngreso { get; set; }

    [ObservableProperty]
    public partial DateTime? FechaProduccion { get; set; }

    [ObservableProperty]
    public partial DateTime? FechaCaducidad { get; set; }

    [ObservableProperty]
    public partial int MesesVidaUtil { get; set; }

    [ObservableProperty]
    public partial string CaducidadCalculada { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    //Parametros de navegacion

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idProducto", out var id) && id is int idProducto)
            _idProducto = idProducto;

        if (query.TryGetValue("idUbicacion", out var ubicacion) && ubicacion is int idUbicacion)
            _idUbicacionInicial = idUbicacion;
    }//Fin del metodo ApplyQueryAttributes

    //Carga

    public async Task AlAparecerAsync()
    {
        if (_cargado)
            return;

        await EjecutarAsync(async () =>
        {
            if (_idProducto is int id)
                await CargarLoteAsync(id);
            else
                await CargarUbicacionesAsync();

            _cargado = true;
        });
    }//Fin del metodo AlAparecerAsync

    private async Task CargarUbicacionesAsync()
    {
        var resumen = await _inventario.ObtenerResumenAsync();

        Ubicaciones.Clear();
        foreach (var ubicacion in resumen)
            Ubicaciones.Add(new OpcionUbicacion(ubicacion.IdUbicacion, ubicacion.Nombre));

        UbicacionSeleccionada = Ubicaciones.FirstOrDefault(u => u.IdUbicacion == _idUbicacionInicial);
    }//Fin del metodo CargarUbicacionesAsync

    private async Task CargarLoteAsync(int idProducto)
    {
        var lote = await _productos.ObtenerAsync(idProducto);
        _loteOriginal = lote;
        EsEdicion = true;
        Titulo = "Editar lote";
        PuedeEliminar = _sesion.TieneRol(Rol.Jefe) || _sesion.TieneRol(Rol.Secretaria);

        Nombre = lote.Nombre;
        NombreProveedor = lote.NombreProveedor;
        CodigoLote = lote.CodigoLote ?? string.Empty;
        Cantidad = Kilos.ATexto(lote.Cantidad);
        NombreUbicacionActual = lote.NombreUbicacion;

        FechaIngreso = lote.FechaIngreso.ToDateTime(TimeOnly.MinValue);
        FechaProduccion = lote.FechaProduccion.ToDateTime(TimeOnly.MinValue);
        FechaCaducidad = lote.FechaCaducidad.ToDateTime(TimeOnly.MinValue);

        // La API guarda la fecha de caducidad, no los meses; se reconstruyen para el selector.
        int meses = (lote.FechaCaducidad.Year - lote.FechaProduccion.Year) * 12
                    + lote.FechaCaducidad.Month - lote.FechaProduccion.Month;
        MesesVidaUtil = Math.Clamp(meses, 1, 24);

        TipoSeleccionado = TiposLote.First(t => t.Tipo == lote.TipoLote);
    }//Fin del metodo CargarLoteAsync

    //Vista previa de la caducidad

    partial void OnTipoSeleccionadoChanged(OpcionTipoLote? value) => ActualizarVistaPrevia();

    partial void OnFechaProduccionChanged(DateTime? value) => ActualizarVistaPrevia();

    partial void OnMesesVidaUtilChanged(int value) => ActualizarVistaPrevia();

    private void ActualizarVistaPrevia()
    {
        if (TipoSeleccionado is null || FechaProduccion is not DateTime produccion)
        {
            CaducidadCalculada = string.Empty;
            return;
        }

        DateTime? caducidad = TipoSeleccionado.Tipo switch
        {
            TipoLote.Fresco => produccion.AddDays(DiasVidaFresco),
            TipoLote.CongeladoPropio => produccion.AddMonths(MesesVidaUtil),
            _ => null
        };

        CaducidadCalculada = caducidad is null
            ? string.Empty
            : $"Caducidad calculada: {caducidad:dd/MM/yyyy}";
    }//FIn del metodo ActualizarVistaPrevia

    //Guardar

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;

        var errores = Validar(out decimal cantidad);
        if (errores.Count > 0)
        {
            MensajeError = "Revise lo siguiente:\n• " + string.Join("\n• ", errores);
            return;
        }

        await EjecutarAsync(async () =>
        {
            var tipo = TipoSeleccionado!.Tipo;
            string? codigo = EsEmpacado ? CodigoLote.Trim() : null;
            var ingreso = DateOnly.FromDateTime(FechaIngreso!.Value);
            var produccion = DateOnly.FromDateTime(FechaProduccion!.Value);
            DateOnly? caducidad = EsEmpacado ? DateOnly.FromDateTime(FechaCaducidad!.Value) : null;
            int? meses = EsCongeladoPropio ? MesesVidaUtil : null;

            if (_idProducto is int id)
            {
                await _productos.ActualizarAsync(id, new ActualizarProductoRequest(
                    Nombre: Nombre.Trim(),
                    NombreProveedor: NombreProveedor.Trim(),
                    TipoLote: tipo,
                    CodigoLote: codigo,
                    Cantidad: cantidad,
                    FechaIngreso: ingreso,
                    FechaProduccion: produccion,
                    FechaCaducidad: caducidad,
                    MesesVidaUtil: meses));

                await Navegacion.MostrarMensajeAsync("Lote actualizado", "Los cambios se guardaron correctamente.");
            }
            else
            {
                await _productos.CrearAsync(new CrearProductoRequest(
                    Nombre: Nombre.Trim(),
                    NombreProveedor: NombreProveedor.Trim(),
                    TipoLote: tipo,
                    CodigoLote: codigo,
                    Cantidad: cantidad,
                    IdUbicacion: UbicacionSeleccionada!.IdUbicacion!.Value,
                    FechaIngreso: ingreso,
                    FechaProduccion: produccion,
                    FechaCaducidad: caducidad,
                    MesesVidaUtil: meses));

                await Navegacion.MostrarMensajeAsync("Lote registrado",
                    $"{Nombre.Trim()} se registró en {UbicacionSeleccionada.Nombre}.");
            }

            await Navegacion.IrAAsync("..");
        }, alError: mensaje => MensajeError = mensaje);
    }//Fin del metodo GuardarAsync

    /// <summary>
    /// Validaciones básicas antes de llamar a la API. Devuelve TODOS los problemas encontrados,
    /// para que el usuario los corrija de una vez. Las reglas de negocio (orden de fechas,
    /// máximos, decimales) las valida la API.
    /// </summary>
    private List<string> Validar(out decimal cantidad)
    {
        var errores = new List<string>();
        cantidad = 0;

        if (string.IsNullOrWhiteSpace(Nombre))
            errores.Add("Digite el nombre del producto.");

        if (string.IsNullOrWhiteSpace(NombreProveedor))
            errores.Add("Digite el nombre del proveedor.");

        if (TipoSeleccionado is null)
            errores.Add("Seleccione el tipo de lote.");

        if (EsNuevo && UbicacionSeleccionada is null)
            errores.Add("Seleccione la ubicación.");

        // Acepta coma o punto como separador decimal.
        string texto = (Cantidad ?? string.Empty).Trim().Replace(',', '.');
        if (!Kilos.IntentarLeer(Cantidad, out cantidad))
            errores.Add("Digite una cantidad válida en kilogramos (por ejemplo, 12.5).");
        else if (EsNuevo && cantidad <= 0)
            errores.Add("La cantidad debe ser mayor a 0 kg.");
        else if (cantidad < 0)
            errores.Add("La cantidad no puede ser negativa.");

        if (FechaIngreso is null || FechaProduccion is null)
            errores.Add("Seleccione la fecha de ingreso y la de producción.");

        if (EsEmpacado && string.IsNullOrWhiteSpace(CodigoLote))
            errores.Add("Digite el código de lote que trae la etiqueta.");

        if (EsEmpacado && FechaCaducidad is null)
            errores.Add("Seleccione la fecha de caducidad de la etiqueta.");

        return errores;
    }//Fin del metodo Validar

    //Trasladar

    /// <summary>
    /// Abre el formulario de traslado con este lote como origen fijo.
    /// </summary>
    [RelayCommand]
    private Task TrasladarAsync()
    {
        if (_loteOriginal is null)
            return Task.CompletedTask;

        return Navegacion.IrAAsync("formulariotraslado", new Dictionary<string, object>
        {
            ["idProducto"] = _loteOriginal.IdProducto
        });
    }//Fin del metodo TrasladarAsync

    //Eliminar

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (_loteOriginal is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync(
     "Eliminar lote",
     $"¿Eliminar {_loteOriginal.Nombre} ({_loteOriginal.Cantidad:N2} kg en {_loteOriginal.NombreUbicacion})? " +
     "Esta acción no se puede deshacer.",
     esPeligroso: true);

        if (!confirmado)
            return;

        // Sin alError: si la API lo rechaza
        // (por ejemplo, 409 por pedidos pendientes), se muestra en una ventana.
        await EjecutarAsync(async () =>
        {
            await _productos.EliminarAsync(_loteOriginal.IdProducto);
            await Navegacion.MostrarMensajeAsync("Lote eliminado", "El lote se eliminó correctamente.");
            await Navegacion.IrAAsync("..");
        });
    }//Fin de EliminarAsync
}//Fin de la clase LoteFormularioViewModel