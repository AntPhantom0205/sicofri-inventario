namespace Sicofri.App.Models;

/// <summary>
/// Una opcion del filtro de ubicacion. IdUbicacion es null en la opcion "Todas".
/// </summary>
public record OpcionUbicacion(int? IdUbicacion, string Nombre)
{
    /// <summary>
    /// El Picker muestra lo que devuelve ToString().
    /// </summary>
    public override string ToString() => Nombre;
}//Fin de la clase OpcionUbicacion