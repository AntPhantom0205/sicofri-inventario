using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Pedidos;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

public class PedidoService : IPedidoService
{
    private readonly IApiClient _api;

    public PedidoService(IApiClient api)
    {
        _api = api;
    }

    public Task<ResultadoPaginado<PedidoResumenDto>> BuscarAsync(
        EstadoPedido? estado, string? busqueda, int pagina, int tamanoPagina)
    {
        var parametros = new List<string>
        {
            $"pagina={pagina}",
            $"tamanoPagina={tamanoPagina}"
        };

        if (estado.HasValue)
            parametros.Add($"estado={estado.Value}");

        if (!string.IsNullOrWhiteSpace(busqueda))
            parametros.Add($"busqueda={Uri.EscapeDataString(busqueda.Trim())}");

        return _api.GetAsync<ResultadoPaginado<PedidoResumenDto>>(
            "api/pedidos?" + string.Join("&", parametros));
    }//Fin del metodo BuscarAsync

    public Task<PedidoDto> ObtenerAsync(int idPedido)
    {
        return _api.GetAsync<PedidoDto>($"api/pedidos/{idPedido}");
    }//Fin del metodo ObtenerAsync

    public Task<PedidoDto> CancelarAsync(int idPedido)
    {
        // PUT sin cuerpo: el metodo de ApiClient que solo recibe la ruta.
        return _api.PutAsync<PedidoDto>($"api/pedidos/{idPedido}/cancelar");
    }//Fin del metodo CancelarAsync

    public Task<PedidoDto> CrearAsync(CrearPedidoRequest datos)
    {
        return _api.PostAsync<CrearPedidoRequest, PedidoDto>("api/pedidos", datos);
    }//Fin del metodo CrearAsync

    public Task<PedidoDto> ActualizarAsync(int idPedido, ActualizarPedidoRequest datos)
    {
        return _api.PutAsync<ActualizarPedidoRequest, PedidoDto>($"api/pedidos/{idPedido}", datos);
    }//Fin del metodo ActualizarAsync

}//Fin de la clase PedidoService