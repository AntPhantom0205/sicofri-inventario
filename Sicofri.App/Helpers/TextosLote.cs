using Sicofri.Shared.Enums;

namespace Sicofri.App.Helpers;

/// <summary>Textos para mostrar datos de los lotes.</summary>
public static class TextosLote
{
    /// <summary>CongeladoPropio → "Congelado propio".</summary>
    public static string NombreTipo(TipoLote tipo) => tipo switch
    {
        TipoLote.Empacado => "Empacado",
        TipoLote.Fresco => "Fresco",
        TipoLote.CongeladoPropio => "Congelado propio",
        _ => tipo.ToString()
    };

    /// <summary>
    /// -2 → "Venció hace 2 dia(s)"; 0 → "Vence hoy"; 5 → "Vence en 5 dia(s)".
    /// </summary>
    public static string TextoCaducidad(int diasParaCaducar) => diasParaCaducar switch
    {
        < 0 => $"Venció hace {-diasParaCaducar} día(s)",
        0 => "Vence hoy",
        1 => "Vence mañana",
        _ => $"Vence en {diasParaCaducar} día(s)"
    };
}//Fin de la clase TextosLote