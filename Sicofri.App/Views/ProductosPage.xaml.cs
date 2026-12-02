using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class ProductosPage : ContentPage
{
    private readonly ProductosViewModel _viewModel;

    public ProductosPage(ProductosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    /// <summary>Cada vez que aparece se recarga (por ejemplo, al volver del formulario en la C2).</summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }
}//Fin de la clase ProductosPage