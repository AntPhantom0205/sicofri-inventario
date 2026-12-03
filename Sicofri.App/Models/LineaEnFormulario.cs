namespace Sicofri.App.Models;

/// <summary>
/// Una linea del pedido mientras se arma: de que lote y cuantos kilos,
/// con los datos necesarios para mostrarla sin volver a consultar la API.
/// </summary>
public class LineaEnFormulario
{
    public int IdProducto { get; init; }
    public string Producto { get; init; } = string.Empty;
    public string? CodigoLote { get; init; }
    public string Ubicacion { get; init; } = string.Empty;
    public DateOnly FechaCaducidad { get; init; }
    public decimal Cantidad { get; init; }

    /// <summary>
    /// "Filete de tilapia · L-2026-1001" o solo el nombre si no tiene codigo.
    /// </summary>
    public string Descripcion => CodigoLote is null ? Producto : $"{Producto} · {CodigoLote}";

    /// <summary>
    /// "Congelador 1 · vence 25/02/2027".
    /// </summary>
    public string Detalle => $"{Ubicacion} · vence {FechaCaducidad:dd/MM/yyyy}";
}//Fin de la clase LineaEnFormulario