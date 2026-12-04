using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class DetalleViajePage : ContentPage
{
    private readonly DetalleViajeViewModel _viewModel;

    public DetalleViajePage(DetalleViajeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    /// <summary>Se recarga cada vez que aparece (por ejemplo, al volver de modificarlo).</summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }
}//Fin de la clase DetalleViajePage