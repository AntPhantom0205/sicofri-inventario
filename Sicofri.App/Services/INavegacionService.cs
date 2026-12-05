namespace Sicofri.App.Services;

/// <summary>
/// Navegación entre pantallas y mensajes al usuario. Los ViewModels usan este servicio
/// en lugar de tocar las pantallas directamente (separación de MVVM).
/// </summary>
public interface INavegacionService
{
    Task IrAInicioAsync();
    Task IrALoginAsync();

    /// <summary>
    /// Muestra un mensaje con un solo boton (Aceptar).
    /// Por defecto es de exito; para errores o avisos se indica el tipo.
    /// </summary>
    Task MostrarMensajeAsync(string titulo, string mensaje, TipoDialogo tipo = TipoDialogo.Exito);

    /// <summary>
    /// Pregunta Si/No. esPeligroso = true pinta el boton de aceptar en rojo
    /// (para eliminar, cancelar o desactivar: acciones que no se deshacen).
    /// </summary>
    Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí", string cancelar = "No",
                              bool esPeligroso = false);

    /// <summary>
    /// Abre una ruta registrada, opcionalmente con parametros 
    /// (por ejemplo, idUbicacion).
    /// </summary>
    Task IrAAsync(string ruta, IDictionary<string, object>? parametros = null);

    /// <summary>
    /// True mientras hay un cuadro de mensaje en pantalla (incluido el momento en que se cierra).
    /// </summary>
    bool HayDialogoAbierto { get; }
}//Fin de la interfaz INavegacionService