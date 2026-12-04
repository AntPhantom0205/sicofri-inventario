using Sicofri.App.Helpers;
using Sicofri.Shared.Dtos.Notificaciones;

namespace Sicofri.App.Models;

/// <summary>
/// Una notificacion en la lista, con sus textos ya armados.
/// </summary>
public record NotificacionTarjeta(NotificacionDto Notificacion)
{
    public string TextoTipo => TextosLote.NombreTipo(Notificacion.TipoLote);

    public string TextoUbicacion => $"{Notificacion.Ubicacion} · {Notificacion.Cantidad:N2} kg";

    public string TextoCaducidad =>
        $"{TextosLote.TextoCaducidad(Notificacion.DiasParaCaducar)} ({Notificacion.FechaCaducidad:dd/MM/yyyy})";

    public bool Vencido => Notificacion.DiasParaCaducar < 0;

    public string TextoGenerada => $"Generada el {Notificacion.FechaGenerada:dd/MM/yyyy}";

    /// <summary>
    /// Solo las pendientes tienen el boton de atender.
    /// </summary>
    public bool PuedeAtender => !Notificacion.Atendida;

    /// <summary>
    /// "Atendida por Jefe Calimar el 03/12/2026 21:10" o "Atendida por
    /// Sistema (lote agotado) el...".
    /// </summary>
    public string TextoAtendida => Notificacion.Atendida
        ? $"Atendida por {Notificacion.AtendidaPor} el {Notificacion.FechaHoraAtendida:dd/MM/yyyy HH:mm}"
        : string.Empty;
}//Fin de la clase NotificacionTarjeta