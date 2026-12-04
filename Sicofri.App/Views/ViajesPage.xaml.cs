using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class ViajesPage : ContentPage
{
    private readonly ViajesViewModel _viewModel;

    public ViajesPage(ViajesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;

        // Los ToolbarItem no tienen IsVisible: si el rol no programa viajes, se quita
        // el boton.
        if (!viewModel.PuedeProgramar)
            ToolbarItems.Remove(BotonProgramar);
    }//Fin del constructor

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase ViajesPage