using Sicofri.Shared.Dtos.Productos;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Models;

/// <summary>
/// Un lote completo tal como lo piensa la gente de Calimar: por ejemplo, 
/// "Corvina L-2026-1002, 10 kg".
/// En la base, cada parte del lote es una fila distinta (una por ubicacion).
/// Esta clase las junta:
/// comparten nombre, proveedor, tipo, codigo y fechas, y solo cambian la ubicacioon
/// y los kilos.
/// </summary>
public class GrupoLote
{
    public GrupoLote(List<ProductoDto> partes)
    {
        Partes = partes;

        // Todas las partes tienen los mismos datos del lote, asi que se toman de la primera.
        var primera = partes[0];
        Nombre = primera.Nombre;
        NombreProveedor = primera.NombreProveedor;
        TipoLote = primera.TipoLote;
        CodigoLote = primera.CodigoLote;
        FechaCaducidad = primera.FechaCaducidad;
        DiasParaCaducar = primera.DiasParaCaducar;
        ProximoACaducar = primera.ProximoACaducar;

        TotalKg = partes.Sum(p => p.Cantidad);
    }

    /// <summary>
    /// Las filas del lote, una por ubicacion.
    /// </summary>
    public List<ProductoDto> Partes { get; }

    public string Nombre { get; }
    public string NombreProveedor { get; }
    public TipoLote TipoLote { get; }
    public string? CodigoLote { get; }
    public DateOnly FechaCaducidad { get; }
    public int DiasParaCaducar { get; }
    public bool ProximoACaducar { get; }
    public decimal TotalKg { get; }

    //Propiedades calculadas para la pantalla

    public bool Vencido => DiasParaCaducar < 0;

    public bool TieneCodigo => !string.IsNullOrEmpty(CodigoLote);

    public string TextoTipo => TipoLote switch
    {
        TipoLote.Empacado => "Empacado",
        TipoLote.Fresco => "Fresco",
        TipoLote.CongeladoPropio => "Congelado propio",
        _ => TipoLote.ToString()
    };

    public string TextoCaducidad => DiasParaCaducar switch
    {
        < 0 => $"Venció hace {-DiasParaCaducar} día(s)",
        0 => "Vence hoy",
        1 => "Vence mañana",
        _ => $"Vence en {DiasParaCaducar} día(s)"
    };

    /// <summary>
    /// Junta las filas que son partes del mismo lote (mismos datos, distinta ubicacion).
    /// Es la misma regla que usa la API en BuscarLoteGemeloAsync.
    /// La usan la lista de productos y el dashboard, para que cuenten igual.
    /// </summary>
    public static List<GrupoLote> Agrupar(IEnumerable<ProductoDto> lotes)
    {
        return lotes
            .GroupBy(p => new
            {
                p.Nombre,
                p.NombreProveedor,
                p.TipoLote,
                p.CodigoLote,
                p.FechaIngreso,
                p.FechaProduccion,
                p.FechaCaducidad
            })
            .Select(g => new GrupoLote(g.OrderBy(p => p.IdUbicacion).ToList()))
            .OrderBy(g => g.FechaCaducidad)
            .ThenBy(g => g.Nombre)
            .ToList();
    }//Fin del metodo Agrupar

}//Fin de la clase GrupoLote