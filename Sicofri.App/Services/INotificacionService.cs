using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Notificaciones;

namespace Sicofri.App.Services;

/// <summary>
/// Notificaciones de caducidad (Jefe y Secretaria; revisar, solo el Jefe).
/// </summary>
public interface INotificacionService
{
    /// <summary>
    /// atendida: null = todas, false = pendientes, true = atendidas. Las pendientes vienen primero.
    /// </summary>
    Task<ResultadoPaginado<NotificacionDto>> BuscarAsync(bool? atendida, int pagina, int tamanoPagina);

    Task<int> ContarPendientesAsync();

    Task<NotificacionDto> AtenderAsync(int idNotificacion);

    /// <summary>
    /// Ejecuta la revision de caducidades sin esperar a las 6:00 a. m. Solo el Jefe.
    /// </summary>
    Task<ResultadoRevisionDto> RevisarAsync();
}//Fin de la interfaz INotificacionService