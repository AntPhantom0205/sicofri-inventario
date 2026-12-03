using Sicofri.Shared.Dtos.Configuracion;

namespace Sicofri.App.Services;

public class ConfiguracionService : IConfiguracionService
{
    private readonly IApiClient _api;

    public ConfiguracionService(IApiClient api)
    {
        _api = api;
    }

    public Task<ConfiguracionDto> ObtenerAsync()
    {
        return _api.GetAsync<ConfiguracionDto>("api/configuracion");
    }//Fin del metodo ObtenerAsync

    public Task<ConfiguracionDto> ActualizarAsync(ActualizarConfiguracionRequest datos)
    {
        return _api.PutAsync<ActualizarConfiguracionRequest, ConfiguracionDto>("api/configuracion", datos);
    }//Fin del metodo ActualizarAsync
}//Fin de la clase ConfiguracionService