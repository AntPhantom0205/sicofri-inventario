using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Traslados;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Bitacora de traslados con búsqueda por producto, rango de fechas opcional
/// y desplazamiento infinito (se cargan paginas de 20 al llegar al final).
/// </summary>
public partial class TrasladosViewModel : ViewModelBase
{
    /// <summary>
    /// Movimientos por pagina. Para probar la paginacion se puede bajar a 3.
    /// </summary>
    private const int TamanoPagina = 20;

    private readonly ITrasladoService _traslados;

    private int _paginaActual;
    private int _totalPaginas;
    private bool _cargandoPagina;
    private bool _listo;

    public TrasladosViewModel(ITrasladoService traslados, INavegacionService navegacion)
        : base(navegacion)
    {
        _traslados = traslados;

        Busqueda = string.Empty;
        Resumen = string.Empty;

        // Por defecto, el ultimo mes (solo se usa si se activa el filtro de fechas).
        Desde = DateTime.Today.AddDays(-30);
        Hasta = DateTime.Today;
    }

    public ObservableCollection<MovimientoDto> Movimientos { get; } = new();

    public DateTime Hoy => DateTime.Today;

    [ObservableProperty]
    public partial string Busqueda { get; set; }

    [ObservableProperty]
    public partial bool FiltrarPorFechas { get; set; }

    [ObservableProperty]
    public partial DateTime? Desde { get; set; }

    [ObservableProperty]
    public partial DateTime? Hasta { get; set; }

    /// <summary>Por ejemplo: "12 traslado(s)".</summary>
    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    /// <summary>Indicador al pie de la lista mientras llega la siguiente página.</summary>
    [ObservableProperty]
    public partial bool CargandoMas { get; set; }

    //Carga

    /// <summary>
    /// Cada vez que aparece se recarga desde la página 1,
    /// así un traslado recién hecho aparece arriba.
    /// </summary>
    public async Task AlAparecerAsync()
    {
        await CargarAsync();
        _listo = true;
    }

    /// <summary>
    /// Carga desde el principio (al aparecer, al buscar o al cambiar filtros).
    /// </summary>
    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var resultado = await ObtenerPaginaAsync(1);

            Movimientos.Clear();
            foreach (var movimiento in resultado.Elementos)
                Movimientos.Add(movimiento);

            _paginaActual = 1;
            _totalPaginas = resultado.TotalPaginas;
            Resumen = resultado.Total == 0 ? string.Empty : $"{resultado.Total} traslado(s)";
        });

        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    /// <summary>
    /// La llama el CollectionView cuando el usuario se acerca al final de la lista.
    /// Agrega la siguiente pagina sin borrar lo que ya se ve.
    /// </summary>
    [RelayCommand]
    private async Task CargarMasAsync()
    {
        // Ya se esta cargando una pagina, o ya no hay más.
        if (_cargandoPagina || _paginaActual >= _totalPaginas)
            return;

        _cargandoPagina = true;
        CargandoMas = true;

        try
        {
            await EjecutarAsync(async () =>
            {
                var resultado = await ObtenerPaginaAsync(_paginaActual + 1);

                // Si alguien hizo un traslado mientras se bajaba por la lista, las paginas
                // se "corren" un lugar y un movimiento podría repetirse. Se evita por el id.
                var idsMostrados = Movimientos.Select(m => m.IdMovimiento).ToHashSet();
                foreach (var movimiento in resultado.Elementos.Where(m => !idsMostrados.Contains(m.IdMovimiento)))
                    Movimientos.Add(movimiento);

                _paginaActual = resultado.Pagina;
                _totalPaginas = resultado.TotalPaginas;
            });
        }
        finally
        {
            _cargandoPagina = false;
            CargandoMas = false;
        }
    }//Fin del metodo CargarMasAsync

    private Task<Shared.Dtos.ResultadoPaginado<MovimientoDto>> ObtenerPaginaAsync(int pagina)
    {
        DateOnly? desde = FiltrarPorFechas && Desde.HasValue ? DateOnly.FromDateTime(Desde.Value) : null;
        DateOnly? hasta = FiltrarPorFechas && Hasta.HasValue ? DateOnly.FromDateTime(Hasta.Value) : null;

        return _traslados.ObtenerBitacoraAsync(Busqueda, desde, hasta, pagina, TamanoPagina);
    }//Fin del metood ObtenerPaginaAsync

    //Filtros

    partial void OnBusquedaChanged(string value)
    {
        if (_listo && string.IsNullOrEmpty(value))
            CargarCommand.Execute(null);
    }//Fin del metodo OnBusquedaChanged

    partial void OnFiltrarPorFechasChanged(bool value)
    {
        if (_listo)
            CargarCommand.Execute(null);
    }//Fin del metodo OnFiltrarPorFechasChanged

    partial void OnDesdeChanged(DateTime? value)
    {
        if (_listo && FiltrarPorFechas)
            CargarCommand.Execute(null);
    }//Fin del metodo OnDesdeChanged

    partial void OnHastaChanged(DateTime? value)
    {
        if (_listo && FiltrarPorFechas)
            CargarCommand.Execute(null);
    }//Fin del metodo OnHastaChanged

    //Nuevo traslado

    [RelayCommand]
    private Task NuevoAsync()
    {
        return Navegacion.IrAAsync("formulariotraslado");
    }//Fin del NuevoAsync
}//Fin del metodo TrasladosViewModel