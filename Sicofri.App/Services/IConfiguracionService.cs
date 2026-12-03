using Sicofri.Shared.Dtos.Configuracion;

namespace Sicofri.App.Services;

/// <summary>
/// Parametros del sistema: dias de anticipacion para las alertas de caducidad.
/// </summary>
public interface IConfiguracionService
{
    Task<ConfiguracionDto> ObtenerAsync();

    /// <summary>
    /// Solo el Jefe.
    /// </summary>
    Task<ConfiguracionDto> ActualizarAsync(ActualizarConfiguracionRequest datos);
}//Fin de la interfaz IConfiguracionService