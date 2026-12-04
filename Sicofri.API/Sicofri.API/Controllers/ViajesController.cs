using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sicofri.API.Security;
using Sicofri.API.Services.Interfaces;
using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.API.Controllers;

/// <summary>
/// Viajes de entrega. Todos los roles consultan; Jefe y Secretaria programan y eliminan;
/// los encargados (o Jefe y Secretaria) modifican un viaje Programado;
/// los encargados (o el Jefe) lo inician y registran las entregas.
/// </summary>
[ApiController]
[Route("api/viajes")]
[Authorize]
public class ViajesController : ControllerBase
{
    private const string RolesAdministrativos = $"{nameof(Rol.Jefe)},{nameof(Rol.Secretaria)}";
    private const string RolesDeRuta = $"{nameof(Rol.Jefe)},{nameof(Rol.Empleado)}";

    private readonly IViajeService _viajeService;

    public ViajesController(IViajeService viajeService)
    {
        _viajeService = viajeService;
    }

    /// <summary>Lista de viajes con filtros por estado y rango de fechas. Todos los roles.</summary>
    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<ViajeResumenDto>>> Buscar(
        [FromQuery] EstadoViaje? estado,
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20)
    {
        return Ok(await _viajeService.BuscarAsync(estado, desde, hasta, pagina, tamanoPagina));
    }//Fin del metodo Buscar

    /// <summary>Detalle de un viaje. Todos los roles.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ViajeDto>> ObtenerPorId(int id)
    {
        return Ok(await _viajeService.ObtenerPorIdAsync(id));
    }//Fin del metodo ObtenerPorId

    /// <summary>
    /// "Mis entregas": los viajes Programados y EnCurso del empleado con sesión,
    /// con todo el detalle para la ruta. Primero el que está en curso.
    /// </summary>
    [HttpGet("mis-entregas")]
    [Authorize(Roles = nameof(Rol.Empleado))]
    public async Task<ActionResult<List<ViajeDto>>> ObtenerMisEntregas()
    {
        return Ok(await _viajeService.ObtenerMisEntregasAsync(User.ObtenerIdUsuario()));
    }//Fin del metodo ObtenerMisEntregas

    /// <summary>
    /// Empleados activos que pueden ser encargados de un viaje (solo id y nombre).
    /// Todos los roles: la Secretaria la necesita para programar y el empleado encargado para modificar.
    /// </summary>
    [HttpGet("empleados")]
    public async Task<ActionResult<List<EncargadoDto>>> ObtenerEmpleados()
    {
        return Ok(await _viajeService.ObtenerEmpleadosAsync());
    }//Fin del metodo ObtenerEmpleados

    /// <summary>
    /// Bitacora de entregas: historial de todos los viajes.
    /// Filtros opcionales: rango de fechas, empleado encargado y estado.
    /// </summary>
    [HttpGet("bitacora")]
    [Authorize(Roles = RolesAdministrativos)]
    public async Task<ActionResult<ResultadoPaginado<BitacoraViajeDto>>> ObtenerBitacora(
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta,
        [FromQuery] int? idEmpleado,
        [FromQuery] EstadoViaje? estado,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20)
    {
        return Ok(await _viajeService.ObtenerBitacoraAsync(estado, desde, hasta, idEmpleado, pagina, tamanoPagina));
    }//Fin del metodo ObtenerMisEntregas

    /// <summary>Programa un viaje con 1 a 3 empleados y sus pedidos.</summary>
    [HttpPost]
    [Authorize(Roles = RolesAdministrativos)]
    public async Task<ActionResult<ViajeDto>> Crear(CrearViajeRequest datos)
    {
        var viaje = await _viajeService.CrearAsync(datos, User.ObtenerIdUsuario());
        return StatusCode(StatusCodes.Status201Created, viaje);
    }//Fin del metodo Crear

    /// <summary>
    /// Modifica un viaje Programado. Jefe y Secretaria, cualquiera;
    /// un empleado, solo si es encargado de ese viaje.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ViajeDto>> Actualizar(int id, ActualizarViajeRequest datos)
    {
        bool esAdministrativo = User.IsInRole(nameof(Rol.Jefe)) || User.IsInRole(nameof(Rol.Secretaria));
        return Ok(await _viajeService.ActualizarAsync(id, datos, User.ObtenerIdUsuario(), esAdministrativo));
    }//Fin del metodo Actualizar

    /// <summary>Elimina un viaje Programado; sus pedidos quedan libres.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = RolesAdministrativos)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _viajeService.EliminarAsync(id);
        return NoContent();
    }//Fin del metodo Eliminar

    /// <summary>Inicia el viaje: pasa a EnCurso y sus pedidos a EnViaje. 
    /// Encargados o Jefe.</summary>
    [HttpPut("{id:int}/iniciar")]
    [Authorize(Roles = RolesDeRuta)]
    public async Task<ActionResult<ViajeDto>> Iniciar(int id)
    {
        return Ok(await _viajeService.IniciarAsync(id, User.ObtenerIdUsuario(), User.IsInRole(nameof(Rol.Jefe))));
    }//Fin del metodo Iniciar

    /// <summary>Marca un pedido del viaje como entregado. Encargados o Jefe.</summary>
    [HttpPut("{id:int}/pedidos/{idPedido:int}/entregar")]
    [Authorize(Roles = RolesDeRuta)]
    public async Task<ActionResult<ViajeDto>> EntregarPedido(int id, int idPedido)
    {
        return Ok(await _viajeService.EntregarPedidoAsync(id, idPedido, User.ObtenerIdUsuario(), User.IsInRole(nameof(Rol.Jefe))));
    }//Fin del metodo EntregarPedido
}//Fin de la clase ViajesController