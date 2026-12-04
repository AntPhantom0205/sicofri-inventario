namespace Sicofri.App.Models;

/// <summary>
/// OpciOn del filtro de empleado. IdUsuario es null en "Todos".
/// </summary>
public record OpcionEmpleado(int? IdUsuario, string Nombre)
{
    public override string ToString() => Nombre;
}//Fin de la clase OpcionEmpleado