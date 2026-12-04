using CommunityToolkit.Mvvm.ComponentModel;

namespace Sicofri.App.Models;

/// <summary>
/// Un empleado con su casilla, en el formulario del viaje.
/// </summary>
public partial class EmpleadoSeleccionable : ObservableObject
{
    public EmpleadoSeleccionable(int idUsuario, string nombre)
    {
        IdUsuario = idUsuario;
        Nombre = nombre;
    }

    public int IdUsuario { get; }
    public string Nombre { get; }

    [ObservableProperty]
    public partial bool Seleccionado { get; set; }
}///Fin de la clase EmpleadoSeleccionable