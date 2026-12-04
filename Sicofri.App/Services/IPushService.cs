namespace Sicofri.App.Services;

/// <summary>
/// Registro del celular para recibir avisos push de Firebase.
/// Solo aplica al Jefe y solo en Android; en los demás casos no hace nada.
/// Nunca lanza excepciones: si falla, la app sigue funcionando sin avisos.
/// </summary>
public interface IPushService
{
    /// <summary>
    /// Pide permiso, obtiene el token de Firebase y lo envía a la API.
    /// </summary>
    Task RegistrarSiCorrespondeAsync();

    /// <summary>
    /// Le dice a la API que este celular ya no debe recibir avisos (al cerrar sesion).
    /// </summary>
    Task DesregistrarAsync();
}//Fin de la interfaz IPushService