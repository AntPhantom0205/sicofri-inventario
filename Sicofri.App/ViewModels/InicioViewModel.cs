using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Inventario;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Dashboard: saludo, resumen general del inventario y una tarjeta 
/// por ubicacion.
/// </summary>
public partial class InicioViewModel : ViewModelBase
{
    private readonly ISesionService _sesion;
    private readonly IInventarioService _inventario;

    public InicioViewModel(ISesionService sesion, IInventarioService inventario, INavegacionService navegacion)
        : base(navegacion)
    {
        _sesion = sesion;
        _inventario = inventario;

        Saludo = string.Empty;
        Rol = string.Empty;
    }

    //Encabezado

    [ObservableProperty]
    public partial string Saludo { get; set; }

    [ObservableProperty]
    public partial string Rol { get; set; }

    //Resumen general

    /// <summary>
    /// Las 6 ubicaciones. ObservableCollection avisa a la pantalla
    /// cuando cambia la lista.
    /// </summary>
    public ObservableCollection<ResumenUbicacionDto> Ubicaciones { get; } = new();

    [ObservableProperty]
    public partial decimal TotalKg { get; set; }

    [ObservableProperty]
    public partial int TotalLotes { get; set; }

    [ObservableProperty]
    public partial int TotalEnRiesgo { get; set; }

    [ObservableProperty]
    public partial int NotificacionesPendientes { get; set; }

    /// <summary>
    /// Solo Jefe y Secretaria ven las notificaciones (la API responde 403 a los empleados).
    /// </summary>
    [ObservableProperty]
    public partial bool MostrarNotificaciones { get; set; }

    /// <summary>
    /// Controla la animacin de "deslizar para actualizar"
    ///</summary>
    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    /// <summary>
    /// La tarjeta que toco el usuario. Al cambiar, se abre la lista de lotes de esa ubicacion.
    /// </summary>
    [ObservableProperty]
    public partial ResumenUbicacionDto? UbicacionElegida { get; set; }

    partial void OnUbicacionElegidaChanged(ResumenUbicacionDto? value)
    {
        if (value is not null)
            AbrirUbicacionCommand.Execute(value);
    }

    /// <summary>Abre la lista de lotes filtrada en la ubicación tocada.</summary>
    [RelayCommand]
    private async Task AbrirUbicacionAsync(ResumenUbicacionDto ubicacion)
    {
        await EjecutarAsync(() => Navegacion.IrAAsync("lotes", new Dictionary<string, object>
        {
            ["idUbicacion"] = ubicacion.IdUbicacion
        }));

        // Se quita la selección DESPUÉS de navegar, para poder tocar la misma tarjeta al volver.
        UbicacionElegida = null;
    }//Fin del metodo AbrirUbicacionAsync

    //Carga de datos

    [RelayCommand]
    public async Task CargarAsync()
    {
        var usuario = _sesion.Actual;
        Saludo = usuario is null ? "Bienvenido" : $"Bienvenido, {usuario.Nombre}";
        Rol = usuario is null ? string.Empty : $"Rol: {usuario.Rol}";
        MostrarNotificaciones = _sesion.TieneRol(Shared.Enums.Rol.Jefe) || _sesion.TieneRol(Shared.Enums.Rol.Secretaria);

        await EjecutarAsync(async () =>
        {
            var resumen = await _inventario.ObtenerResumenAsync();

            Ubicaciones.Clear();
            foreach (var ubicacion in resumen)
                Ubicaciones.Add(ubicacion);

            TotalKg = resumen.Sum(u => u.TotalKg);
            TotalLotes = resumen.Sum(u => u.CantidadLotes);
            TotalEnRiesgo = resumen.Sum(u => u.LotesProximosACaducar);

            if (MostrarNotificaciones)
                NotificacionesPendientes = await _inventario.ContarNotificacionesPendientesAsync();
        });

        EstaRefrescando = false;
    }//Fin del metodo CargarAsync
}//Fin de la clase InicioViewModel