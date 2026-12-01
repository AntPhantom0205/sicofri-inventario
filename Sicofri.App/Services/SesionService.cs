using System.Text.Json;
using Sicofri.Shared.Dtos.Auth;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

/// <summary>
/// Guarda la sesion en SecureStorage: el almacenamiento cifrado del sistema operativo
/// (Keystore en Android, Credential Locker en Windows). Sobrevive aunque se cierre la app.
/// </summary>
public class SesionService : ISesionService
{
    private const string ClaveSesion = "sicofri_sesion";

    public LoginResponse? Actual { get; private set; }

    /// <summary>
    /// Se da un minuto de margen: si al token le falta menos de eso para vencer,
    /// se considera vencido, para no enviar una peticion que la API va a rechazar.
    /// </summary>
    public bool EstaActiva => Actual is not null && Actual.Expira > DateTime.UtcNow.AddMinutes(1);

    public bool TieneRol(Rol rol) => Actual?.Rol == rol;

    public async Task CargarAsync()
    {
        try
        {
            string? json = await SecureStorage.Default.GetAsync(ClaveSesion);
            Actual = string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<LoginResponse>(json, ApiClient.OpcionesJson);

            if (Actual is not null && !EstaActiva)
                await CerrarAsync();
        }
        catch
        {
            // Si el dato guardado esta daaado o el almacenamiento falla,
            // se empieza sin sesion.
            await CerrarAsync();
        }
    }

    public async Task GuardarAsync(LoginResponse sesion)
    {
        Actual = sesion;

        try
        {
            string json = JsonSerializer.Serialize(sesion, ApiClient.OpcionesJson);
            await SecureStorage.Default.SetAsync(ClaveSesion, json);
        }
        catch
        {
            // Si el almacenamiento cifrado no esta disponible, la sesion sigue activa en memoria;
            // solo que no se recordara al cerrar la app.
        }
    }//Fin del metodo GuardarAsync

    public Task CerrarAsync()
    {
        Actual = null;

        try
        {
            SecureStorage.Default.Remove(ClaveSesion);
        }
        catch
        {
            // Nada que borrar o almacenamiento no disponible.
        }

        return Task.CompletedTask;
    }//Fin del metodo CerrarAsync
}//Fin de la clase SessionService