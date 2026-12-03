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
}//Fin de la interfaz IClienteService