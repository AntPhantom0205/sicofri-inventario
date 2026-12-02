using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class LoteFormularioPage : ContentPage
{
    private readonly LoteFormularioViewModel _viewModel;

    public LoteFormularioPage(LoteFormularioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }
}//Fin de la clase LoteFormularioPage