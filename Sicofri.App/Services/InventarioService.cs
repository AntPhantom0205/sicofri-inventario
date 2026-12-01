using Sicofri.Shared.Dtos.Inventario;

namespace Sicofri.App.Services;

public class InventarioService : IInventarioService
{
    private readonly IApiClient _api;

    public InventarioService(IApiClient api)
    {
        _api = api;
    }

    public Task<List<ResumenUbicacionDto>> ObtenerResumenAsync()
    {
        return _api.GetAsync<List<ResumenUbicacionDto>>("api/inventario/ubicaciones");
    }//Fin del metodo ObtenerResumenAsync

    public Task<int> ContarNotificacionesPendientesAsync()
    {
        return _api.GetAsync<int>("api/notificaciones/pendientes/cantidad");
    }//Fin del metodo ContarNotificacionesPendientesAsync
}//Fin de la clase InventarioService