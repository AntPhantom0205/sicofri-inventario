using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos;
using Sicofri.Shared.Dtos.Pedidos;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Lista de pedidos paginada (desplazamiento infinito), con busqueda
/// por numero o cliente y filtro por estado.
/// </summary>
public partial class PedidosViewModel : ViewModelBase
{
    private const int TamanoPagina = 20;

    private readonly IPedidoService _pedidos;

    private int _paginaActual;
    private int _totalPaginas;
    private bool _cargandoPagina;
    private bool _listo;

    public PedidosViewModel(IPedidoService pedidos, INavegacionService navegacion)
        : base(navegacion)
    {
        _pedidos = pedidos;

        Busqueda = string.Empty;
        Resumen = string.Empty;
        EstadoSeleccionado = Estados[0];
    }

    public ObservableCollection<PedidoResumenDto> Pedidos { get; } = new();

    public List<OpcionEstadoPedido> Estados { get; } = OpcionEstadoPedido.ConTodos();

    [ObservableProperty]
    public partial string Busqueda { get; set; }

    [ObservableProperty]
    public partial OpcionEstadoPedido? EstadoSeleccionado { get; set; }

    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    [ObservableProperty]
    public partial bool CargandoMas { get; set; }

    [ObservableProperty]
    public partial PedidoResumenDto? PedidoElegido { get; set; }

    //Carga

    public async Task AlAparecerAsync()
    {
        await CargarAsync();
        _listo = true;
    }//Fin del metodo AlAparecerAsync

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var resultado = await ObtenerPaginaAsync(1);

            Pedidos.Clear();
            foreach (var pedido in resultado.Elementos)
                Pedidos.Add(pedido);

            _paginaActual = 1;
            _totalPaginas = resultado.TotalPaginas;
            Resumen = resultado.Total == 0 ? string.Empty : $"{resultado.Total} pedido(s)";
        });

        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    [RelayCommand]
    private async Task CargarMasAsync()
    {
        if (_cargandoPagina || _paginaActual >= _totalPaginas)
            return;

        _cargandoPagina = true;
        CargandoMas = true;

        try
        {
            await EjecutarAsync(async () =>
            {
                var resultado = await ObtenerPaginaAsync(_paginaActual + 1);

                var idsMostrados = Pedidos.Select(p => p.IdPedido).ToHashSet();
                foreach (var pedido in resultado.Elementos.Where(p => !idsMostrados.Contains(p.IdPedido)))
                    Pedidos.Add(pedido);

                _paginaActual = resultado.Pagina;
                _totalPaginas = resultado.TotalPaginas;
            });
        }
        finally
        {
            _cargandoPagina = false;
            CargandoMas = false;
        }
    }//Fin del metodo CargarMasAsync

    private Task<ResultadoPaginado<PedidoResumenDto>> ObtenerPaginaAsync(int pagina)
    {
        return _pedidos.BuscarAsync(EstadoSeleccionado?.Estado, TextoBusqueda(), pagina, TamanoPagina);
    }//Fin del metodo ObtenerPaginaAsync

    /// <summary>
    /// "PE" o "PE-" solos todavia no son un numero de pedido: se muestran todos
    /// (si no, la API los buscaria como nombre de cliente y no encontraria nada).
    /// </summary>
    private string? TextoBusqueda()
    {
        string texto = Busqueda.Trim();

        bool soloPrefijo = texto.Equals("PE", StringComparison.OrdinalIgnoreCase)
                        || texto.Equals("PE-", StringComparison.OrdinalIgnoreCase);

        return soloPrefijo ? null : texto;
    }//Fin del metodo TextoBusqueda

    //Filtros

    partial void OnEstadoSeleccionadoChanged(OpcionEstadoPedido? value)
    {
        if (_listo && value is not null)
            CargarCommand.Execute(null);
    }//Fin del metodo OnEstadoSeleccionadoChanged

    partial void OnBusquedaChanged(string value)
    {
        if (_listo && string.IsNullOrEmpty(value))
            CargarCommand.Execute(null);
    }//Fin del metodo OnBusquedaChanged

    //Abrir el detalle

    partial void OnPedidoElegidoChanged(PedidoResumenDto? value)
    {
        if (value is not null)
            AbrirPedidoCommand.Execute(value);
    }//Fin del metodo OnPedidoElegidoChanged

    [RelayCommand]
    private async Task AbrirPedidoAsync(PedidoResumenDto pedido)
    {
        await EjecutarAsync(() => Navegacion.IrAAsync("detallepedido", new Dictionary<string, object>
        {
            ["idPedido"] = pedido.IdPedido
        }));

        PedidoElegido = null;
    }//Fin del metodo AbrirPedidoAsync

    [RelayCommand]
    private Task NuevoAsync()
    {
        return Navegacion.IrAAsync("formulariopedido");
    }//Fin del metodo NuevoAsync

}//Fin de la clase  PedidosViewModel