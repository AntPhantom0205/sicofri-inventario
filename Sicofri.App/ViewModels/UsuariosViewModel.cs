using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Usuarios;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Lista de usuarios activos. El Jefe aparece primero y no se edita desde aqui.
/// </summary>
public partial class UsuariosViewModel : ViewModelBase
{
    private readonly IUsuarioService _usuarios;

    public UsuariosViewModel(IUsuarioService usuarios, INavegacionService navegacion)
        : base(navegacion)
    {
        _usuarios = usuarios;
        Resumen = string.Empty;
    }

    public ObservableCollection<UsuarioDto> Usuarios { get; } = new();

    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    /// <summary>
    /// El usuario tocado en la lista (mismo patron que las ubicaciones del dashboard).
    /// </summary>
    [ObservableProperty]
    public partial UsuarioDto? UsuarioElegido { get; set; }

    public Task AlAparecerAsync() => CargarAsync();

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var lista = await _usuarios.ObtenerTodosAsync();

            // El Jefe primero; despues los demas por nombre.
            var ordenados = lista
                .OrderBy(u => u.Rol == Rol.Jefe ? 0 : 1)
                .ThenBy(u => u.Nombre);

            Usuarios.Clear();
            foreach (var usuario in ordenados)
                Usuarios.Add(usuario);

            Resumen = $"{Usuarios.Count} usuario(s) activo(s)";
        });

        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    partial void OnUsuarioElegidoChanged(UsuarioDto? value)
    {
        if (value is not null)
            AbrirUsuarioCommand.Execute(value);
    }//Fin del metodo OnUsuarioElegidoChanged

    [RelayCommand]
    private async Task AbrirUsuarioAsync(UsuarioDto usuario)
    {
        if (usuario.Rol == Rol.Jefe)
        {
            await Navegacion.MostrarMensajeAsync("Cuenta del Jefe",
     "La cuenta del Jefe no se modifica desde esta pantalla.",
     TipoDialogo.Informacion);
        }
        else
        {
            await EjecutarAsync(() => Navegacion.IrAAsync("formulariousuario", new Dictionary<string, object>
            {
                ["idUsuario"] = usuario.IdUsuario
            }));
        }

        UsuarioElegido = null;
    }//Fin del metodo AbrirUsuarioAsync

    [RelayCommand]
    private Task NuevoAsync()
    {
        return Navegacion.IrAAsync("formulariousuario");
    }//Fin del metodo NuevoAsync
}//Fin del metodo UsuariosViewModel