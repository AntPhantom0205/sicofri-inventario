using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Una opcion de provincia para los selectores. Provincia es null en la opcion "Todas" del filtro.
/// </summary>
public record OpcionProvincia(Provincia? Provincia, string Nombre)
{
    public override string ToString() => Nombre;

    /// <summary>
    /// Las 7 provincias con su nombre correcto ("San Jose", "Limon"...).
    /// </summary>
    public static List<OpcionProvincia> Todas()
    {
        return Enum.GetValues<Provincia>()
            .Select(p => new OpcionProvincia(p, p.NombreParaMostrar()))
            .ToList();
    }
}//Fin de la clase OpcionProvincia