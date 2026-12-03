using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class ClienteFormularioPage : ContentPage
{
    private readonly ClienteFormularioViewModel _viewModel;

    public ClienteFormularioPage(ClienteFormularioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase ClienteFormularioPage