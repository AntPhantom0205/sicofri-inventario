using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Auth;

namespace Sicofri.App.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IApiClient _api;
    private readonly ISesionService _sesion;
    private readonly IPushService _push;

    public LoginViewModel(IApiClient api, ISesionService sesion, IPushService push, INavegacionService navegacion)
        : base(navegacion)
    {
        _api = api;
        _sesion = sesion;
        _push = push;

        NombreUsuario = string.Empty;
        Contrasena = string.Empty;
        MensajeError = string.Empty;
        OcultarContrasena = true;
    }

    [ObservableProperty]
    public partial string NombreUsuario { get; set; }

    [ObservableProperty]
    public partial string Contrasena { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconoContrasena))]
    public partial bool OcultarContrasena { get; set; }

    /// <summary>Ojo abierto = "mostrar la contraseña"; ojo tachado = "ocultarla".</summary>
    public string IconoContrasena => OcultarContrasena ? "icono_ojo.png" : "icono_ojo_tachado.png";

    /// <summary>Version de la app (sale del .csproj: ApplicationDisplayVersion).</summary>
    public string PieDePagina { get; } =
        $"v{AppInfo.Current.VersionString} • Todos los derechos reservados • Calimar";

    /// <summary>
    /// En el login, un 401 es "contrasena incorrecta", no "sesion vencida".
    /// </summary>
    protected override bool RedirigirSiSesionExpira => false;

    [RelayCommand]
    private void AlternarContrasena()
    {
        OcultarContrasena = !OcultarContrasena;
    }

    /// <summary>
    /// En Sicofri solo el Jefe puede cambiar contrasenas, así que no hay recuperacion automatica en la app.
    /// </summary>
    [RelayCommand]
    private Task OlvidoContrasenaAsync()
    {
        return Navegacion.MostrarMensajeAsync(
     "¿Olvidó su contraseña?",
     "Solicite al Jefe que restablezca su contraseña.",
     TipoDialogo.Informacion);
    }

    [RelayCommand]
    private async Task IniciarSesionAsync()
    {
        MensajeError = string.Empty;

        if (string.IsNullOrWhiteSpace(NombreUsuario) || string.IsNullOrEmpty(Contrasena))
        {
            MensajeError = "Ingrese el usuario y la contraseña.";
            return;
        }

        await EjecutarAsync(async () =>
        {
            var respuesta = await _api.PostAsync<LoginRequest, LoginResponse>(
                "api/auth/login", new LoginRequest(NombreUsuario.Trim(), Contrasena));

            await _sesion.GuardarAsync(respuesta);

            // Por seguridad, la contrasena no se queda en memoria despues de entrar.
            Contrasena = string.Empty;

            // Se registra el celular para avisos push sin esperar: si tarda o falla, no frena el inicio de sesión.
            // Solo hace algo si el usuario es el Jefe y la app corre en Android.
            _ = _push.RegistrarSiCorrespondeAsync();

            await Navegacion.IrAInicioAsync();
        },
        alError: mensaje => MensajeError = mensaje);
    }//Fin del metodo IniciarSesionAsync
}//Fin de la clase LoginViewModel