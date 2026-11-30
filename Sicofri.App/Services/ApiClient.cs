using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sicofri.Shared.Dtos;

namespace Sicofri.App.Services;

/// <summary>
/// Todas las peticiones de la app pasan por aqui.
/// </summary>
public class ApiClient : IApiClient
{
    /// <summary>
    /// Mismo formato de JSON que usa la API: nombres en camelCase y enums como texto ("Jefe", "Armado").
    /// </summary>
    public static readonly JsonSerializerOptions OpcionesJson = CrearOpcionesJson();

    private readonly HttpClient _http;
    private readonly ISesionService _sesion;

    public ApiClient(ISesionService sesion)
    {
        _sesion = sesion;
        _http = new HttpClient
        {
            BaseAddress = new Uri(ConfiguracionApi.UrlBase),
            Timeout = ConfiguracionApi.TiempoEspera
        };
    }

    //Metodos publicos

    public async Task<T> GetAsync<T>(string ruta)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Get, ruta, contenido: null);
        return await LeerAsync<T>(respuesta);
    }//Fin del metodo EnviarAsync

    public async Task<TRespuesta> PostAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Post, ruta, JsonContent.Create(cuerpo, options: OpcionesJson));
        return await LeerAsync<TRespuesta>(respuesta);
    }//Fin del metodo PostAsync

    public async Task<TRespuesta> PutAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Put, ruta, JsonContent.Create(cuerpo, options: OpcionesJson));
        return await LeerAsync<TRespuesta>(respuesta);
    }//Fin del metodo PutAsync

    public async Task<TRespuesta> PutAsync<TRespuesta>(string ruta)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Put, ruta, contenido: null);
        return await LeerAsync<TRespuesta>(respuesta);
    }//Fin del metodo PutAsync

    public async Task PutSinRespuestaAsync<TCuerpo>(string ruta, TCuerpo cuerpo)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Put, ruta, JsonContent.Create(cuerpo, options: OpcionesJson));
    }//Fin del metodo PutSinRespuestaAsync

    public async Task DeleteAsync(string ruta)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Delete, ruta, contenido: null);
    }//Fin del metodo DeleteAsync

    /// <summary>
    /// Envia la petición con el token de la sesion. Si la API responde con error,
    /// lanza ApiException con el mensaje que envio la API.
    /// </summary>
    private async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string ruta, HttpContent? contenido)
    {
        using var peticion = new HttpRequestMessage(metodo, ruta) { Content = contenido };

        if (_sesion.Actual is not null)
            peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sesion.Actual.Token);

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _http.SendAsync(peticion);
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("El servidor tardó demasiado en responder. Intente de nuevo.");
        }
        catch (HttpRequestException)
        {
            throw new ApiException("No se pudo conectar con el servidor. Revise su conexión a internet.");
        }

        if (respuesta.IsSuccessStatusCode)
            return respuesta;

        //La API respondio con un error
        using (respuesta)
        {
            var error = await LeerErrorAsync(respuesta);
            string mensaje = error?.Mensaje ?? MensajePorCodigo(respuesta.StatusCode);

            // Token vencido o invalido: se cierra la sesion local.
            if (respuesta.StatusCode == HttpStatusCode.Unauthorized && _sesion.Actual is not null)
                await _sesion.CerrarAsync();

            throw new ApiException(mensaje, respuesta.StatusCode, error?.Errores);
        }
    }//Fin de la clase LeerErrorAsync

    private static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta)
    {
        try
        {
            var resultado = await respuesta.Content.ReadFromJsonAsync<T>(OpcionesJson);
            return resultado ?? throw new ApiException("El servidor devolvió una respuesta vacía.");
        }
        catch (JsonException)
        {
            throw new ApiException("No se pudo leer la respuesta del servidor.");
        }
    }//Fin del metodo LeerAsync

    /// <summary>Intenta leer el ErrorResponse de la API; si no viene en ese formato, 
    /// devuelve null.</summary>
    private static async Task<ErrorResponse?> LeerErrorAsync(HttpResponseMessage respuesta)
    {
        try
        {
            return await respuesta.Content.ReadFromJsonAsync<ErrorResponse>(OpcionesJson);
        }
        catch
        {
            return null;
        }
    }//Fin del metodo LeerErrorAsync

    /// <summary>Mensaje de respaldo cuando la API no envio uno propio.</summary>
    private static string MensajePorCodigo(HttpStatusCode codigo) => codigo switch
    {
        HttpStatusCode.Unauthorized => "Debe iniciar sesión de nuevo.",
        HttpStatusCode.Forbidden => "No tiene permiso para realizar esta acción.",
        HttpStatusCode.NotFound => "No se encontró la información solicitada.",
        HttpStatusCode.ServiceUnavailable => "El servidor no está disponible en este momento. Intente en unos minutos.",
        _ => "Ocurrió un error inesperado. Intente de nuevo."
    };//Fin del metodo MensajePorCodigo

    private static JsonSerializerOptions CrearOpcionesJson()
    {
        var opciones = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        opciones.Converters.Add(new JsonStringEnumConverter());
        return opciones;
    }//Fin de la clase CrearOpcionesJson
}//Fin de la clase ApiClient