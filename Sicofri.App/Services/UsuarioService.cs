using Sicofri.Shared.Dtos.Usuarios;

namespace Sicofri.App.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IApiClient _api;

    public UsuarioService(IApiClient api)
    {
        _api = api;
    }

    public Task<List<UsuarioDto>> ObtenerTodosAsync()
    {
        return _api.GetAsync<List<UsuarioDto>>("api/usuarios");
    }//Fin del metodo ObtenerTodosAsync

    public Task<UsuarioDto> ObtenerAsync(int idUsuario)
    {
        return _api.GetAsync<UsuarioDto>($"api/usuarios/{idUsuario}");
    }//Fin del metodo ObtenerAsync

    public Task<UsuarioDto> CrearAsync(CrearUsuarioRequest datos)
    {
        return _api.PostAsync<CrearUsuarioRequest, UsuarioDto>("api/usuarios", datos);
    }//Fin del metodo CrearAsync

    public Task<UsuarioDto> ActualizarAsync(int idUsuario, ActualizarUsuarioRequest datos)
    {
        return _api.PutAsync<ActualizarUsuarioRequest, UsuarioDto>($"api/usuarios/{idUsuario}", datos);
    }//Fin del metodo ActualizarAsync

    public Task DesactivarAsync(int idUsuario)
    {
        return _api.DeleteAsync($"api/usuarios/{idUsuario}");
    }//Fin del metodo DesactivarAsync
}//Fin de la clase UsuarioService