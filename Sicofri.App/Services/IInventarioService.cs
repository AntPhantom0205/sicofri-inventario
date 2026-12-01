using Sicofri.Shared.Dtos.Inventario;

namespace Sicofri.App.Services;

/// <summary>
/// Consultas del inventario y del resumen del dashboard.
/// </summary>
public interface IInventarioService
{
    /// <summary>
    /// Las 6 ubicaciones con sus lotes, kilos y lotes en riesgo.
    /// </summary>
    Task<List<ResumenUbicacionDto>> ObtenerResumenAsync();

    /// <summary>
    /// Cantidad de notificaciones pendientes (solo Jefe y Secretaria).
    /// </summary>
    Task<int> ContarNotificacionesPendientesAsync();
}//Fin de la interfaz IInventarioService