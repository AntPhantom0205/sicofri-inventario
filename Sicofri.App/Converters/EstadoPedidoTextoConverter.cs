using System.Globalization;
using Sicofri.App.Helpers;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Converters;

/// <summary>
/// Muestra el estado de un pedido con su nombre correcto: EnViaje → "En viaje".
/// </summary>
public class EstadoPedidoTextoConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is EstadoPedido estado ? TextosPedido.NombreEstado(estado) : string.Empty;
    }//Fin del metodo Convert

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }//Fin del metodo ConvertBack
}//Fin de la clase EstadoPedidoTextoConverter