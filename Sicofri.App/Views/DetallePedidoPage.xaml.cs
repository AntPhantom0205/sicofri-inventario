using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class DetallePedidoPage : ContentPage
{
    private readonly DetallePedidoViewModel _viewModel;

    public DetallePedidoPage(DetallePedidoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin del metodo DetallePedidoPage