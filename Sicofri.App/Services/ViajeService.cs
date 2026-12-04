using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;
using System.Globalization;

namespace Sicofri.App.Services;

public class ViajeService : IViajeService
{
    private readonly IApiClient _api;

    public ViajeService(IApiClient api)
    {
        _api = api;
    }

    public Task<ResultadoPaginado<ViajeResumenDto>> BuscarAsync(EstadoViaje? estado, int pagina, int tamanoPagina)
    {
        string ruta = $"api/viajes?pagina={pagina}&tamanoPagina={tamanoPagina}";
        if (estado.HasValue)
            ruta += $"&estado={estado.Value}";

        return _api.GetAsync<ResultadoPaginado<ViajeResumenDto>>(ruta);
    }//Fin del metodo BuscarAsync

    public Task<ViajeDto> ObtenerAsync(int idViaje)
        => _api.GetAsync<ViajeDto>($"api/viajes/{idViaje}");

    public Task<List<EncargadoDto>> ObtenerEmpleadosAsync()
        => _api.GetAsync<List<EncargadoDto>>("api/viajes/empleados");

    public Task<ViajeDto> CrearAsync(CrearViajeRequest datos)
        => _api.PostAsync<CrearViajeRequest, ViajeDto>("api/viajes", datos);

    public Task<ViajeDto> ActualizarAsync(int idViaje, ActualizarViajeRequest datos)
        => _api.PutAsync<ActualizarViajeRequest, ViajeDto>($"api/viajes/{idViaje}", datos);

    public Task EliminarAsync(int idViaje)
        => _api.DeleteAsync($"api/viajes/{idViaje}");

    public Task<ViajeDto> IniciarAsync(int idViaje)
        => _api.PutAsync<ViajeDto>($"api/viajes/{idViaje}/iniciar");

    public Task<ViajeDto> EntregarPedidoAsync(int idViaje, int idPedido)
        => _api.PutAsync<ViajeDto>($"api/viajes/{idViaje}/pedidos/{idPedido}/entregar");
    public Task<List<ViajeDto>> ObtenerMisEntregasAsync()
      => _api.GetAsync<List<ViajeDto>>("api/viajes/mis-entregas");
    public Task<ResultadoPaginado<BitacoraViajeDto>> ObtenerBitacoraAsync(
       EstadoViaje? estado, DateOnly? desde, DateOnly? hasta, int? idEmpleado, int pagina, int tamanoPagina)
    {
        var parametros = new List<string> { $"pagina={pagina}", $"tamanoPagina={tamanoPagina}" };

        if (estado.HasValue)
            parametros.Add($"estado={estado.Value}");

        if (desde.HasValue)
            parametros.Add($"desde={desde.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        if (hasta.HasValue)
            parametros.Add($"hasta={hasta.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        if (idEmpleado.HasValue)
            parametros.Add($"idEmpleado={idEmpleado.Value}");

        return _api.GetAsync<ResultadoPaginado<BitacoraViajeDto>>(
            "api/viajes/bitacora?" + string.Join("&", parametros));
    }//Fin del metodo ObtenerBitacoraAsync

}//Fin de la clase ViajeService