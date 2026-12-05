using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;
using Sicofri.App.Helpers;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Clientes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Mapa de clientes: las 7 provincias pintadas segun sus entregas.
/// Al tocar una provincia (en el mapa o en los botones) se listan sus clientes.
/// Lo ven todos los roles.
/// </summary>
public partial class MapaClientesViewModel : ViewModelBase
{
    // Escala de colores para fondo oscuro: sin entregas = apagado; mas entregas = mas claro.
    private static readonly Color ColorSinEntregas = Color.FromArgb("#24425E");
    private static readonly Color[] ColoresNivel =
    {
        Color.FromArgb("#2F6E9E"),
        Color.FromArgb("#3E9AD6"),
        Color.FromArgb("#81D4FA")
    };
    private static readonly Color TextoOscuro = Color.FromArgb("#0B2A45");
    private static readonly Color TextoClaro = Colors.White;
    private static readonly Color TextoApagado = Color.FromArgb("#CFE3F0");

    private readonly IClienteService _clientes;
    private Provincia? _seleccionada;

    public MapaClientesViewModel(IClienteService clientes, INavegacionService navegacion)
        : base(navegacion)
    {
        _clientes = clientes;

        Resumen = string.Empty;
        TituloSeleccion = "Toque una provincia para ver sus clientes.";
        MensajeVacio = string.Empty;
    }

    /// <summary>El dibujo del mapa (lo usa el GraphicsView de la pantalla).</summary>
    public MapaDrawable Mapa { get; } = new();

    public ObservableCollection<ProvinciaMapaItem> Provincias { get; } = new();

    public ObservableCollection<LeyendaItem> Leyenda { get; } = new();

    public ObservableCollection<ClienteDto> Clientes { get; } = new();

    /// <summary>
    /// Avisa a la pantalla que tiene que volver a dibujar el mapa. El ViewModel no
    /// conoce el GraphicsView, asi que la pantalla se suscribe y llama a Invalidate().
    /// </summary>
    public event EventHandler? MapaCambio;

    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial string TituloSeleccion { get; set; }

    [ObservableProperty]
    public partial string MensajeVacio { get; set; }

    [ObservableProperty]
    public partial ClienteDto? ClienteElegido { get; set; }

    //Carga

    public Task AlAparecerAsync()
    {
        // Se recarga cada vez: puede haber entregas nuevas desde la ultima visita.
        return CargarAsync();
    }

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var datos = await _clientes.ObtenerPorProvinciaAsync();

            int maximo = datos.Count == 0 ? 0 : datos.Max(d => d.TotalEntregas);

            // Color de cada provincia segun su nivel de entregas.
            Mapa.Estilos = datos.ToDictionary(
                d => d.Provincia,
                d => CrearEstilo(Nivel(d.TotalEntregas, maximo)));

            Provincias.Clear();
            foreach (var provincia in datos)
                Provincias.Add(new ProvinciaMapaItem(provincia));

            ArmarLeyenda(maximo);

            int totalClientes = datos.Sum(d => d.CantidadClientes);
            int totalEntregas = datos.Sum(d => d.TotalEntregas);
            Resumen = $"{totalClientes} cliente(s) · {totalEntregas} entrega(s) en total";

            // Si ya habia una provincia elegida, se mantiene con los datos nuevos.
            Seleccionar(_seleccionada);
        });
    }//Fin del metodo CargarAsync

    //Seleccion

    /// <summary>La pantalla lo llama cuando el usuario toca el mapa.</summary>
    public void TocarMapa(PointF punto)
    {
        var provincia = Mapa.ProvinciaEn(punto);
        if (provincia is not null)
            Seleccionar(provincia);
    }//Fin del metodo TocarMapa

    [RelayCommand]
    private void SeleccionarProvincia(ProvinciaMapaItem item)
    {
        Seleccionar(item.Datos.Provincia);
    }//Fin del metodo SeleccionarProvincia

    private void Seleccionar(Provincia? provincia)
    {
        _seleccionada = provincia;
        Mapa.Seleccionada = provincia;

        foreach (var item in Provincias)
            item.Seleccionado = item.Datos.Provincia == provincia;

        var elegida = Provincias.FirstOrDefault(p => p.Seleccionado)?.Datos;

        Clientes.Clear();
        if (elegida is null)
        {
            TituloSeleccion = "Toque una provincia para ver sus clientes.";
            MensajeVacio = string.Empty;
        }
        else
        {
            foreach (var cliente in elegida.Clientes
                         .OrderByDescending(c => c.EntregasRecibidas)
                         .ThenBy(c => c.Nombre))
            {
                Clientes.Add(cliente);
            }

            TituloSeleccion = $"{elegida.NombreProvincia} · {elegida.CantidadClientes} cliente(s) · " +
                              $"{elegida.TotalEntregas} entrega(s)";
            MensajeVacio = "Esta provincia todavía no tiene clientes.";
        }

        MapaCambio?.Invoke(this, EventArgs.Empty);
    }//Fin del metodo Seleccionar

    //Colores y leyenda

    /// <summary>
    /// Nivel de 0 a 3: 0 = sin entregas; 1, 2 y 3 = tercios del maximo
    /// (con pocas entregas en total, los niveles altos pueden quedar sin usar).
    /// </summary>
    private static int Nivel(int entregas, int maximo)
    {
        if (entregas <= 0 || maximo <= 0)
            return 0;

        var (limite1, limite2) = Limites(maximo);
        if (entregas <= limite1)
            return 1;
        if (entregas <= limite2)
            return 2;
        return 3;
    }//Fin del metodo Nivel

    private static (int Limite1, int Limite2) Limites(int maximo)
    {
        int limite1 = (int)Math.Ceiling(maximo / 3.0);
        int limite2 = (int)Math.Ceiling(maximo * 2 / 3.0);
        return (limite1, limite2);
    }//Fin del metodo Limites

    private static EstiloProvincia CrearEstilo(int nivel)
    {
        if (nivel == 0)
            return new EstiloProvincia(ColorSinEntregas, TextoApagado);

        // Sobre el celeste mas claro (nivel 3) el nombre va oscuro; en los demas, blanco.
        var texto = nivel == 3 ? TextoOscuro : TextoClaro;
        return new EstiloProvincia(ColoresNivel[nivel - 1], texto);
    }//Fin del metodo CrearEstilo

    /// <summary>
    /// Arma la leyenda con los rangos reales. Ejemplo con maximo 9: 0 | 1–3 | 4–6 | 7–9.
    /// Si el maximo es chico algunos rangos quedan vacios y no se muestran.
    /// </summary>
    private void ArmarLeyenda(int maximo)
    {
        Leyenda.Clear();
        Leyenda.Add(new LeyendaItem(ColorSinEntregas, "0"));

        if (maximo <= 0)
            return;

        var (limite1, limite2) = Limites(maximo);
        AgregarRango(ColoresNivel[0], 1, limite1);
        AgregarRango(ColoresNivel[1], limite1 + 1, limite2);
        AgregarRango(ColoresNivel[2], limite2 + 1, maximo);
    }//Fin del metodo ArmarLeyenda

    private void AgregarRango(Color color, int desde, int hasta)
    {
        if (desde > hasta)
            return;

        string texto = desde == hasta ? $"{desde}" : $"{desde}–{hasta}";
        Leyenda.Add(new LeyendaItem(color, texto));
    }//Fin del metodo AgregarRango

    //Navegacion

    partial void OnClienteElegidoChanged(ClienteDto? value)
    {
        if (value is not null)
            AbrirClienteCommand.Execute(value);
    }//Fin del metodo OnClienteElegidoChanged

    [RelayCommand]
    private async Task AbrirClienteAsync(ClienteDto cliente)
    {
        await EjecutarAsync(() => Navegacion.IrAAsync("formulariocliente", new Dictionary<string, object>
        {
            ["idCliente"] = cliente.IdCliente
        }));

        ClienteElegido = null;
    }//Fin del metodo AbrirClienteAsync
}//Fin de la clase MapaClientesViewModel