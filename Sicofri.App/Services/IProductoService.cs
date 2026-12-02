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
}//Fin de la Interfaz IProductoService