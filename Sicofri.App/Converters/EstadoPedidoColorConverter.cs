using System.Globalization;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Converters;

/// <summary>
/// Color de la etiqueta de estado: Armado azul, En viaje naranja, Entregado verde, Cancelado gris.
/// Toma los colores de Colors.xaml, para que la paleta este definida en un solo lugar.
/// </summary>
public class EstadoPedidoColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string? clave = value switch
        {
            EstadoPedido.Armado => "Primary",
            EstadoPedido.EnViaje => "Advertencia",
            EstadoPedido.Entregado => "Exito",
            _ => null // Cancelado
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
}//Fin de la clase EstadoPedidoColorConverter