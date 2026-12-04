using Sicofri.App.Services;
using Sicofri.App.Views;
using Sicofri.Shared.Enums;

namespace Sicofri.App;

public partial class AppShell : Shell
{
    private readonly ISesionService _sesion;
    private readonly IPushService _push;
    private bool _iniciado;

    public AppShell(ISesionService sesion, IPushService push)
    {
        InitializeComponent();
        _sesion = sesion;
        _push = push;

        // Rutas que se abren "encima" de otra pantalla, con flecha para volver.
        // Se registran UNA sola vez, al crear el Shell.
        Routing.RegisterRoute("lotes", typeof(ProductosPage));
        Routing.RegisterRoute("formulariolote", typeof(LoteFormularioPage));
        Routing.RegisterRoute("formulariotraslado", typeof(TrasladoFormularioPage));
        Routing.RegisterRoute("formulariousuario", typeof(UsuarioFormularioPage));
        Routing.RegisterRoute("formulariocliente", typeof(ClienteFormularioPage));
        Routing.RegisterRoute("detallepedido", typeof(DetallePedidoPage));
        Routing.RegisterRoute("formulariopedido", typeof(PedidoFormularioPage));
        Routing.RegisterRoute("formularioviaje", typeof(ViajeFormularioPage));
        Routing.RegisterRoute("detalleviaje", typeof(DetalleViajePage));

        Loaded += OnLoaded;
    }

    /// <summary>
    /// Al abrir la app: si hay una sesión guardada y vigente, entra directo al inicio.
    /// Si no, se queda en el login (la primera pantalla del Shell).
    /// </summary>
    private async void OnLoaded(object? sender, EventArgs e)
    {
        if (_iniciado)
            return;
        _iniciado = true;

        await _sesion.CargarAsync();
        ActualizarMenu();

        if (_sesion.EstaActiva)
            await GoToAsync("//inicio");
        if (_sesion.EstaActiva)
        {
            _ = _push.RegistrarSiCorrespondeAsync();
            await GoToAsync("//inicio");
        }
    }

    /// <summary>
    /// Muestra u oculta las opciones segun el rol. Es solo comodidad para el usuario:
    /// la seguridad real la aplica la API (responde 403 si el rol no tiene permiso).
    /// </summary>
    public void ActualizarMenu()
    {
        var usuario = _sesion.Actual;
        bool esJefe = usuario?.Rol == Rol.Jefe;
        bool esSecretaria = usuario?.Rol == Rol.Secretaria;
        bool esEmpleado = usuario?.Rol == Rol.Empleado;

        ItemViajes.IsVisible = esJefe || esSecretaria;
        ItemNotificaciones.IsVisible = esJefe || esSecretaria;
        ItemMisEntregas.IsVisible = esEmpleado;
        ItemUsuarios.IsVisible = esJefe;
        ItemConfiguracion.IsVisible = esJefe;
        ItemViajes.IsVisible = true;
        ItemBitacora.IsVisible = esJefe || esSecretaria;

        LblNombre.Text = usuario?.Nombre ?? string.Empty;
        LblRol.Text = usuario?.Rol.ToString() ?? string.Empty;
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync("Cerrar sesión", "¿Desea cerrar la sesión?", "Sí", "No");
        if (!confirmar)
            return;
        // Primero se avisa a la API (necesita la sesion todavia activa), despues se cierra.
        await _push.DesregistrarAsync();
        await _sesion.CerrarAsync();
        await _sesion.CerrarAsync();
        ActualizarMenu();
        FlyoutIsPresented = false;
        await GoToAsync("//login");
    }
}//Fin de la clase AppShell