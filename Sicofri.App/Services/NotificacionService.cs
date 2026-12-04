using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Notificaciones;

namespace Sicofri.App.Services;

public class NotificacionService : INotificacionService
{
    private readonly IApiClient _api;

    public NotificacionService(IApiClient api)
    {
        _api = api;
    }

    public Task<ResultadoPaginado<NotificacionDto>> BuscarAsync(bool? atendida, int pagina, int tamanoPagina)
    {
        string ruta = $"api/notificaciones?pagina={pagina}&tamanoPagina={tamanoPagina}";

        // "true" y "false" en minusculas, como los espera la URL.
        if (atendida.HasValue)
            ruta += $"&atendida={(atendida.Value ? "true" : "false")}";

        return _api.GetAsync<ResultadoPaginado<NotificacionDto>>(ruta);
    }

    public Task<int> ContarPendientesAsync()
        => _api.GetAsync<int>("api/notificaciones/pendientes/cantidad");

    public Task<NotificacionDto> AtenderAsync(int idNotificacion)
        => _api.PutAsync<NotificacionDto>($"api/notificaciones/{idNotificacion}/atender");

    public Task<ResultadoRevisionDto> RevisarAsync()
        => _api.PostAsync<object, ResultadoRevisionDto>("api/notificaciones/revisar", new { });
}//Fin de la clase NotificacionService