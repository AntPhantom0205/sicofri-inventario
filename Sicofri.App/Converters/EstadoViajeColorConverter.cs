using System.Globalization;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Converters;

/// <summary>
/// Programado azul, En curso naranja, Finalizado verde, Cancelado gris (igual que los pedidos).
/// </summary>
public class EstadoViajeColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string? clave = value switch
        {
            EstadoViaje.Programado => "Primary",
            EstadoViaje.EnCurso => "Advertencia",
            EstadoViaje.Finalizado => "Exito",
            _ => null
        };

        if (clave is not null
            && Application.Current?.Resources.TryGetValue(clave, out var color) == true)
        {
            return color;
        }

        return Colors.Gray;
    }//Fin del metodo Convert

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }//Fin del metodo ConvertBack
}//Fin de la clase EstadoViajeColorConverter