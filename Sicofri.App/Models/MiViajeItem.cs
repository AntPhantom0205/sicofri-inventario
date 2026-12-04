using Sicofri.Shared.Dtos.Viajes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Un viaje en "Mis entregas", con todo preparado para la pantalla del empleado.
/// Quien mira siempre es encargado (la API solo le devuelve sus viajes).
/// </summary>
public record MiViajeItem(ViajeDto Viaje, int? IdUsuarioActual)
{
    /// <summary>
    /// Los pedidos, con el botón de entregar solo si el viaje esta en curso y el pedido en viaje.
    /// </summary>
    public List<PedidoEnViajeItem> Pedidos { get; } = Viaje.Pedidos
        .Select(p => new PedidoEnViajeItem(
            Viaje.IdViaje,
            p,
            Viaje.Estado == EstadoViaje.EnCurso && p.Estado == EstadoPedido.EnViaje))
        .ToList();

    /// <summary>
    /// "Con: Empleado Prueba" (los otros encargados) o "Va solo en este viaje".
    /// </summary>
    public string TextoCompaneros { get; } = Viaje.Encargados.Count(e => e.IdUsuario != IdUsuarioActual) == 0
        ? "Va solo en este viaje"
        : "Con: " + string.Join(", ", Viaje.Encargados.Where(e => e.IdUsuario != IdUsuarioActual).Select(e => e.Nombre));

    public string TextoAvance =>
        $"{Viaje.PedidosEntregados} de {Viaje.TotalPedidos} entregado(s) · {Viaje.TotalKg:N2} kg";

    public double Progreso => Viaje.TotalPedidos == 0 ? 0 : (double)Viaje.PedidosEntregados / Viaje.TotalPedidos;

    private bool EsProgramado => Viaje.Estado == EstadoViaje.Programado;

    /// <summary>
    /// La API no deja iniciar un viaje antes de su fecha.
    /// </summary>
    public bool PuedeIniciar => EsProgramado && Viaje.Fecha <= DateOnly.FromDateTime(DateTime.Today);

    public bool EsperaFecha => EsProgramado && !PuedeIniciar;

    public string TextoEspera => $"Se podrá iniciar el {Viaje.Fecha:dd/MM/yyyy}.";
}//Fin de la clase MiViajeItem