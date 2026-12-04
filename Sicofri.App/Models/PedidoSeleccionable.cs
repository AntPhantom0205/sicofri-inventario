using CommunityToolkit.Mvvm.ComponentModel;
using Sicofri.Shared.Dtos.Pedidos;

namespace Sicofri.App.Models;

/// <summary>
/// Un pedido Armado con su casilla, en el formulario del viaje.
/// </summary>
public partial class PedidoSeleccionable : ObservableObject
{
    public PedidoSeleccionable(PedidoResumenDto pedido)
    {
        Pedido = pedido;
    }

    public PedidoResumenDto Pedido { get; }

    [ObservableProperty]
    public partial bool Seleccionado { get; set; }
}//Fin de la clase PedidoSeleccionable