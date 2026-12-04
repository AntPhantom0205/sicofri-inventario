using CommunityToolkit.Mvvm.ComponentModel;
using Sicofri.Shared.Dtos.Clientes;

namespace Sicofri.App.Models;

/// <summary>
/// Un boton de provincia debajo del mapa. Seleccionado cambia su color.
/// </summary>
public partial class ProvinciaMapaItem : ObservableObject
{
    public ProvinciaMapaItem(ProvinciaClientesDto datos)
    {
        Datos = datos;
    }

    public ProvinciaClientesDto Datos { get; }

    public string Nombre => Datos.NombreProvincia;

    [ObservableProperty]
    public partial bool Seleccionado { get; set; }
}//Fin de la clase ProvinciaMapaItem