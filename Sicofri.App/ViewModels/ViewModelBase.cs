using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using Sicofri.App.Services;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Lo que comparten todos los ViewModels: el indicador de "cargando"
/// y el manejo uniforme de errores de la API.
/// </summary>
public abstract partial class ViewModelBase : ObservableObject
{
    protected INavegacionService Navegacion { get; }

    protected ViewModelBase(INavegacionService navegacion)
    {
        Navegacion = navegacion;
    }

    /// <summary>True mientras se espera una respuesta de la API (muestra el indicador de carga).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoEstaOcupado))]
    public partial bool EstaOcupado { get; set; }

    public bool NoEstaOcupado => !EstaOcupado;

    /// <summary>
    /// Si la sesion vencio hay que mandar al usuario al login?
    /// La pantalla de login lo desactiva, porque ahi un 401 significa "contraseña incorrecta".
    /// </summary>
    protected virtual bool RedirigirSiSesionExpira => true;

    /// <summary>
    /// Ejecuta una accion que habla con la API, con manejo de errores uniforme.
    /// alError: si se indica, el error se muestra en la pantalla (ej. un texto rojo)
    /// en lugar de una ventana emergente.
    /// </summary>
    protected async Task EjecutarAsync(Func<Task> accion, Action<string>? alError = null)
    {
        if (EstaOcupado || Navegacion.HayDialogoAbierto)
            return;

        EstaOcupado = true;
        try
        {
            await accion();
        }
        catch (ApiException ex) when (ex.SesionExpirada && RedirigirSiSesionExpira)
        {
            await Navegacion.MostrarMensajeAsync("Sesión expirada", ex.Message, TipoDialogo.Error);
            await Navegacion.IrALoginAsync();
        }
        catch (ApiException ex)
        {
            await MostrarErrorAsync(ex.Message, alError);
        }
        catch (Exception ex)
        {
            // Detalle técnico para el desarrollador: aparece en la ventana Salida de Visual Studio.
            System.Diagnostics.Debug.WriteLine($"[Sicofri] Error inesperado: {ex}");

            // Error de la propia app (no de la API): se registra para depurar.
            Debug.WriteLine(ex);
            await MostrarErrorAsync("Ocurrió un error inesperado en la aplicación.", alError);
        }
        finally
        {
            EstaOcupado = false;
        }
    }//Fin del metodo EjecutarAsync

    private async Task MostrarErrorAsync(string mensaje, Action<string>? alError)
    {
        if (alError is not null)
            alError(mensaje);
        else
            await Navegacion.MostrarMensajeAsync("Atención", mensaje, TipoDialogo.Error);
    }//Fin de la clase MostrarErrorAsync
}//Fin de la clase ViewModelBase