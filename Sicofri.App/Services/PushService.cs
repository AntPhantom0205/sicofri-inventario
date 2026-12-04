using System.Diagnostics;
using Sicofri.Shared.Dtos.Auth;
using Sicofri.Shared.Enums;
#if ANDROID
using Android.Gms.Extensions;
using Firebase.Messaging;
#endif

namespace Sicofri.App.Services;

public class PushService : IPushService
{
    private const string RutaDispositivo = "api/auth/dispositivo";

    private readonly IApiClient _api;
    private readonly ISesionService _sesion;

    public PushService(IApiClient api, ISesionService sesion)
    {
        _api = api;
        _sesion = sesion;
    }//Fin del constructor PushService

    public async Task RegistrarSiCorrespondeAsync()
    {
        // La API solo le envía avisos al Jefe.
        if (!_sesion.TieneRol(Rol.Jefe))
            return;

        try
        {
            string? token = await ObtenerTokenAsync();
            if (string.IsNullOrEmpty(token))
                return;

            await _api.PutSinRespuestaAsync(RutaDispositivo, new RegistrarDispositivoRequest(token));
            Debug.WriteLine("[Sicofri] Dispositivo registrado para avisos push.");
        }
        catch (Exception ex)
        {
            // Sin avisos push la app funciona igual: no se interrumpe al usuario.
            Debug.WriteLine($"[Sicofri] No se pudo registrar el dispositivo: {ex}");
        }
    }//Fin del metodo RegistrarSiCorrespondeAsync

    public async Task DesregistrarAsync()
    {
#if ANDROID
        if (!_sesion.TieneRol(Rol.Jefe))
            return;

        try
        {
            // null = "este celular ya no recibe avisos". Debe enviarse ANTES de cerrar la sesión,
            // porque la ruta necesita el token de acceso del usuario.
            await _api.PutSinRespuestaAsync(RutaDispositivo, new RegistrarDispositivoRequest(null));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Sicofri] No se pudo desregistrar el dispositivo: {ex}");
        }
#else
        // En Windows no se toca: la API guarda un solo token por usuario, y borrarlo desde aquí
        // dejaría al celular del Jefe sin avisos.
        await Task.CompletedTask;
#endif
    }//Fin del metodo DesregistrarAsync

    /// <summary>
    /// El token de Firebase de este celular, o null si no aplica o no hay permiso.
    /// </summary>
    private static async Task<string?> ObtenerTokenAsync()
    {
#if ANDROID
        // Android 13+: hay que pedir permiso para mostrar notificaciones (en versiones anteriores ya está concedido).
        var permiso = await MainThread.InvokeOnMainThreadAsync(
            () => Permissions.RequestAsync<Permissions.PostNotifications>());

        if (permiso != PermissionStatus.Granted)
            return null;

        var token = await FirebaseMessaging.Instance.GetToken().AsAsync<Java.Lang.String>();
        return token?.ToString();
#else
        await Task.CompletedTask;
        return null;
#endif
    }//Fin del metodo ObtenerTokenAsync
}//Fin de la clase PushService