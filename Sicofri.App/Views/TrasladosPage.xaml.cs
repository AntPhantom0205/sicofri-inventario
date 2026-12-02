using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class TrasladosPage : ContentPage
{
    public TrasladosPage(TrasladosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }//Fin del constructor TrasladosPage
}//Fin de la clase TrasladosPage