using Sicofri.Shared.Dtos.Productos;

namespace Sicofri.App.Services;

public class ProductoService : IProductoService
{
    private readonly IApiClient _api;

    public ProductoService(IApiClient api)
    {
        _api = api;
    }

    public Task<List<ProductoDto>> BuscarAsync(string? texto, int? idUbicacion, bool incluirAgotados = false)
    {
        var parametros = new List<string>();

        if (!string.IsNullOrWhiteSpace(texto))
            parametros.Add($"nombre={Uri.EscapeDataString(texto.Trim())}");

        if (idUbicacion.HasValue)
            parametros.Add($"idUbicacion={idUbicacion.Value}");

        if (incluirAgotados)
            parametros.Add("incluirAgotados=true");

        string ruta = "api/productos";
        if (parametros.Count > 0)
            ruta += "?" + string.Join("&", parametros);

        return _api.GetAsync<List<ProductoDto>>(ruta);
    }//Fin del metodo BuscarAsync

    public Task<ProductoDto> ObtenerAsync(int idProducto)
    {
        return _api.GetAsync<ProductoDto>($"api/productos/{idProducto}");
    }//Fin del metodo ObtenerAsync

    public Task<ProductoDto> CrearAsync(CrearProductoRequest datos)
    {
        return _api.PostAsync<CrearProductoRequest, ProductoDto>("api/productos", datos);
    }//Fin del metodo CrearAsync

    public Task<ProductoDto> ActualizarAsync(int idProducto, ActualizarProductoRequest datos)
    {
        return _api.PutAsync<ActualizarProductoRequest, ProductoDto>($"api/productos/{idProducto}", datos);
    }//Fin del metodo ActualizarAsync

    public Task EliminarAsync(int idProducto)
    {
        return _api.DeleteAsync($"api/productos/{idProducto}");
    }//Fin del metodo EliminarAsync

}//Fin de la clase ProductoService