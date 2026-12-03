using Sicofri.Shared.Dtos.Notificaciones;

namespace Sicofri.App.Services;

public class NotificacionService : INotificacionService
{
    private readonly IApiClient _api;

    public NotificacionService(IApiClient api)
    {
        _api = api;
    }

    public Task<ResultadoRevisionDto> RevisarAsync()
    {
        return _api.PostAsync<object, ResultadoRevisionDto>("api/notificaciones/revisar", new { });
    }
}//Fin de la clase NotificacionService