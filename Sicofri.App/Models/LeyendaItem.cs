using Microsoft.Maui.Graphics;

namespace Sicofri.App.Models;

/// <summary>
/// Un cuadrito de la leyenda del mapa: su color y el rango de entregas que representa.
/// </summary>
public record LeyendaItem(Color Color, string Texto);