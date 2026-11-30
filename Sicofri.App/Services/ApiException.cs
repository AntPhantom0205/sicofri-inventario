using System.Net;

namespace Sicofri.App.Services;

/// <summary>
/// Error al comunicarse con la API. El Message siempre es un texto en espanol
/// listo para mostrarle al usuario.
/// </summary>
public class ApiException : Exception
{
    /// <summary>
    /// Codigo HTTP devuelto por la API (null si ni siquiera hubo respuesta, ej. sin internet).
    /// </summary>
    public HttpStatusCode? CodigoEstado { get; }

    /// <summary>
    /// Errores por campo, cuando la API los envía (ej. "fechaIngreso": [...]).
    /// </summary>
    public Dictionary<string, string[]>? Errores { get; }

    /// <summary>
    /// True cuando el token vencio o ya no es valido: hay que volver al inicio de sesion.
    /// </summary>
    public bool SesionExpirada => CodigoEstado == HttpStatusCode.Unauthorized;

    public ApiException(string mensaje, HttpStatusCode? codigoEstado = null, Dictionary<string, string[]>? errores = null)
        : base(mensaje)
    {
        CodigoEstado = codigoEstado;
        Errores = errores;
    }//Fin del metodo ApiException
}//Fin de la clase ApiException