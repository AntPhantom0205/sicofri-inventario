using Sicofri.Shared.Dtos.Viajes;

namespace Sicofri.App.Models;

/// <summary>
/// Un viaje en la lista. Envuelve al DTO para unir los encargados en un solo texto,
/// porque el XAML no puede hacer un string.Join.
/// </summary>
public record ViajeTarjeta(ViajeResumenDto Viaje)
{
    public string TextoEncargados => string.Join(", ", Viaje.Encargados);

    public string TextoAvance =>
        $"{Viaje.PedidosEntregados} de {Viaje.TotalPedidos} entregado(s) · {Viaje.TotalKg:N2} kg";
}//Fin de la clase ViajeTarjeta