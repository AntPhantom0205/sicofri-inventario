using Sicofri.Shared.Enums;

namespace Sicofri.App.Helpers;

/// <summary>
/// Textos para mostrar los estados de un pedido.
/// </summary>
public static class TextosPedido
{
    /// <summary>
    /// EnViaje → "En viaje". Los demás se escriben igual que el enum.
    /// </summary>
    public static string NombreEstado(EstadoPedido estado) => estado switch
    {
        EstadoPedido.Armado => "Armado",
        EstadoPedido.EnViaje => "En viaje",
        EstadoPedido.Entregado => "Entregado",
        EstadoPedido.Cancelado => "Cancelado",
        _ => estado.ToString()
    };
}//Fin de la clase TextosPedido