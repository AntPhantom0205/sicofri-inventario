namespace Sicofri.App;

public partial class App : Application
{
    private readonly IServiceProvider _servicios;

    public App(IServiceProvider servicios)
    {
        // 1. Primero se cargan los colores y estilos de App.xaml.
        InitializeComponent();

        // El diseno de Sicofri es claro: se ignora el modo oscuro del dispositivo.
        UserAppTheme = AppTheme.Light;

        _servicios = servicios;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // 2. Recien ahora se crea el Shell, cuando los colores ya existen.
        var shell = _servicios.GetRequiredService<AppShell>();

        // En Windows la barra de la ventana no usa el ApplicationTitle del .csproj: se define aqui.
        return new Window(shell) { Title = "Sicofri" };
    }
}//Fin de la clase App