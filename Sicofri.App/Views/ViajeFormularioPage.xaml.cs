using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class ViajeFormularioPage : ContentPage
{
    private readonly ViajeFormularioViewModel _viewModel;

    public ViajeFormularioPage(ViajeFormularioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }
}//Fin del metodo ViajeFormularioPage