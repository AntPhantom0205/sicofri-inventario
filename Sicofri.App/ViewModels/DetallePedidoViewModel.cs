using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Pedidos;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Detalle de un pedido: encabezado, lineas e historial.
/// Jefe y Secretaria pueden cancelarlo si está Armado (en la F3, tambien modificarlo).
/// </summary>
public partial class DetallePedidoViewModel : ViewModelBase, IQueryAttributable
{
    private readonly IPedidoService _pedidos;
    private readonly bool _esAdministrativo;
    private int? _idPedido;

    public DetallePedidoViewModel(IPedidoService pedidos, ISesionService sesion,
        INavegacionService navegacion)
        : base(navegacion)
    {
        _pedidos = pedidos;
        _esAdministrativo = sesion.TieneRol(Rol.Jefe) || sesion.TieneRol(Rol.Secretaria);

        Titulo = "Pedido";
        TextoCreado = string.Empty;
        TextoEntregado = string.Empty;
        TextoCancelado = string.Empty;
        TextoViaje = string.Empty;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeCancelar))]
    public partial PedidoDto? Pedido { get; set; }

    [ObservableProperty]
    public partial string Titulo { get; set; }

    //Historial

    [ObservableProperty]
    public partial string TextoCreado { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneEntrega))]
    public partial string TextoEntregado { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneCancelacion))]
    public partial string TextoCancelado { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneViaje))]
    public partial string TextoViaje { get; set; }

    public bool TieneEntrega => !string.IsNullOrEmpty(TextoEntregado);
    public bool TieneCancelacion => !string.IsNullOrEmpty(TextoCancelado);
    public bool TieneViaje => !string.IsNullOrEmpty(TextoViaje);

    /// <summary>
    /// Misma regla que la API: Jefe o Secretaria, y solo en estado Armado.
    /// </summary>
    public bool PuedeCancelar => _esAdministrativo && Pedido?.Estado == EstadoPedido.Armado;

    //Carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idPedido", out var valor) && valor is int idPedido)
            _idPedido = idPedido;
    }//Fin del metodo ApplyQueryAttributes

    /// <summary>
    /// Se recarga cada vez que aparece (por ejemplo, al volver de modificarlo en la F3).
    /// </summary>
    public async Task AlAparecerAsync()
    {
        if (_idPedido is not int id)
            return;

        await EjecutarAsync(async () =>
        {
            MostrarPedido(await _pedidos.ObtenerAsync(id));
        });
    }//Fin del metodo AlAparecerAsync

    private void MostrarPedido(PedidoDto pedido)
    {
        Pedido = pedido;
        Titulo = pedido.Numero;

        TextoCreado = $"Armado por {pedido.CreadoPor} el {pedido.FechaHoraCreacion:dd/MM/yyyy HH:mm}";

        TextoEntregado = pedido.FechaHoraEntregado is DateTimeOffset entregado
            ? $"Entregado por {pedido.EntregadoPor} el {entregado:dd/MM/yyyy HH:mm}"
            : string.Empty;

        TextoCancelado = pedido.FechaHoraCancelado is DateTimeOffset cancelado
            ? $"Cancelado por {pedido.CanceladoPor} el {cancelado:dd/MM/yyyy HH:mm}"
            : string.Empty;

        TextoViaje = pedido.IdViaje is int idViaje
            ? $"Asignado al viaje #{idViaje}"
            : string.Empty;
    }//Fin del metodo MostrarPedido

    //Cancelar

    [RelayCommand]
    private async Task CancelarPedidoAsync()
    {
        if (Pedido is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync(
           "Cancelar pedido",
           $"¿Cancelar el pedido {Pedido.Numero} de {Pedido.Cliente}? " +
           $"Los {Pedido.TotalKg:N2} kg vuelven a sus lotes. Esta acción no se puede deshacer.",
           esPeligroso: true);

        if (!confirmado)
            return;

        await EjecutarAsync(async () =>
        {
            // La API devuelve el pedido ya cancelado: se muestra sin volver a consultar.
            MostrarPedido(await _pedidos.CancelarAsync(Pedido.IdPedido));
            await Navegacion.MostrarMensajeAsync("Pedido cancelado",
                "Los kilos volvieron a sus lotes de origen.");
        });
    }//Fin del metodo CancelarPedidoAsync

    /// <summary>
    /// Abre el formulario en modo modificar. Misma regla que cancelar.
    /// </summary>
    [RelayCommand]
    private Task ModificarAsync()
    {
        if (Pedido is null)
            return Task.CompletedTask;

        return Navegacion.IrAAsync("formulariopedido", new Dictionary<string, object>
        {
            ["idPedido"] = Pedido.IdPedido
        });
    }//Fin del metodo ModificarAsync

}//Fin de la clase DetallePedidoViewModel