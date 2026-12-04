using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class NotificacionesPage : ContentPage
{
    private readonly NotificacionesViewModel _viewModel;

    public NotificacionesPage(NotificacionesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;

        // La revision manual es solo del Jefe (la Secretaria recibiria
        // un 403).
        if (!viewModel.PuedeRevisar)
            ToolbarItems.Remove(BotonRevisar);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing
}//Fin de la clase NotificacionesPage