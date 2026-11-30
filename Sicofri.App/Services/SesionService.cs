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
        string json = JsonSerializer.Serialize(sesion, ApiClient.OpcionesJson);
        await SecureStorage.Default.SetAsync(ClaveSesion, json);
    }

    public Task CerrarAsync()
    {
        Actual = null;
        SecureStorage.Default.Remove(ClaveSesion);
        return Task.CompletedTask;
    }
}//Fin de la clase SessionService