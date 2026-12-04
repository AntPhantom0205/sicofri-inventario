using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Notificaciones;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Notificaciones de caducidad en dos pestanas: Pendientes (para atenderlas) y Atendidas (historial).
/// Tocar una notificacion abre su lote. El Jefe puede ejecutar la revision manual.
/// </summary>
public partial class NotificacionesViewModel : ViewModelBase
{
    private const int TamanoPagina = 20;

    private readonly INotificacionService _notificaciones;

    private int _paginaActual;
    private int _totalPaginas;
    private bool _cargandoPagina;

    public NotificacionesViewModel(INotificacionService notificaciones, ISesionService sesion,
        INavegacionService navegacion)
        : base(navegacion)
    {
        _notificaciones = notificaciones;
        PuedeRevisar = sesion.TieneRol(Rol.Jefe);
        Resumen = string.Empty;
    }

    /// <summary>
    /// Solo el Jefe ejecuta la revision manual. La pagina quita el boton si es false.
    /// </summary>
    public bool PuedeRevisar { get; }

    public ObservableCollection<NotificacionTarjeta> Notificaciones { get; } = new();

    /// <summary>
    /// false = pestana Pendientes; true = pestaña Atendidas.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(VerPendientes))]
    public partial bool VerAtendidas { get; set; }

    public bool VerPendientes => !VerAtendidas;

    [ObservableProperty] public partial string Resumen { get; set; }
    [ObservableProperty] public partial bool EstaRefrescando { get; set; }
    [ObservableProperty] public partial bool CargandoMas { get; set; }
    [ObservableProperty] public partial NotificacionTarjeta? NotificacionElegida { get; set; }

    //Carga

    public Task AlAparecerAsync() => CargarAsync();

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(RecargarPrimeraPaginaAsync);
        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    /// <summary>
    /// Trae la pagina 1 de la pestana actual. Se usa tambien despues de atender o revisar.
    /// </summary>
    private async Task RecargarPrimeraPaginaAsync()
    {
        var resultado = await ObtenerPaginaAsync(1);

        Notificaciones.Clear();
        foreach (var notificacion in resultado.Elementos)
            Notificaciones.Add(new NotificacionTarjeta(notificacion));

        _paginaActual = 1;
        _totalPaginas = resultado.TotalPaginas;

        Resumen = VerAtendidas
            ? $"{resultado.Total} atendida(s)"
            : resultado.Total == 0 ? "No hay notificaciones pendientes." : $"{resultado.Total} pendiente(s)";
    }//Fin del metodo RecargarPrimeraPaginaAsync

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

                var idsMostrados = Notificaciones.Select(n => n.Notificacion.IdNotificacion).ToHashSet();
                foreach (var notificacion in resultado.Elementos.Where(n => !idsMostrados.Contains(n.IdNotificacion)))
                    Notificaciones.Add(new NotificacionTarjeta(notificacion));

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

    private Task<ResultadoPaginado<NotificacionDto>> ObtenerPaginaAsync(int pagina)
    {
        return _notificaciones.BuscarAsync(atendida: VerAtendidas, pagina, TamanoPagina);
    }//Fin del metodo OntenerPaginaAsync

    //Pestanas

    [RelayCommand]
    private void MostrarPendientes()
    {
        if (!VerAtendidas)
            return;

        VerAtendidas = false;
        CargarCommand.Execute(null);
    }//Fin del metedo MostrarPendientes

    [RelayCommand]
    private void MostrarAtendidas()
    {
        if (VerAtendidas)
            return;

        VerAtendidas = true;
        CargarCommand.Execute(null);
    }//Fin del metodo MostrarAtendidas

    //Acciones

    [RelayCommand]
    private async Task AtenderAsync(NotificacionTarjeta tarjeta)
    {
        bool confirmado = await Navegacion.ConfirmarAsync("Atender notificación",
            $"¿Marcar como atendida la notificación de {tarjeta.Notificacion.Producto} " +
            $"({tarjeta.Notificacion.Ubicacion})? Quedará registrado que usted la atendió.");
        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            await _notificaciones.AtenderAsync(tarjeta.Notificacion.IdNotificacion);
            await RecargarPrimeraPaginaAsync();
        });
    }//Fin del metodo AtenderAsync

    /// <summary>
    /// Revision manual de caducidades (solo el Jefe).
    /// </summary>
    [RelayCommand]
    private async Task RevisarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var (nuevas, cerradas, avisos, _) = await _notificaciones.RevisarAsync();

            await Navegacion.MostrarMensajeAsync("Revisión completada",
                $"{nuevas} notificación(es) nueva(s), {cerradas} cerrada(s) por lotes agotados o eliminados, " +
                $"{avisos} aviso(s) enviados al celular del Jefe.");

            await RecargarPrimeraPaginaAsync();
        });
    }//Fin del metodo RevisarAsync

    //Abrir el lote

    partial void OnNotificacionElegidaChanged(NotificacionTarjeta? value)
    {
        if (value is not null)
            AbrirLoteCommand.Execute(value);
    }//Fin del metodo OnNotificacionElegidaChanged

    /// <summary>
    /// Abre el lote para actuar: trasladarlo, ajustar su cantidad o eliminarlo.
    /// </summary>
    [RelayCommand]
    private async Task AbrirLoteAsync(NotificacionTarjeta tarjeta)
    {
        await EjecutarAsync(() => Navegacion.IrAAsync("formulariolote", new Dictionary<string, object>
        {
            ["idProducto"] = tarjeta.Notificacion.IdProducto
        }));

        NotificacionElegida = null;
    }//Fin del metodo AbrirLoteAsync
}//Fin de la clase NotificacionesViewModel