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
}//Fin de la interfaz INavegacionService