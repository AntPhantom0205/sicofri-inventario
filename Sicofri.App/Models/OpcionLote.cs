using Sicofri.Shared.Dtos.Productos;

namespace Sicofri.App.Models;

/// <summary>
/// Un lote dentro del selector de origen del traslado.
/// Envuelve al ProductoDto para poder definir cómo se muestra en el Picker.
/// </summary>
public record OpcionLote(ProductoDto Lote)
{
    /// <summary>
    /// Ejemplos: "Filete de tilapia · L-2026-1001 · 25.00 kg"
    ///           "Pargo entero · vence 02/03/2027 · 8.50 kg" (sin codigo: se distingue por la fecha)
    /// </summary>
    public override string ToString()
    {
        string identificador = Lote.CodigoLote ?? $"vence {Lote.FechaCaducidad:dd/MM/yyyy}";
        return $"{Lote.Nombre} · {identificador} · {Lote.Cantidad:N2} kg";
    }//Fin del metodo ToString
}//Fin de la clase OpcionLote