using System.Globalization;

namespace Sicofri.App.Helpers;

/// <summary>
/// Conversion de cantidades en kilogramos entre texto y numero.
/// Acepta coma o punto como separador decimal, porque en Costa Rica se usan los dos.
/// </summary>
public static class Kilos
{
    /// <summary>
    /// Intenta leer "12,5" o "12.5". Devuelve false si el texto no es un numero.
    /// </summary>
    public static bool IntentarLeer(string? texto, out decimal kilos)
    {
        string limpio = (texto ?? string.Empty).Trim().Replace(',', '.');
        return decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out kilos);
    }//Fin del metodo IntentarLeer

    /// <summary>
    /// Numero a texto para un campo editable: 12.50 → "12.5", 25.00 → "25".
    /// </summary>
    public static string ATexto(decimal kilos)
    {
        return kilos.ToString("0.##", CultureInfo.InvariantCulture);
    }//Fin del metodo ATexto
}//Fin de la clase Kilos