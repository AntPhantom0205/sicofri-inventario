using CommunityToolkit.Mvvm.ComponentModel;
using Sicofri.App.Services;

namespace Sicofri.App.ViewModels;

public partial class InicioViewModel : ViewModelBase
{
    private readonly ISesionService _sesion;

    public InicioViewModel(ISesionService sesion, INavegacionService navegacion) : base(navegacion)
    {
        _sesion = sesion;
        Saludo = string.Empty;
        Rol = string.Empty;
    }

    [ObservableProperty]
    public partial string Saludo { get; set; }

    [ObservableProperty]
    public partial string Rol { get; set; }

    /// <summary>Se llama cada vez que la pantalla aparece.</summary>
    public void Cargar()
    {
        var usuario = _sesion.Actual;
        Saludo = usuario is null ? "Bienvenido" : $"Bienvenido, {usuario.Nombre}";
        Rol = usuario is null ? string.Empty : $"Rol: {usuario.Rol}";
    }//Fin del metodo Cargar
}//Fin de la clase InicioViewModel