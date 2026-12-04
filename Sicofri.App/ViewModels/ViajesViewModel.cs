using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Lista de viajes paginada y con filtro de estado. Todos los roles la consultan.
/// </summary>
public partial class ViajesViewModel : ViewModelBase
{
    private const int TamanoPagina = 20;

    private readonly IViajeService _viajes;

    private int _paginaActual;
    private int _totalPaginas;
    private bool _cargandoPagina;
    private bool _listo;

    public ViajesViewModel(IViajeService viajes, ISesionService sesion, INavegacionService navegacion)
        : base(navegacion)
    {
        _viajes = viajes;
        PuedeProgramar = sesion.TieneRol(Rol.Jefe) || sesion.TieneRol(Rol.Secretaria);

        Resumen = string.Empty;
        EstadoSeleccionado = Estados[0];
    }

    /// <summary>
    /// Solo Jefe y Secretaria programan viajes. La página quita el boton si es false.
    /// </summary>
    public bool PuedeProgramar { get; }

    public ObservableCollection<ViajeTarjeta> Viajes { get; } = new();

    public List<OpcionEstadoViaje> Estados { get; } = OpcionEstadoViaje.ConTodos();

    [ObservableProperty]
    public partial OpcionEstadoViaje? EstadoSeleccionado { get; set; }

    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    [ObservableProperty]
    public partial bool CargandoMas { get; set; }

    [ObservableProperty]
    public partial ViajeTarjeta? ViajeElegido { get; set; }

    //Cargar

    public async Task AlAparecerAsync()
    {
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
                Viajes.Add(new ViajeTarjeta(viaje));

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
                    Viajes.Add(new ViajeTarjeta(viaje));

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

    private Task<ResultadoPaginado<ViajeResumenDto>> ObtenerPaginaAsync(int pagina)
    {
        return _viajes.BuscarAsync(EstadoSeleccionado?.Estado, pagina, TamanoPagina);
    }//Fin del metodo ObtenerPaginaAsync

    partial void OnEstadoSeleccionadoChanged(OpcionEstadoViaje? value)
    {
        if (_listo && value is not null)
            CargarCommand.Execute(null);
    }//Fin del metodo OnEstadoSeleccionadoChanged

    //Navegacion

    partial void OnViajeElegidoChanged(ViajeTarjeta? value)
    {
        if (value is not null)
            AbrirViajeCommand.Execute(value);
    }//Fin del metodo OnViajeElegidoChanged

    [RelayCommand]
    private async Task AbrirViajeAsync(ViajeTarjeta tarjeta)
    {
        await EjecutarAsync(() => Navegacion.IrAAsync("detalleviaje", new Dictionary<string, object>
        {
            ["idViaje"] = tarjeta.Viaje.IdViaje
        }));

        ViajeElegido = null;
    }//Fin del metodo AbrirViajeAsync

    [RelayCommand]
    private Task ProgramarAsync()
    {
        return Navegacion.IrAAsync("formularioviaje");
    }//Fin del metodo ProgramarAsync
}//Fin de la clase ViajesViewModel