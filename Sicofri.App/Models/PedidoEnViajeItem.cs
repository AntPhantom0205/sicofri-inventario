using Sicofri.Shared.Dtos.Viajes;

namespace Sicofri.App.Models;

/// <summary>
/// Un pedido dentro del detalle de un viaje, con los textos ya armados y si
/// quien mira puede marcarlo como entregado. Se usa en el detalle (G1) y en Mis entregas (G2).
/// </summary>
public record PedidoEnViajeItem(int IdViaje, PedidoEnViajeDto Pedido, bool PuedeEntregar)
{
    public bool TieneTelefono => !string.IsNullOrWhiteSpace(Pedido.Telefono);

    /// <summary>"Maria Rojas · 2661-0000", solo lo que exista.</summary>
    public string TextoContacto => string.Join(" · ",
        new[] { Pedido.NombreContacto, Pedido.Telefono }.Where(t => !string.IsNullOrWhiteSpace(t)));

    public bool TieneContacto => TextoContacto.Length > 0;

    /// <summary>Una linea por producto: "Filete de tilapia · 12.00 kg".</summary>
    public string TextoProductos => string.Join("\n",
        Pedido.Lineas.Select(l => $"{l.Producto} · {l.Cantidad:N2} kg"));

    public string TextoEntregado => Pedido.FechaHoraEntregado is DateTimeOffset fecha
        ? $"Entregado por {Pedido.EntregadoPor} el {fecha:dd/MM/yyyy HH:mm}"
        : string.Empty;

    public bool TieneEntrega => Pedido.FechaHoraEntregado.HasValue;
}//Fin de la clase PedidoEnViajeItem