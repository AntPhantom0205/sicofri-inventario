using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

/// <summary>
/// Viajes de entrega. En la G2 se agrega Mis entregas y en la G3 la bitacora.
/// </summary>
public interface IViajeService
{
    Task<ResultadoPaginado<ViajeResumenDto>> BuscarAsync(EstadoViaje? estado, int pagina, int tamanoPagina);
    Task<ViajeDto> ObtenerAsync(int idViaje);
    Task<List<EncargadoDto>> ObtenerEmpleadosAsync();
    Task<ViajeDto> CrearAsync(CrearViajeRequest datos);
    Task<ViajeDto> ActualizarAsync(int idViaje, ActualizarViajeRequest datos);
    Task EliminarAsync(int idViaje);
    Task<ViajeDto> IniciarAsync(int idViaje);
    Task<ViajeDto> EntregarPedidoAsync(int idViaje, int idPedido);
    /// <summary>
    /// Los viajes Programados y En curso del empleado con sesion (el que esta en curso primero).
    /// </summary>
    Task<List<ViajeDto>> ObtenerMisEntregasAsync();
    /// <summary>
    /// Historial de viajes (Jefe y Secretaria), con filtros opcionales.
    /// </summary>
    Task<ResultadoPaginado<BitacoraViajeDto>> ObtenerBitacoraAsync(
        EstadoViaje? estado, DateOnly? desde, DateOnly? hasta, int? idEmpleado, int pagina, int tamanoPagina);

}//Fin de la interfaz IViajeService