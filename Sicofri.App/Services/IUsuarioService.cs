using Sicofri.Shared.Dtos.Usuarios;

namespace Sicofri.App.Services;

/// <summary>
/// Administracion de cuentas. Todas las rutas son exclusivas del Jefe.
/// </summary>
public interface IUsuarioService
{
    /// <summary>
    /// Los usuarios activos.
    /// </summary>
    Task<List<UsuarioDto>> ObtenerTodosAsync();

    Task<UsuarioDto> ObtenerAsync(int idUsuario);

    Task<UsuarioDto> CrearAsync(CrearUsuarioRequest datos);

    Task<UsuarioDto> ActualizarAsync(int idUsuario, ActualizarUsuarioRequest datos);

    /// <summary>
    /// La API lo llama "eliminar", pero lo que hace es desactivar la cuenta.
    /// </summary>
    Task DesactivarAsync(int idUsuario);
}//Fin de la interfaz IUsuarioService