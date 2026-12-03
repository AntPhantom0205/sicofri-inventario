using Sicofri.Shared.Dtos.Notificaciones;

namespace Sicofri.App.Services;

/// <summary>
/// Notificaciones de caducidad. Por ahora solo la revision manual (Fase E2).
/// </summary>
public interface INotificacionService
{
    /// <summary>
    /// Ejecuta la revision de caducidades sin esperar a las 6:00 a. m.
    /// </summary>
    Task<ResultadoRevisionDto> RevisarAsync();
}//Fin de la interfaz INotificacionService