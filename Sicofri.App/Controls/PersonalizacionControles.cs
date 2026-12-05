using Microsoft.Maui.Handlers;

namespace Sicofri.App.Controls;

/// <summary>
/// Quita la linea (Android) o el borde (Windows) que cada plataforma dibuja en los campos,
/// pero SOLO en nuestros controles "SinBorde". Los Entry, Picker y SearchBar normales no cambian.
/// El marco redondeado lo pone el Border que rodea a cada control.
/// Se llama una sola vez desde MauiProgram.
/// </summary>
public static class PersonalizacionControles
{
    public static void Aplicar()
    {
        EntryHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
            if (view is not EntradaSinBorde)
                return;
#if ANDROID
            QuitarLinea(handler.PlatformView);
#elif WINDOWS
            HacerTransparente(handler.PlatformView, "TextControl");
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

        PickerHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
            if (view is not SelectorSinBorde)
                return;
#if ANDROID
            QuitarLinea(handler.PlatformView);
#elif WINDOWS
            HacerTransparente(handler.PlatformView, "ComboBox");
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);

            // Texto blanco en la caja cerrada (la lista desplegable mantiene sus colores normales).
            var blanco = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White);
            foreach (var estado in new[] { "", "PointerOver", "Focused", "Pressed" })
                handler.PlatformView.Resources[$"ComboBoxForeground{estado}"] = blanco;

            // Windows dibuja su propia flecha; se oculta porque usamos la nuestra.
            var transparente = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            handler.PlatformView.Resources["ComboBoxDropDownGlyphForeground"] = transparente;
            handler.PlatformView.Resources["ComboBoxDropDownGlyphForegroundFocused"] = transparente;
#endif
        });

        SearchBarHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
            if (view is not BusquedaSinBorde)
                return;
#if ANDROID
            var buscador = handler.PlatformView;

            // La linea de abajo del SearchView es el fondo de una vista interna llamada "search_plate".
            BuscarVistaInterna(buscador, "search_plate")?
                .SetBackgroundColor(Android.Graphics.Color.Transparent);

            // La lupa nativa se esconde (sin imagen y sin tamaño): dibujamos la nuestra a la izquierda,
            // con el mismo margen que los iconos de los demas campos.
            if (BuscarVistaInterna(buscador, "search_mag_icon") is Android.Widget.ImageView lupa)
            {
                lupa.SetImageDrawable(null);
                lupa.LayoutParameters = new Android.Widget.LinearLayout.LayoutParams(0, 0);
            }

            // Sin margenes internos: el texto empieza junto a nuestra lupa y la X queda pegada al borde.
            if (BuscarVistaInterna(buscador, "search_edit_frame") is { } marco &&
                marco.LayoutParameters is Android.Views.ViewGroup.MarginLayoutParams margenes)
            {
                margenes.LeftMargin = 0;
                margenes.RightMargin = 0;
                margenes.MarginStart = 0;
                margenes.MarginEnd = 0;
                marco.LayoutParameters = margenes;
            }
            buscador.SetPadding(0, 0, 0, 0);
#elif WINDOWS
            HacerTransparente(handler.PlatformView, "TextControl");

            // Windows pone su propia lupa a la derecha; se quita porque usamos la nuestra a la izquierda.
            handler.PlatformView.QueryIcon = null;
#endif
        });

        DatePickerHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
            if (view is not FechaSinBorde)
                return;
#if ANDROID
            QuitarLinea(handler.PlatformView);
#elif WINDOWS
            HacerTransparente(handler.PlatformView, "CalendarDatePicker");
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);

            // Fecha en blanco; el icono de calendario de Windows se oculta porque usamos el nuestro.
            var blanco = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White);
            var transparente = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            handler.PlatformView.Resources["CalendarDatePickerTextForeground"] = blanco;
            handler.PlatformView.Resources["CalendarDatePickerTextForegroundSelected"] = blanco;
            handler.PlatformView.Resources["CalendarDatePickerCalendarGlyphForeground"] = transparente;
#endif
        });


        EditorHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
            if (view is not EditorSinBorde)
                return;
#if ANDROID
            QuitarLinea(handler.PlatformView);
#elif WINDOWS
            HacerTransparente(handler.PlatformView, "TextControl");
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

    }//Fin del metodo Aplicar

#if ANDROID
    /// <summary>La linea de un campo en Android es su fondo "teñido": se tiñe de transparente.</summary>
    private static void QuitarLinea(Android.Views.View vista)
    {
        vista.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
    }//Fin del metodo QuitarLinea

    /// <summary>
    /// Busca una vista interna por su nombre. Se prueba primero con el paquete de la app
    /// (SearchView de AndroidX) y despues con el de Android.
    /// </summary>
    private static Android.Views.View? BuscarVistaInterna(Android.Views.View contenedor, string nombre)
    {
        var recursos = contenedor.Context?.Resources;
        if (recursos is null)
            return null;

        int id = recursos.GetIdentifier(nombre, "id", contenedor.Context!.PackageName);
        if (id == 0)
            id = recursos.GetIdentifier(nombre, "id", "android");

        return id == 0 ? null : contenedor.FindViewById(id);
    }//Fin del metodo BuscarVistaInterna
#endif

#if WINDOWS
    /// <summary>
    /// Los controles de Windows cambian de fondo y de borde al pasar el mouse o al tener el foco.
    /// Se ponen todos esos colores en transparente.
    /// </summary>
    private static void HacerTransparente(Microsoft.UI.Xaml.FrameworkElement control, string prefijo)
    {
        var transparente = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);

        foreach (var estado in new[] { "", "PointerOver", "Focused", "Pressed", "Disabled" })
        {
            control.Resources[$"{prefijo}Background{estado}"] = transparente;
            control.Resources[$"{prefijo}BorderBrush{estado}"] = transparente;
        }
    }//Fin del metodo HacerTransparente
#endif
}//Fin de la clase PersonalizacionControles