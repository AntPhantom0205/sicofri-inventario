using Sicofri.App.Helpers;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Opcion del filtro de estado de viajes. Estado es null en "Todos".
/// </summary>
public record OpcionEstadoViaje(EstadoViaje? Estado, string Nombre)
{
    public override string ToString() => Nombre;

    /// <summary>
    /// Sin "Cancelado": la API elimina los viajes en lugar de cancelarlos,
    /// asi que ese filtro siempre saldría vacio.
    /// </summary>
    public static List<OpcionEstadoViaje> ConTodos()
    {
        return new List<OpcionEstadoViaje>
        {
            new(null, "Todos"),
            new(EstadoViaje.Programado, TextosViaje.NombreEstado(EstadoViaje.Programado)),
            new(EstadoViaje.EnCurso, TextosViaje.NombreEstado(EstadoViaje.EnCurso)),
            new(EstadoViaje.Finalizado, TextosViaje.NombreEstado(EstadoViaje.Finalizado))
        };
    }//Fin del metodo ConTodos()
}//Fin de la clase OpcionEstadoViaje