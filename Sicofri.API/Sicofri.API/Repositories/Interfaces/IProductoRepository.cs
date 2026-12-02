using Sicofri.API.Entities;

namespace Sicofri.API.Repositories.Interfaces;

/// <summary>
/// Acceso a lotes de producto y a las ubicaciones donde se almacenan.
/// </summary>

public interface IProductoRepository
{
    Task<Producto?> ObtenerPorIdAsync(int idProducto);
    Task<List<Producto>> BuscarAsync(string? nombre, int? idUbicacion, bool incluirAgotados);
    Task<List<Producto>> ObtenerConCaducidadHastaAsync(DateOnly fechaLimite);

    /// <summary>
    /// True si el lote tiene traslados, pedidos o notificaciones (cualquier historial).
    /// </summary>
    Task<bool> TieneHistorialAsync(int idProducto);

    /// <summary>
    /// True si algun pedido Armado o EnViaje saco kilos de este lote.
    /// </summary>
    Task<bool> TienePedidosPendientesAsync(int idProducto);

    Task<Ubicacion?> ObtenerUbicacionAsync(int idUbicacion);
    Task<List<Ubicacion>> ObtenerUbicacionesConExistenciasAsync();
    Task AgregarAsync(Producto producto);
    void Eliminar(Producto producto);
    Task GuardarCambiosAsync();

    /// <summary>
    /// Las notificaciones sin atender de un lote, para cerrarlas al eliminarlo.
    /// </summary>
    Task<List<Notificacion>> ObtenerNotificacionesPendientesAsync(int idProducto);

}//Fin de la interfaz IProductoRepository
