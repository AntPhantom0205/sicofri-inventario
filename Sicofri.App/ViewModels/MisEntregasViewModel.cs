using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// "Mis entregas": los viajes pendientes del empleado, con todo lo que necesita en la ruta.
/// Desde aqui inicia sus viajes, llama a los clientes y marca las entregas.
/// </summary>
public partial class MisEntregasViewModel : ViewModelBase
{
    private readonly IViajeService _viajes;
    private readonly int? _idUsuarioActual;

    public MisEntregasViewModel(IViajeService viajes, ISesionService sesion, INavegacionService navegacion)
        : base(navegacion)
    {
        _viajes = viajes;
        _idUsuarioActual = sesion.Actual?.IdUsuario;
        Resumen = string.Empty;
    }

    public ObservableCollection<MiViajeItem> Viajes { get; } = new();

    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    //Carga

    public Task AlAparecerAsync() => CargarAsync();

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(RecargarListaAsync);
        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    /// <summary>
    /// Trae los viajes otra vez. Se usa también despues de iniciar o entregar,
    /// porque un viaje finalizado debe salir de la lista.
    /// </summary>
    private async Task RecargarListaAsync()
    {
        var viajes = await _viajes.ObtenerMisEntregasAsync();

        Viajes.Clear();
        foreach (var viaje in viajes)
            Viajes.Add(new MiViajeItem(viaje, _idUsuarioActual));

        Resumen = Viajes.Count == 0 ? string.Empty : $"{Viajes.Count} viaje(s) pendiente(s)";
    }//Fin del metodo RecargarListaAsync

    //Acciones

    [RelayCommand]
    private async Task IniciarAsync(MiViajeItem item)
    {
        bool confirmado = await Navegacion.ConfirmarAsync("Iniciar viaje",
            $"¿Iniciar el viaje {item.Viaje.Numero}? Sus {item.Viaje.TotalPedidos} pedido(s) pasarán a «En viaje».");
        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            await _viajes.IniciarAsync(item.Viaje.IdViaje);
            await RecargarListaAsync();
        });
    }//Fin del metodo IniciarAsync

    [RelayCommand]
    private async Task EntregarAsync(PedidoEnViajeItem item)
    {
        bool confirmado = await Navegacion.ConfirmarAsync("Confirmar entrega",
            $"¿Marcar {item.Pedido.Numero} de {item.Pedido.Cliente} como entregado? Esta acción no se puede deshacer.");
        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            var viaje = await _viajes.EntregarPedidoAsync(item.IdViaje, item.Pedido.IdPedido);

            if (viaje.Estado == EstadoViaje.Finalizado)
            {
                await Navegacion.MostrarMensajeAsync("Viaje finalizado",
                    $"Entregó el último pedido. El viaje {viaje.Numero} quedó finalizado.");
            }

            await RecargarListaAsync();
        });
    }//Fin del metodo EntregarAsync

    /// <summary>
    /// En Android abre el marcador con el numero del cliente ya escrito.
    /// En Windows (o si el marcador falla) muestra el número para llamarlo desde otro teléfono.
    /// </summary>
    [RelayCommand]
    private async Task LlamarAsync(PedidoEnViajeItem item)
    {
        string numero = item.Pedido.Telefono ?? string.Empty;

        // El marcador solo entiende digitos y "+": se quitan guiones, espacios y parentesis.
        string soloDigitos = new string(numero.Where(c => char.IsDigit(c) || c == '+').ToArray());

        if (soloDigitos.Length == 0)
            return;

        // En Windows, PhoneDialer dice que esta disponible pero no abre nada: solo se usa en Android.
        bool puedeMarcar = DeviceInfo.Platform == DevicePlatform.Android && PhoneDialer.Default.IsSupported;

        if (puedeMarcar)
        {
            try
            {
                PhoneDialer.Default.Open(soloDigitos);
                return;
            }
            catch (Exception)
            {
                // Si el telefono no tiene marcador (por ejemplo, una tablet), se muestra el numero.
            }
        }

        await Navegacion.MostrarMensajeAsync("Llamar al cliente",
     $"{item.Pedido.Cliente}\nTeléfono: {numero}\n\nMarque este número desde su teléfono.",
     TipoDialogo.Informacion);
    }//Fin del metodo LlamarAsync
}//Fin de la clase MisEntregasViewModel