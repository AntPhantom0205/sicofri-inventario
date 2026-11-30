using Microsoft.Extensions.DependencyInjection;

namespace Sicofri.App
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // El diseno de Sicofri es claro: se ignora el modo oscuro
            // del dispositivo.
            UserAppTheme = AppTheme.Light;
        }//Fin del constructor

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // En Windows la barra de la ventana
            // no usa el ApplicationTitle del .csproj: se define aqui.
            return new Window(new AppShell()) { Title = "Sicofri" };
        }//FIn del metodo CreateWindow
    }//Fin de la clase
}//Fin del namespace