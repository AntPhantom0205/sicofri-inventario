using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Un viaje en la bitácora, con los textos de horario y duracion ya armados.
/// </summary>
public record BitacoraTarjeta(BitacoraViajeDto Viaje)
{
    public string TextoEncargados => string.Join(", ", Viaje.Encargados);

    public string TextoAvance =>
        $"{Viaje.PedidosEntregados} de {Viaje.TotalPedidos} entregado(s) · {Viaje.TotalKg:N2} kg";

    /// <summary>
    /// Cuando salio y cuando termino, segun el estado del viaje.
    /// </summary>
    public string TextoHorario => Viaje.Estado switch
    {
        EstadoViaje.Programado => "Todavía no ha salido",
        EstadoViaje.EnCurso when Viaje.FechaHoraInicio is DateTimeOffset inicio
            => $"En ruta desde las {inicio:HH:mm}",
        _ when Viaje.FechaHoraInicio is DateTimeOffset inicio && Viaje.FechaHoraFin is DateTimeOffset fin
            => $"Salió {inicio:HH:mm} · Terminó {fin:HH:mm} · {TextoDuracion}",
        _ => string.Empty
    };

    /// <summary>45 → "45 min"; 85 → "1 h 25 min".</summary>
    private string TextoDuracion => Viaje.DuracionMinutos switch
    {
        null => string.Empty,
        < 60 => $"{Viaje.DuracionMinutos} min",
        int minutos => $"{minutos / 60} h {minutos % 60} min"
    };
}//Fin de la clase BitacoraTarjeta