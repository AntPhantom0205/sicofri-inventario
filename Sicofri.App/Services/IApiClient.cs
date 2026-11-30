namespace Sicofri.App.Services;

/// <summary>
/// Comunicacion con la API de Sicofri. Agrega el token automaticamente y convierte
/// cualquier error en una ApiException con un mensaje en espanol.
/// </summary>
public interface IApiClient
{
    Task<T> GetAsync<T>(string ruta);
    Task<TRespuesta> PostAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo);
    Task<TRespuesta> PutAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo);
    Task<TRespuesta> PutAsync<TRespuesta>(string ruta);
    Task PutSinRespuestaAsync<TCuerpo>(string ruta, TCuerpo cuerpo);
    Task DeleteAsync(string ruta);
}//Fin de la interfaz IApiClient