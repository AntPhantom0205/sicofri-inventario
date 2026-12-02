using Sicofri.Shared.Dtos.Traslados;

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
}//Fin de la clase TrasladoService