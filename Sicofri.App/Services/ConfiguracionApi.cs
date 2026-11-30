namespace Sicofri.App.Services;

/// <summary>
/// Datos de conexion con la API de Sicofri.
/// </summary>
public static class ConfiguracionApi
{
    /// <summary>Dirección de la API publicada en Azure. Termina en "/".</summary>
    public const string UrlBase = "https://sicofri-api-calimar.azurewebsites.net/";

    /// <summary>
    /// Tiempo máximo de espera por respuesta. Es generoso porque la base de datos en Neon
    /// se "duerme" cuando no se usa y tarda unos segundos en despertar en la primera consulta.
    /// </summary>
    public static readonly TimeSpan TiempoEspera = TimeSpan.FromSeconds(30);
}//Fin de la clase ConfiguracionApi