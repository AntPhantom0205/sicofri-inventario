using Sicofri.Shared.Dtos.Traslados;
using System.Globalization;
using Sicofri.Shared.Dtos;

namespace Sicofri.App.Services;

public class TrasladoService : ITrasladoService
{
    private readonly IApiClient _api;

    public TrasladoService(IApiClient api)
    {
        _api = api;
    }

    public Task<MovimientoDto> TrasladarAsync(CrearTrasladoRequest datos)
    {
        return _api.PostAsync<CrearTrasladoRequest, MovimientoDto>("api/traslados", datos);
    }//Fin del metodo TrasladarAsync

    public Task<ResultadoPaginado<MovimientoDto>> ObtenerBitacoraAsync(
    string? producto, DateOnly? desde, DateOnly? hasta, int pagina, int tamanoPagina)
    {
        var parametros = new List<string>
        {
            $"pagina={pagina}",
            $"tamanoPagina={tamanoPagina}"
        };

        if (!string.IsNullOrWhiteSpace(producto))
            parametros.Add($"producto={Uri.EscapeDataString(producto.Trim())}");

        // La API espera las fechas como AAAA-MM-DD, sin importar el idioma del teléfono.
        if (desde.HasValue)
            parametros.Add($"desde={desde.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        if (hasta.HasValue)
            parametros.Add($"hasta={hasta.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        return _api.GetAsync<ResultadoPaginado<MovimientoDto>>(
            "api/traslados/bitacora?" + string.Join("&", parametros));
    }//Fin del metodo ObtenerBitacoraAsync

}//Fin de la clase TrasladoService