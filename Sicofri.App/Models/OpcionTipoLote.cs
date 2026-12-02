using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Una opcion del selector de tipo de lote, con su nombre para mostrar.
/// </summary>
public record OpcionTipoLote(TipoLote Tipo, string Nombre)
{
    public override string ToString() => Nombre;
}//Fin de la clase OpcionTipoLote