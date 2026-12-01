using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}//Fin de la clase