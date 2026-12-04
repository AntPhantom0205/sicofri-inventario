using Sicofri.App.ViewModels;

namespace Sicofri.App.Views;

public partial class MapaClientesPage : ContentPage
{
    private readonly MapaClientesViewModel _viewModel;

    public MapaClientesPage(MapaClientesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;

        // El ViewModel avisa cuando cambian los colores o la seleccion: se redibuja el mapa.
        _viewModel.MapaCambio += (_, _) => MapaVista.Invalidate();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AlAparecerAsync();
    }//Fin del metodo OnAppearing

    /// <summary>
    /// Toque (o clic en Windows) sobre el mapa. El punto viene relativo al GraphicsView,
    /// que es el mismo sistema de coordenadas que usa MapaDrawable al dibujar.
    /// </summary>
    private void OnMapaTocado(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length > 0)
            _viewModel.TocarMapa(e.Touches[0]);
    }//Fin del metodo OnMapaTocado
}//Fin de la clase MapaClientesPage