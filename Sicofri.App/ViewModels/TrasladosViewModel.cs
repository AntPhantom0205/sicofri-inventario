using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Bitacora de traslados. En la D1 solo tiene el boton "+ Nuevo";
/// la lista con búsqueda y desplazamiento infinito se agrega en la D2.
/// </summary>
public partial class TrasladosViewModel : ViewModelBase
{
    public TrasladosViewModel(INavegacionService navegacion)
        : base(navegacion)
    {
    }

    [RelayCommand]
    private Task NuevoAsync()
    {
        return Navegacion.IrAAsync("formulariotraslado");
    }//Fin del metodo NuevoAsync
}//Fin de la clase TrasladosViewModel