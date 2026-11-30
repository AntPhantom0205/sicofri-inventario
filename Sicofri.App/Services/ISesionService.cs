using Sicofri.Shared.Dtos.Auth;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

/// <summary>
/// Sesion del usuario: token y datos basicos, guardados de forma cifrada en el dispositivo.
/// </summary>
public interface ISesionService
{
    /// <summary>
    /// Datos de la sesion actual, o null si no hay sesion.
    /// </summary>
    LoginResponse? Actual { get; }

    /// <summary>
    /// True si hay una sesion y su token todavia no expira.
    /// </summary>
    bool EstaActiva { get; }

    /// <summary>
    /// Atajo para preguntar el rol del usuario con sesion.
    /// </summary>
    bool TieneRol(Rol rol);

    /// <summary>
    /// Carga la sesion guardada (se llama al abrir la app).
    /// </summary>
    Task CargarAsync();

    Task GuardarAsync(LoginResponse sesion);

    Task CerrarAsync();
}//Fin de la Interfaz ISesionService