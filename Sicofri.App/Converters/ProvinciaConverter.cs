using System.Globalization;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Converters;

/// <summary>
/// Muestra una provincia con su nombre correcto: Provincia.SanJose → "San José".
/// Usa ProvinciaExtensiones de Sicofri.Shared, el mismo que usa la API.
/// </summary>
public class ProvinciaConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is Provincia provincia ? provincia.NombreParaMostrar() : string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Solo se usa para mostrar; no hace falta convertir de vuelta.
        throw new NotSupportedException();
    }
}//Fin de la clase ProvinciaConverter