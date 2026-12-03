using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Una opcion del selector de rol. Solo Secretaria y Empleado: el Jefe es unico.
/// </summary>
public record OpcionRol(Rol Rol, string Nombre)
{
    public override string ToString() => Nombre;
}//Fin de la clase OpcionRol