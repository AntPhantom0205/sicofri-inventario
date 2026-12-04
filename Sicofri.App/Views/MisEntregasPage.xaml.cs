using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class MisEntregasPage : ContentPage
{
    private readonly MisEntregasViewModel _viewModel;

    public MisEntregasPage(MisEntregasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }
}//Fin de la clase MisEntregasPage