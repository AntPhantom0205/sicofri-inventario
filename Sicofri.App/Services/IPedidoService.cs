using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Pedidos;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

/// <summary>Pedidos. En la F3 se agregan armar y modificar.</summary>
public interface IPedidoService
{
    /// <summary>busqueda: número ("PE-000012" o "12") o parte del nombre del cliente.</summary>
    Task<ResultadoPaginado<PedidoResumenDto>> BuscarAsync(
        EstadoPedido? estado, string? busqueda, int pagina, int tamanoPagina);

    Task<PedidoDto> ObtenerAsync(int idPedido);

    /// <summary>Solo Jefe y Secretaria, y solo si está Armado. Devuelve los kilos a sus lotes.</summary>
    Task<PedidoDto> CancelarAsync(int idPedido);
}//Fin de la interfaz IPedidoService