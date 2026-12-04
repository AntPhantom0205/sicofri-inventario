using System.Globalization;
using Sicofri.App.Helpers;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Converters;

/// <summary>
/// EnCurso → "En curso".
/// </summary>
public class EstadoViajeTextoConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is EstadoViaje estado ? TextosViaje.NombreEstado(estado) : string.Empty;
    }//Fin del metodo Convert

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }//Fin del metodo ConvertBack
}//Fin de la clase EstadoViajeTextoConverter