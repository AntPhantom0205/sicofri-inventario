using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class TrasladosPage : ContentPage
{
    private readonly TrasladosViewModel _viewModel;

    public TrasladosPage(TrasladosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    /// <summary>
    /// Al aparecer (tambien al volver de un traslado) se recarga desde el principio.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase TrasladoPage