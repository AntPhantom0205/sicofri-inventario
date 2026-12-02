using Sicofri.Shared.Dtos.Productos;

namespace Sicofri.App.Services;

/// <summary>
/// Consultas y operaciones sobre los lotes de producto.
/// </summary>
public interface IProductoService
{
    /// <summary>
    /// Lotes vigentes con existencia. Busca por nombre o proveedor y/o filtra por
    /// ubicacion.
    /// </summary>
    Task<List<ProductoDto>> BuscarAsync(string? texto, int? idUbicacion);
    /// <summary>Un lote por su id (404 si no existe o fue eliminado).</summary>
    Task<ProductoDto> ObtenerAsync(int idProducto);

    Task<ProductoDto> CrearAsync(CrearProductoRequest datos);

    Task<ProductoDto> ActualizarAsync(int idProducto, ActualizarProductoRequest datos);

    /// <summary>
    /// Solo Jefe y Secretaria. La API decide si es borrado real, 
    /// logico o si no se permite.
    /// </summary>
    Task EliminarAsync(int idProducto);
}//Fin de la Interfaz IProductoService