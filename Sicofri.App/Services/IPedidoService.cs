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

    /// <summary>Arma un pedido y descuenta los kilos. Todos los roles.</summary>
    Task<PedidoDto> CrearAsync(CrearPedidoRequest datos);

    /// <summary>Reemplaza las líneas de un pedido Armado. Jefe y Secretaria.</summary>
    Task<PedidoDto> ActualizarAsync(int idPedido, ActualizarPedidoRequest datos);

}//Fin de la interfaz IPedidoService