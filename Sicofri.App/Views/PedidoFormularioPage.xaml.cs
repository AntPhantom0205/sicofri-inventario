using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class PedidoFormularioPage : ContentPage
{
    private readonly PedidoFormularioViewModel _viewModel;

    public PedidoFormularioPage(PedidoFormularioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase PedidoFormularioPage