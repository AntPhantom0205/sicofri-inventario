using Sicofri.Shared.Dtos.Clientes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Services;

public class ClienteService : IClienteService
{
    private readonly IApiClient _api;

    public ClienteService(IApiClient api)
    {
        _api = api;
    }

    public Task<List<ClienteDto>> BuscarAsync(string? nombre, Provincia? provincia)
    {
        var parametros = new List<string>();

        if (!string.IsNullOrWhiteSpace(nombre))
            parametros.Add($"nombre={Uri.EscapeDataString(nombre.Trim())}");

        // ASP.NET Core acepta el nombre del enum en la URL: provincia=SanJose
        if (provincia.HasValue)
            parametros.Add($"provincia={provincia.Value}");

        string ruta = "api/clientes";
        if (parametros.Count > 0)
            ruta += "?" + string.Join("&", parametros);

        return _api.GetAsync<List<ClienteDto>>(ruta);
    }//Fin del metodo BuscarAsync

    public Task<ClienteDto> ObtenerAsync(int idCliente)
    {
        return _api.GetAsync<ClienteDto>($"api/clientes/{idCliente}");
    }//Fin del metodo ObtenerAsync

    public Task<ClienteDto> CrearAsync(CrearClienteRequest datos)
    {
        return _api.PostAsync<CrearClienteRequest, ClienteDto>("api/clientes", datos);
    }//Fin del metodo CrearAsync

    public Task<ClienteDto> ActualizarAsync(int idCliente, ActualizarClienteRequest datos)
    {
        return _api.PutAsync<ActualizarClienteRequest, ClienteDto>($"api/clientes/{idCliente}", datos);
    }//Fin del metodo ActualizarAsync

    public Task EliminarAsync(int idCliente)
    {
        return _api.DeleteAsync($"api/clientes/{idCliente}");
    }//Fin del metodo EliminarAsync 

    public Task<List<ProvinciaClientesDto>> ObtenerPorProvinciaAsync()
    {
        return _api.GetAsync<List<ProvinciaClientesDto>>("api/clientes/por-provincia");
    }//Fin del metodo ObtenerPorProvinciaAsync

}//Fin de la clase ClienteService