using Sicofri.Shared.Enums;

namespace Sicofri.App.Helpers;

/// <summary>
/// Textos para mostrar los estados de un viaje.
/// </summary>
public static class TextosViaje
{
    public static string NombreEstado(EstadoViaje estado) => estado switch
    {
        EstadoViaje.Programado => "Programado",
        EstadoViaje.EnCurso => "En curso",
        EstadoViaje.Finalizado => "Finalizado",
        EstadoViaje.Cancelado => "Cancelado",
        _ => estado.ToString()
    };
}//Fin de la clase TextosViaje