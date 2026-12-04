using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class BitacoraEntregasPage : ContentPage
{
    private readonly BitacoraEntregasViewModel _viewModel;

    public BitacoraEntregasPage(BitacoraEntregasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase BitacoraEntregasPage