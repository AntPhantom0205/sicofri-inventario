namespace Sicofri.App.Services;

/// <summary>
/// Navegación entre pantallas y mensajes al usuario. Los ViewModels usan este servicio
/// en lugar de tocar las pantallas directamente (separación de MVVM).
/// </summary>
public interface INavegacionService
{
    Task IrAInicioAsync();
    Task IrALoginAsync();
    Task MostrarMensajeAsync(string titulo, string mensaje);
    Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí", string cancelar = "No");

    /// <summary>
    /// Abre una ruta registrada, opcionalmente con parametros 
    /// (por ejemplo, idUbicacion).
    /// </summary>
    Task IrAAsync(string ruta, IDictionary<string, object>? parametros = null);
}//Fin de la interfaz INavegacionService