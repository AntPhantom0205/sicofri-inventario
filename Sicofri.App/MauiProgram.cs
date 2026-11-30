using CommunityToolkit.Mvvm;
using Microsoft.Extensions.Logging;
using Sicofri.App.Services;

namespace Sicofri.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        //Servicios de Sicofri
        // Singleton: una sola instancia mientras la app este abierta.
        // La sesion y la conexion con la API se comparten entre todas las pantallas.
        builder.Services.AddSingleton<ISesionService, SesionService>();
        builder.Services.AddSingleton<IApiClient, ApiClient>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}//Fin de la clase MauiProgram