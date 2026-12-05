using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Sicofri.App.Views;

namespace Sicofri.App.Services;

/// <summary>
/// Implementacion con Shell. "//inicio" y "//login" son rutas absolutas:
/// reemplazan la pantalla actual en lugar de apilarla (no se puede "regresar" al login).
/// Los mensajes usan DialogoPopup (diseño propio) en lugar del cuadro del sistema.
/// </summary>
public class NavegacionService : INavegacionService
{
    public bool HayDialogoAbierto { get; private set; }

    public async Task IrAInicioAsync()
    {
        if (Shell.Current is AppShell shell)
            shell.ActualizarMenu();

        await Shell.Current.GoToAsync("//inicio");
    }

    public async Task IrALoginAsync()
    {
        if (Shell.Current is AppShell shell)
            shell.ActualizarMenu();

        await Shell.Current.GoToAsync("//login");
    }

    public async Task MostrarMensajeAsync(string titulo, string mensaje, TipoDialogo tipo = TipoDialogo.Exito)
    {
        var dialogo = new DialogoPopup(titulo, mensaje, tipo, aceptar: "Aceptar", cancelar: null);
        await MostrarAsync(dialogo);
    }//Fin del metodo MostrarMensajeAsync

    public async Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí", string cancelar = "No",
                                           bool esPeligroso = false)
    {
        var tipo = esPeligroso ? TipoDialogo.Peligro : TipoDialogo.Pregunta;
        var dialogo = new DialogoPopup(titulo, mensaje, tipo, aceptar, cancelar);

        return await MostrarAsync(dialogo);
    }//Fin del metodo ConfirmarAsync

    public Task IrAAsync(string ruta, IDictionary<string, object>? parametros = null)
    {
        return parametros is null
            ? Shell.Current.GoToAsync(ruta)
            : Shell.Current.GoToAsync(ruta, parametros);
    }

    /// <summary>
    /// Muestra el cuadro encima de la pantalla actual, espera a que el usuario toque un boton
    /// y devuelve true (aceptar) o false (cancelar).
    /// </summary>
    /// <summary>
    /// Muestra el cuadro encima de la pantalla actual, espera a que el usuario toque un boton
    /// y devuelve true (aceptar) o false (cancelar).
    /// </summary>
    private async Task<bool> MostrarAsync(DialogoPopup dialogo)
    {
        var opciones = new PopupOptions
        {
            // Solo se cierra con los botones: una confirmacion nunca queda respondida por accidente.
            CanBeDismissedByTappingOutsideOfPopup = false,
            // Oscurece la pantalla de atras.
            PageOverlayColor = Color.FromArgb("#B3000000"),
            // Sin marco ni sombra del Popup: el Border de DialogoPopup ya dibuja la tarjeta.
            Shape = null,
            Shadow = null
        };

        // El Popup es una pagina modal: al cerrarse, la pantalla de atras "vuelve a aparecer"
        // (OnAppearing) antes de que este metodo termine. Mientras dure, avisamos que hay un cuadro.
        HayDialogoAbierto = true;
        try
        {
            var resultado = await Shell.Current.CurrentPage.ShowPopupAsync<bool>(dialogo, opciones, CancellationToken.None);
            return resultado.Result;
        }
        finally
        {
            HayDialogoAbierto = false;
        }
    }//Fin del metodo MostrarAsync
}//Fin de la clase NavegacionService