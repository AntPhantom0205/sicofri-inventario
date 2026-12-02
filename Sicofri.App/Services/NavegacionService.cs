namespace Sicofri.App.Services;

/// <summary>
/// Implementacion con Shell. "//inicio" y "//login" son rutas absolutas:
/// reemplazan la pantalla actual en lugar de apilarla (no se puede "regresar" al login).
/// </summary>
public class NavegacionService : INavegacionService
{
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

    public Task MostrarMensajeAsync(string titulo, string mensaje)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, "Aceptar");
    }

    public Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí", string cancelar = "No")
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, aceptar, cancelar);
    }
    public Task IrAAsync(string ruta, IDictionary<string, object>? parametros = null)
    {
        return parametros is null
            ? Shell.Current.GoToAsync(ruta)
            : Shell.Current.GoToAsync(ruta, parametros);
    }
}//Fin de la clase NavegacionService