using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Auth;

namespace Sicofri.App;

// PRUEBA TEMPORAL:se borra en la Fase A3, cuando exista la pantalla de login.
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCounterClicked(object? sender, EventArgs e)
    {
        var api = IPlatformApplication.Current!.Services.GetRequiredService<IApiClient>();

        try
        {
            await api.PostAsync<LoginRequest, LoginResponse>(
                "api/auth/login", new LoginRequest("usuario_de_prueba", "contrasena_falsa"));

            await DisplayAlertAsync("Resultado", "Inició sesión (no debería pasar con datos falsos).", "OK");
        }
        catch (ApiException ex)
        {
            await DisplayAlertAsync("Respuesta de la API",
                $"Código: {(int?)ex.CodigoEstado}\nMensaje: {ex.Message}", "OK");
        }
    }
}//Fin de la clase MainPage