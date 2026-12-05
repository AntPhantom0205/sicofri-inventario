using Microsoft.Extensions.Logging;
using Sicofri.App.Services;
using Sicofri.App.ViewModels;
using Sicofri.App.Views;
using Microsoft.Maui.Handlers;
using Sicofri.App.Controls;
using CommunityToolkit.Maui;

namespace Sicofri.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
     .UseMauiApp<App>()
     .UseMauiCommunityToolkit()
     .ConfigureFonts(fonts =>
     {
               fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
               fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
               fonts.AddFont("Montserrat-Bold.ttf", "MontserratBold");
           });

        //Servicios (una instancia para toda la app)
        builder.Services.AddSingleton<ISesionService, SesionService>();
        builder.Services.AddSingleton<IApiClient, ApiClient>();
        builder.Services.AddSingleton<INavegacionService, NavegacionService>();
        builder.Services.AddSingleton<IProductoService, ProductoService>();
        builder.Services.AddSingleton<ITrasladoService, TrasladoService>();
        builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
        builder.Services.AddSingleton<IConfiguracionService, ConfiguracionService>();
        builder.Services.AddSingleton<INotificacionService, NotificacionService>();
        builder.Services.AddSingleton<IClienteService, ClienteService>();
        builder.Services.AddSingleton<IPedidoService, PedidoService>();
        builder.Services.AddSingleton<IViajeService, ViajeService>();
        builder.Services.AddSingleton<IPushService, PushService>();

        //Shell 
        builder.Services.AddSingleton<AppShell>();

        //Pantallas y ViewModels (una instancia nueva cada vez
        //que se abren)
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<InicioPage>();
        builder.Services.AddTransient<InicioViewModel>();
        builder.Services.AddTransient<PendientePage>();
        builder.Services.AddSingleton<IInventarioService, InventarioService>();
        builder.Services.AddTransient<ProductosPage>();
        builder.Services.AddTransient<ProductosViewModel>();
        builder.Services.AddTransient<LoteFormularioPage>();
        builder.Services.AddTransient<LoteFormularioViewModel>();
        builder.Services.AddTransient<TrasladosPage>();
        builder.Services.AddTransient<TrasladosViewModel>();
        builder.Services.AddTransient<TrasladoFormularioPage>();
        builder.Services.AddTransient<TrasladoFormularioViewModel>();
        builder.Services.AddTransient<UsuariosPage>();
        builder.Services.AddTransient<UsuariosViewModel>();
        builder.Services.AddTransient<UsuarioFormularioPage>();
        builder.Services.AddTransient<UsuarioFormularioViewModel>();
        builder.Services.AddTransient<ConfiguracionPage>();
        builder.Services.AddTransient<ConfiguracionViewModel>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ClienteFormularioPage>();
        builder.Services.AddTransient<ClienteFormularioViewModel>();
        builder.Services.AddTransient<PedidosPage>();
        builder.Services.AddTransient<PedidosViewModel>();
        builder.Services.AddTransient<DetallePedidoPage>();
        builder.Services.AddTransient<DetallePedidoViewModel>();
        builder.Services.AddTransient<PedidoFormularioPage>();
        builder.Services.AddTransient<PedidoFormularioViewModel>();
        builder.Services.AddTransient<ViajesPage>();
        builder.Services.AddTransient<ViajesViewModel>();
        builder.Services.AddTransient<ViajeFormularioPage>();
        builder.Services.AddTransient<ViajeFormularioViewModel>();
        builder.Services.AddTransient<DetalleViajePage>();
        builder.Services.AddTransient<DetalleViajeViewModel>();
        builder.Services.AddTransient<MisEntregasPage>();
        builder.Services.AddTransient<MisEntregasViewModel>();
        builder.Services.AddTransient<BitacoraEntregasPage>();
        builder.Services.AddTransient<BitacoraEntregasViewModel>();
        builder.Services.AddTransient<NotificacionesPage>();
        builder.Services.AddTransient<NotificacionesViewModel>();
        builder.Services.AddTransient<MapaClientesPage>();
        builder.Services.AddTransient<MapaClientesViewModel>();

        // Quita la linea/borde nativo de los controles "SinBorde" (ver Controls/PersonalizacionControles.cs).
        PersonalizacionControles.Aplicar();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}//Fin de la clase MauiProgram