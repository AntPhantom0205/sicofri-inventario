using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Viajes;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Bitacora de entregas (Jefe y Secretaria): todos los viajes con su horario, duracion
/// y el resultado de cada pedido. Filtros por estado, empleado y fechas; paginada.
/// </summary>
public partial class BitacoraEntregasViewModel : ViewModelBase
{
    private const int TamanoPagina = 20;

    private readonly IViajeService _viajes;

    private int _paginaActual;
    private int _totalPaginas;
    private bool _cargandoPagina;
    private bool _listo;

    public BitacoraEntregasViewModel(IViajeService viajes, INavegacionService navegacion)
        : base(navegacion)
    {
        _viajes = viajes;

        Resumen = string.Empty;
        EstadoSeleccionado = Estados[0];
        Desde = DateTime.Today.AddDays(-30);
        Hasta = DateTime.Today;
    }

    public ObservableCollection<BitacoraTarjeta> Viajes { get; } = new();
    public List<OpcionEstadoViaje> Estados { get; } = OpcionEstadoViaje.ConTodos();
    public ObservableCollection<OpcionEmpleado> Empleados { get; } = new();

    public DateTime Hoy => DateTime.Today;

    [ObservableProperty] public partial OpcionEstadoViaje? EstadoSeleccionado { get; set; }
    [ObservableProperty] public partial OpcionEmpleado? EmpleadoSeleccionado { get; set; }
    [ObservableProperty] public partial bool FiltrarPorFechas { get; set; }
    [ObservableProperty] public partial DateTime? Desde { get; set; }
    [ObservableProperty] public partial DateTime? Hasta { get; set; }
    [ObservableProperty] public partial string Resumen { get; set; }
    [ObservableProperty] public partial bool EstaRefrescando { get; set; }
    [ObservableProperty] public partial bool CargandoMas { get; set; }

    //Carga

    public async Task AlAparecerAsync()
    {
        // El filtro de empleados se llena una sola vez.
        if (Empleados.Count == 0)
        {
            await EjecutarAsync(async () =>
            {
                Empleados.Add(new OpcionEmpleado(null, "Todos"));
                foreach (var empleado in await _viajes.ObtenerEmpleadosAsync())
                    Empleados.Add(new OpcionEmpleado(empleado.IdUsuario, empleado.Nombre));

                EmpleadoSeleccionado = Empleados[0];
            });
        }

        await CargarAsync();
        _listo = true;
    }//Fin del metodo AlAparecerAsync

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var resultado = await ObtenerPaginaAsync(1);

            Viajes.Clear();
            foreach (var viaje in resultado.Elementos)
                Viajes.Add(new BitacoraTarjeta(viaje));

            _paginaActual = 1;
            _totalPaginas = resultado.TotalPaginas;
            Resumen = resultado.Total == 0 ? string.Empty : $"{resultado.Total} viaje(s)";
        });

        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    [RelayCommand]
    private async Task CargarMasAsync()
    {
        if (_cargandoPagina || _paginaActual >= _totalPaginas)
            return;

        _cargandoPagina = true;
        CargandoMas = true;

        try
        {
            await EjecutarAsync(async () =>
            {
                var resultado = await ObtenerPaginaAsync(_paginaActual + 1);

                var idsMostrados = Viajes.Select(v => v.Viaje.IdViaje).ToHashSet();
                foreach (var viaje in resultado.Elementos.Where(v => !idsMostrados.Contains(v.IdViaje)))
                    Viajes.Add(new BitacoraTarjeta(viaje));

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

    private Task<ResultadoPaginado<BitacoraViajeDto>> ObtenerPaginaAsync(int pagina)
    {
        DateOnly? desde = FiltrarPorFechas && Desde.HasValue ? DateOnly.FromDateTime(Desde.Value) : null;
        DateOnly? hasta = FiltrarPorFechas && Hasta.HasValue ? DateOnly.FromDateTime(Hasta.Value) : null;

        return _viajes.ObtenerBitacoraAsync(
            EstadoSeleccionado?.Estado, desde, hasta, EmpleadoSeleccionado?.IdUsuario, pagina, TamanoPagina);
    }//Fin del metodo ObtenerPaginaAsync

    //Filtros: cualquier cambio vuelve a cargar desde la pagina 1

    partial void OnEstadoSeleccionadoChanged(OpcionEstadoViaje? value) => RecargarSiEstaListo();
    partial void OnEmpleadoSeleccionadoChanged(OpcionEmpleado? value) => RecargarSiEstaListo();
    partial void OnFiltrarPorFechasChanged(bool value) => RecargarSiEstaListo();

    partial void OnDesdeChanged(DateTime? value)
    {
        if (FiltrarPorFechas)
            RecargarSiEstaListo();
    }//Fin del metodo OnDesdeChanged

    partial void OnHastaChanged(DateTime? value)
    {
        if (FiltrarPorFechas)
            RecargarSiEstaListo();
    }//Fin del metodo OnHastaChanged

    private void RecargarSiEstaListo()
    {
        if (_listo)
            CargarCommand.Execute(null);
    }//Fin del metodo RecargarSiEstaListo
}//Fin de la clase BitacoraEntregasViewModel