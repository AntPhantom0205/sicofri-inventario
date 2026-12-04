using Microsoft.Maui.Graphics;
using Sicofri.Shared.Enums;

namespace Sicofri.App.Helpers;

/// <summary>
/// Colores con los que se pinta una provincia: el relleno y el color del nombre encima.
/// </summary>
public record EstiloProvincia(Color Relleno, Color Texto);

/// <summary>
/// Dibuja el mapa de Costa Rica en un GraphicsView (mapa de coropletas: cada provincia
/// se pinta con un color segun su cantidad de entregas). Tambien sabe que provincia
/// hay debajo de un punto tocado.
///
/// Las formas vienen de MapaCostaRica en un lienzo de 648 x 613 unidades. Al dibujar se
/// calcula una escala para que el mapa quepa en el espacio disponible, centrado, y esa
/// misma escala se usa al reves para convertir el toque del dedo a coordenadas del mapa.
/// </summary>
public class MapaDrawable : IDrawable
{
    private static readonly EstiloProvincia EstiloPorDefecto =
        new(Color.FromArgb("#E3EAF0"), Color.FromArgb("#0B2A45"));

    private static readonly Color ColorBorde = Colors.White;
    private static readonly Color ColorBordeSeleccion = Color.FromArgb("#0B2A45");
    private static readonly Color ColorAgua = Color.FromArgb("#B3E5FC");

    // Transformacion usada en el ultimo dibujo (se reutiliza para detectar toques).
    private float _escala;
    private float _desplazamientoX;
    private float _desplazamientoY;

    /// <summary>
    /// Color de cada provincia. Si falta alguna, se usa el color "sin entregas".
    /// </summary>
    public IReadOnlyDictionary<Provincia, EstiloProvincia> Estilos { get; set; }
        = new Dictionary<Provincia, EstiloProvincia>();

    /// <summary>
    /// Provincia resaltada con borde oscuro, o null si no hay ninguna.
    /// </summary>
    public Provincia? Seleccionada { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        const float margen = 4f;

        _escala = Math.Min(
            (dirtyRect.Width - 2 * margen) / MapaCostaRica.Ancho,
            (dirtyRect.Height - 2 * margen) / MapaCostaRica.Alto);

        if (_escala <= 0)
            return;

        // Centra el mapa en el espacio disponible.
        _desplazamientoX = dirtyRect.X + (dirtyRect.Width - MapaCostaRica.Ancho * _escala) / 2;
        _desplazamientoY = dirtyRect.Y + (dirtyRect.Height - MapaCostaRica.Alto * _escala) / 2;

        // 1. Las 7 provincias, cada una con su color y un borde blanco entre ellas.
        canvas.StrokeColor = ColorBorde;
        canvas.StrokeSize = 1.2f;
        foreach (var provincia in MapaCostaRica.Provincias)
        {
            var ruta = CrearRuta(provincia.Anillos);
            canvas.FillColor = ObtenerEstilo(provincia.Provincia).Relleno;
            canvas.FillPath(ruta);
            canvas.DrawPath(ruta);
        }

        // 2. La Laguna de Arenal encima, como agua.
        var lago = CrearRuta(MapaCostaRica.LagunaArenal);
        canvas.FillColor = ColorAgua;
        canvas.FillPath(lago);
        canvas.DrawPath(lago);

        // 3. Borde grueso alrededor de la provincia seleccionada.
        var seleccionada = MapaCostaRica.Provincias.FirstOrDefault(p => p.Provincia == Seleccionada);
        if (seleccionada is not null)
        {
            canvas.StrokeColor = ColorBordeSeleccion;
            canvas.StrokeSize = 3f;
            canvas.DrawPath(CrearRuta(seleccionada.Anillos));
        }

        // 4. Los nombres, al final para que queden por encima de todo.
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.FontSize = 11f;
        foreach (var provincia in MapaCostaRica.Provincias)
        {
            var punto = APantalla(provincia.Etiqueta.X, provincia.Etiqueta.Y);
            canvas.FontColor = ObtenerEstilo(provincia.Provincia).Texto;
            canvas.DrawString(provincia.Nombre, punto.X - 50, punto.Y - 8, 100, 16,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }//Fin del metodo Draw

    /// <summary>
    /// Que provincia hay en un punto de la pantalla (relativo al GraphicsView).
    /// Devuelve null si el punto cae en el mar o fuera del mapa.
    /// </summary>
    public Provincia? ProvinciaEn(PointF punto)
    {
        if (_escala <= 0)
            return null;

        // De pantalla a coordenadas del mapa: lo inverso de APantalla.
        float x = (punto.X - _desplazamientoX) / _escala;
        float y = (punto.Y - _desplazamientoY) / _escala;

        foreach (var provincia in MapaCostaRica.Provincias)
        {
            foreach (var anillo in provincia.Anillos)
            {
                if (PuntoEnPoligono(anillo, x, y))
                    return provincia.Provincia;
            }
        }

        return null;
    }//Fin del metodo ProvinciaEn

    private EstiloProvincia ObtenerEstilo(Provincia provincia)
    {
        return Estilos.TryGetValue(provincia, out var estilo) ? estilo : EstiloPorDefecto;
    }//Fin del metodo ObtenerEstilo

    private PointF APantalla(float x, float y)
    {
        return new PointF(_desplazamientoX + x * _escala, _desplazamientoY + y * _escala);
    }//Fin del metodo APantalla

    /// <summary>
    /// Convierte los anillos (x0, y0, x1, y1, ...) en una figura de MAUI ya escalada.
    /// Cada anillo es un poligono cerrado (la tierra firme o una isla).
    /// </summary>
    private PathF CrearRuta(params float[][] anillos)
    {
        var ruta = new PathF();

        foreach (var anillo in anillos)
        {
            ruta.MoveTo(APantalla(anillo[0], anillo[1]));
            for (int i = 2; i < anillo.Length; i += 2)
                ruta.LineTo(APantalla(anillo[i], anillo[i + 1]));
            ruta.Close();
        }

        return ruta;
    }//Fin del metodo CrearRuta

    /// <summary>
    /// Algoritmo de punto en poligono (ray casting): se traza una linea horizontal
    /// imaginaria desde el punto hacia la derecha y se cuentan los bordes que cruza.
    /// Si los cruza un numero impar de veces, el punto esta adentro.
    /// </summary>
    private static bool PuntoEnPoligono(float[] anillo, float x, float y)
    {
        bool adentro = false;
        int cantidad = anillo.Length / 2;

        for (int i = 0, j = cantidad - 1; i < cantidad; j = i++)
        {
            float xi = anillo[2 * i], yi = anillo[2 * i + 1];
            float xj = anillo[2 * j], yj = anillo[2 * j + 1];

            bool cruza = (yi > y) != (yj > y)
                && x < (xj - xi) * (y - yi) / (yj - yi) + xi;

            if (cruza)
                adentro = !adentro;
        }

        return adentro;
    }//Fin del metodo PuntoEnPoligono
}//Fin de la clase MapaDrawable