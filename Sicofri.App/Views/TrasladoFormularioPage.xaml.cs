using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class TrasladoFormularioPage : ContentPage
{
    private readonly TrasladoFormularioViewModel _viewModel;

    public TrasladoFormularioPage(TrasladoFormularioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase TrasladoFormularioPage