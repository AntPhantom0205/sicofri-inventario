using Sicofri.Shared.Dtos.Clientes;

namespace Sicofri.App.Models;

/// <summary>
/// Un cliente en el selector del pedido: "Hotel Puntarenas Beach · Puntarenas".
/// </summary>
public record OpcionCliente(ClienteDto Cliente)
{
    public override string ToString() => $"{Cliente.Nombre} · {Cliente.NombreProvincia}";
}//Fin de la clase OpcionCliente