using Sicofri.App.Helpers;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Opcion del filtro de estado. Estado es null en "Todos".
/// </summary>
public record OpcionEstadoPedido(EstadoPedido? Estado, string Nombre)
{
    public override string ToString() => Nombre;

    public static List<OpcionEstadoPedido> ConTodos()
    {
        var opciones = new List<OpcionEstadoPedido> { new(null, "Todos") };
        opciones.AddRange(Enum.GetValues<EstadoPedido>()
            .Select(e => new OpcionEstadoPedido(e, TextosPedido.NombreEstado(e))));
        return opciones;
    }//Fin del metodo ConTodos
}//FIn de la clase OpcionEstadoPedido