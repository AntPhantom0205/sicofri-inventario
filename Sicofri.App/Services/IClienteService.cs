using Sicofri.Shared.Dtos.Clientes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

/// <summary>
/// Clientes: todos consultan y registran; Jefe y Secretaria editan y eliminan.
/// </summary>
public interface IClienteService
{
    Task<List<ClienteDto>> BuscarAsync(string? nombre, Provincia? provincia);
    Task<ClienteDto> ObtenerAsync(int idCliente);
    Task<ClienteDto> CrearAsync(CrearClienteRequest datos);
    Task<ClienteDto> ActualizarAsync(int idCliente, ActualizarClienteRequest datos);
    Task EliminarAsync(int idCliente);

    /// <summary>
    /// Las 7 provincias con sus clientes y entregas (datos del mapa).
    /// </summary>
    Task<List<ProvinciaClientesDto>> ObtenerPorProvinciaAsync();
}//Fin de la interfaz IClienteService