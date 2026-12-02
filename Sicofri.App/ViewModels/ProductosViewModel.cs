using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Lista de lotes agrupados, con búsqueda y filtro por ubicación.
/// Se abre desde el menú (todas las ubicaciones) o desde el dashboard (una ubicación).
/// </summary>
public partial class ProductosViewModel : ViewModelBase, IQueryAttributable
{
    private readonly IProductoService _productos;
    private readonly IInventarioService _inventario;

    /// <summary>La ubicación que llega desde el dashboard. Null si se abrió desde el menú.</summary>
    private int? _idUbicacionInicial;

    /// <summary>
    /// Evita que los cambios de Busqueda y UbicacionSeleccionada disparen cargas
    /// mientras la pantalla todavía se está preparando.
    /// </summary>
    private bool _listo;

    public ProductosViewModel(IProductoService productos, IInventarioService inventario, INavegacionService navegacion)
        : base(navegacion)
    {
        _productos = productos;
        _inventario = inventario;

        Titulo = "Productos";
        Busqueda = string.Empty;
        Resumen = string.Empty;
    }

    public ObservableCollection<GrupoLote> Grupos { get; } = new();

    public ObservableCollection<OpcionUbicacion> Ubicaciones { get; } = new();

    [ObservableProperty]
    public partial string Titulo { get; set; }

    [ObservableProperty]
    public partial string Busqueda { get; set; }

    [ObservableProperty]
    public partial OpcionUbicacion? UbicacionSeleccionada { get; set; }

    /// <summary>Por ejemplo: "3 lote(s) · 67.50 kg".</summary>
    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    // ---------- Parámetros de navegación ----------

    /// <summary>
    /// Shell llama este método ANTES de mostrar la pantalla, con los parámetros de la navegación.
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idUbicacion", out var valor) && valor is int idUbicacion)
            _idUbicacionInicial = idUbicacion;
    }

    // ---------- Carga ----------

    /// <summary>Lo llama la pantalla cada vez que aparece.</summary>
    public async Task AlAparecerAsync()
    {
        if (Ubicaciones.Count == 0)
        {
            await PrepararFiltroAsync();

            // Si no se pudieron traer las ubicaciones (por ejemplo, sin internet), no se sigue.
            if (Ubicaciones.Count == 0)
                return;

            _listo = true;
        }

        await CargarAsync();
    }

    private async Task PrepararFiltroAsync()
    {
        await EjecutarAsync(async () =>
        {
            var resumen = await _inventario.ObtenerResumenAsync();

            Ubicaciones.Clear();
            Ubicaciones.Add(new OpcionUbicacion(null, "Todas"));
            foreach (var ubicacion in resumen)
                Ubicaciones.Add(new OpcionUbicacion(ubicacion.IdUbicacion, ubicacion.Nombre));

            // Si vino del dashboard se preselecciona esa ubicación; si no, "Todas".
            UbicacionSeleccionada = Ubicaciones.FirstOrDefault(o => o.IdUbicacion == _idUbicacionInicial)
                                    ?? Ubicaciones[0];

            if (_idUbicacionInicial.HasValue)
                Titulo = UbicacionSeleccionada.Nombre;
        });
    }

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var lotes = await _productos.BuscarAsync(Busqueda, UbicacionSeleccionada?.IdUbicacion);

            // Se juntan las partes de un mismo lote (mismos datos, distinta ubicación).
            var grupos = lotes
                .GroupBy(p => new
                {
                    p.Nombre,
                    p.NombreProveedor,
                    p.TipoLote,
                    p.CodigoLote,
                    p.FechaIngreso,
                    p.FechaProduccion,
                    p.FechaCaducidad
                })
                .Select(g => new GrupoLote(g.OrderBy(p => p.IdUbicacion).ToList()))
                .OrderBy(g => g.FechaCaducidad)
                .ThenBy(g => g.Nombre)
                .ToList();

            Grupos.Clear();
            foreach (var grupo in grupos)
                Grupos.Add(grupo);

            Resumen = $"{grupos.Count} lote(s) · {grupos.Sum(g => g.TotalKg):N2} kg";
        });

        EstaRefrescando = false;
    }

    // ---------- Reacciones a cambios ----------

    /// <summary>Al cambiar el filtro de ubicación, se vuelve a buscar.</summary>
    partial void OnUbicacionSeleccionadaChanged(OpcionUbicacion? value)
    {
        if (_listo && value is not null)
            CargarCommand.Execute(null);
    }

    /// <summary>Al borrar la búsqueda (con la X), se vuelve a mostrar todo.</summary>
    partial void OnBusquedaChanged(string value)
    {
        if (_listo && string.IsNullOrEmpty(value))
            CargarCommand.Execute(null);
    }
}//Fin de la clase 