using Sicofri.Shared.Dtos.Productos;

namespace Sicofri.App.Services;

public class ProductoService : IProductoService
{
    private readonly IApiClient _api;

    public ProductoService(IApiClient api)
    {
        _api = api;
    }

    public Task<List<ProductoDto>> BuscarAsync(string? texto, int? idUbicacion)
    {
        var parametros = new List<string>();

        if (!string.IsNullOrWhiteSpace(texto))
            parametros.Add($"nombre={Uri.EscapeDataString(texto.Trim())}");

        if (idUbicacion.HasValue)
            parametros.Add($"idUbicacion={idUbicacion.Value}");

        string ruta = "api/productos";
        if (parametros.Count > 0)
            ruta += "?" + string.Join("&", parametros);

        return _api.GetAsync<List<ProductoDto>>(ruta);
    }
}//Fin de la clase ProductoService