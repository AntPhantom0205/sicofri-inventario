using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Usuarios;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Crear o editar un usuario (Secretaria o Empleado).
/// Al editar, la contrasena solo se cambia si se marca "Restablecer contrasena".
/// </summary>
public partial class UsuarioFormularioViewModel : ViewModelBase, IQueryAttributable
{
    // Mismos límites que UsuarioService de la API.
    private const int LargoMaximoNombre = 60;
    private const int LargoMaximoUsuario = 30;
    private const int LargoMinimoContrasena = 8;

    private readonly IUsuarioService _usuarios;

    private int? _idUsuario;
    private bool _cargado;
    private UsuarioDto? _usuarioOriginal;

    public UsuarioFormularioViewModel(IUsuarioService usuarios, INavegacionService navegacion)
        : base(navegacion)
    {
        _usuarios = usuarios;

        Titulo = "Nuevo usuario";
        Nombre = string.Empty;
        NombreUsuario = string.Empty;
        Contrasena = string.Empty;
        ConfirmarContrasena = string.Empty;
        MensajeError = string.Empty;
        OcultarContrasena = true;
        RolSeleccionado = Roles[1]; // Empleado, el mas comun
    }//Fin del metodo UsuarioFormularioViewModel

    public List<OpcionRol> Roles { get; } = new()
    {
        new(Rol.Secretaria, "Secretaria"),
        new(Rol.Empleado, "Empleado")
    };

    //Modo

    [ObservableProperty]
    public partial string Titulo { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsNuevo))]
    [NotifyPropertyChangedFor(nameof(MuestraContrasena))]
    public partial bool EsEdicion { get; set; }

    public bool EsNuevo => !EsEdicion;

    //Campos

    [ObservableProperty]
    public partial string Nombre { get; set; }

    [ObservableProperty]
    public partial string NombreUsuario { get; set; }

    [ObservableProperty]
    public partial OpcionRol? RolSeleccionado { get; set; }

    /// <summary>Solo al editar: si se marca, aparecen los campos de contraseña nueva.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MuestraContrasena))]
    public partial bool CambiarContrasena { get; set; }

    /// <summary>Al crear siempre se pide contraseña; al editar, solo si se va a restablecer.</summary>
    public bool MuestraContrasena => EsNuevo || CambiarContrasena;

    [ObservableProperty]
    public partial string Contrasena { get; set; }

    [ObservableProperty]
    public partial string ConfirmarContrasena { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconoContrasena))]
    public partial bool OcultarContrasena { get; set; }

    /// <summary>
    /// Ojo abierto = "mostrar la contraseña"; 
    /// ojo tachado = "ocultarla" (igual que el login).
    /// </summary>
    public string IconoContrasena => OcultarContrasena ? "icono_ojo.png" : "icono_ojo_tachado.png";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    //Carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idUsuario", out var valor) && valor is int idUsuario)
            _idUsuario = idUsuario;
    }//Fin delmetodo ApplyQueryAttributes

    public async Task AlAparecerAsync()
    {
        if (_cargado || _idUsuario is not int id)
            return;

        await EjecutarAsync(async () =>
        {
            var usuario = await _usuarios.ObtenerAsync(id);
            _usuarioOriginal = usuario;

            EsEdicion = true;
            Titulo = "Editar usuario";
            Nombre = usuario.Nombre;
            NombreUsuario = usuario.NombreUsuario;
            RolSeleccionado = Roles.FirstOrDefault(r => r.Rol == usuario.Rol);

            _cargado = true;
        });
    }//Fin del metodo AlAparecerAsync

    // ---------- Reacciones ----------

    /// <summary>
    /// Si se desmarca "Restablecer contrasena", se borra lo escrito.
    /// </summary>
    partial void OnCambiarContrasenaChanged(bool value)
    {
        if (!value)
        {
            Contrasena = string.Empty;
            ConfirmarContrasena = string.Empty;
        }
    }//Fin del metodo OnCambiarContrasenaChanged

    [RelayCommand]
    private void AlternarContrasena()
    {
        OcultarContrasena = !OcultarContrasena;
    }//Fin del metodo   AlternarContrasena

    //Guardar

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;

        var errores = Validar();
        if (errores.Count > 0)
        {
            MensajeError = "Revise lo siguiente:\n• " + string.Join("\n• ", errores);
            return;
        }

        string nombre = Nombre.Trim();
        // La API guarda el usuario en minúsculas; se muestra igual en el mensaje.
        string usuario = NombreUsuario.Trim().ToLowerInvariant();
        var rol = RolSeleccionado!.Rol;

        await EjecutarAsync(async () =>
        {
            if (_idUsuario is int id)
            {
                await _usuarios.ActualizarAsync(id, new ActualizarUsuarioRequest(
                    Nombre: nombre,
                    NombreUsuario: usuario,
                    Rol: rol,
                    NuevaContrasena: CambiarContrasena ? Contrasena : null));

                string detalle = CambiarContrasena
                    ? " La contraseña se restableció: comuníquesela al usuario en persona."
                    : string.Empty;

                await Navegacion.MostrarMensajeAsync("Usuario actualizado",
                    $"Los datos de {nombre} se guardaron correctamente.{detalle}");
            }
            else
            {
                await _usuarios.CrearAsync(new CrearUsuarioRequest(
                    Nombre: nombre,
                    NombreUsuario: usuario,
                    Contrasena: Contrasena,
                    Rol: rol));

                await Navegacion.MostrarMensajeAsync("Usuario creado",
                    $"Se creó la cuenta de {nombre} con el usuario «{usuario}». Comuníquele la contraseña en persona.");
            }

            await Navegacion.IrAAsync("..");
        }, alError: mensaje => MensajeError = mensaje);
    }//Fin del metodo GuardarAsync

    /// <summary>
    /// Las mismas reglas de la API, para avisar todo de una vez antes de enviar.
    /// </summary>
    private List<string> Validar()
    {
        var errores = new List<string>();

        string nombre = Nombre.Trim();
        if (nombre.Length == 0)
            errores.Add("Digite el nombre completo.");
        else if (nombre.Length > LargoMaximoNombre)
            errores.Add($"El nombre completo debe tener máximo {LargoMaximoNombre} caracteres.");

        string usuario = NombreUsuario.Trim();
        if (usuario.Length == 0)
            errores.Add("Digite el nombre de usuario.");
        else if (usuario.Contains(' '))
            errores.Add("El nombre de usuario no puede tener espacios.");
        else if (usuario.Length > LargoMaximoUsuario)
            errores.Add($"El nombre de usuario debe tener máximo {LargoMaximoUsuario} caracteres.");

        if (RolSeleccionado is null)
            errores.Add("Seleccione el rol.");

        // La contrasena NO se recorta con Trim: un espacio puede ser parte de ella a proposito.
        if (MuestraContrasena)
        {
            if (Contrasena.Length < LargoMinimoContrasena)
                errores.Add($"La contraseña debe tener al menos {LargoMinimoContrasena} caracteres.");
            else if (Contrasena != ConfirmarContrasena)
                errores.Add("Las contraseñas no coinciden.");
        }

        return errores;
    }//Fin del metodo Validar

    //Desactivar

    [RelayCommand]
    private async Task DesactivarAsync()
    {
        if (_usuarioOriginal is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync(
          "Desactivar usuario",
          $"¿Desactivar a {_usuarioOriginal.Nombre}? Ya no podrá iniciar sesión y dejará de aparecer en la lista. " +
          "Esta acción no se puede deshacer desde la aplicación.",
          esPeligroso: true);

        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            await _usuarios.DesactivarAsync(_usuarioOriginal.IdUsuario);
            await Navegacion.MostrarMensajeAsync("Usuario desactivado",
                $"{_usuarioOriginal.Nombre} ya no puede iniciar sesión.");
            await Navegacion.IrAAsync("..");
        });
    }//Fin del metodo DesactivarAsync
}//Fin de la clase UsuarioFormularioViewModel