using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class PedidosPage : ContentPage
{
    private readonly PedidosViewModel _viewModel;

    public PedidosPage(PedidosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase PedidosPage