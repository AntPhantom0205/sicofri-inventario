using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Clientes;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Lista de clientes con busqueda por nombre y filtro por provincia.
/// </summary>
public partial class ClientesViewModel : ViewModelBase
{
    private readonly IClienteService _clientes;
    private bool _listo;

    public ClientesViewModel(IClienteService clientes, INavegacionService navegacion)
        : base(navegacion)
    {
        _clientes = clientes;

        Busqueda = string.Empty;
        Resumen = string.Empty;

        // El filtro no necesita la API: "Todas" + las 7 provincias del enum.
        Provincias.Add(new OpcionProvincia(null, "Todas"));
        foreach (var provincia in OpcionProvincia.Todas())
            Provincias.Add(provincia);

        ProvinciaSeleccionada = Provincias[0];
    }

    public ObservableCollection<ClienteDto> Clientes { get; } = new();

    public ObservableCollection<OpcionProvincia> Provincias { get; } = new();

    [ObservableProperty]
    public partial string Busqueda { get; set; }

    [ObservableProperty]
    public partial OpcionProvincia? ProvinciaSeleccionada { get; set; }

    [ObservableProperty]
    public partial string Resumen { get; set; }

    [ObservableProperty]
    public partial bool EstaRefrescando { get; set; }

    [ObservableProperty]
    public partial ClienteDto? ClienteElegido { get; set; }

    //Carga

    public async Task AlAparecerAsync()
    {
        await CargarAsync();
        _listo = true;
    }

    [RelayCommand]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            var lista = await _clientes.BuscarAsync(Busqueda, ProvinciaSeleccionada?.Provincia);

            Clientes.Clear();
            foreach (var cliente in lista.OrderBy(c => c.Nombre))
                Clientes.Add(cliente);

            Resumen = $"{Clientes.Count} cliente(s)";
        });

        EstaRefrescando = false;
    }//Fin del metodo CargarAsync

    partial void OnProvinciaSeleccionadaChanged(OpcionProvincia? value)
    {
        if (_listo && value is not null)
            CargarCommand.Execute(null);
    }//Fin del metodo OnProvinciaSeleccionadaChanged

    partial void OnBusquedaChanged(string value)
    {
        if (_listo && string.IsNullOrEmpty(value))
            CargarCommand.Execute(null);
    }//Fin del metodo OnBusquedaChanged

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

    [RelayCommand]
    private Task NuevoAsync()
    {
        return Navegacion.IrAAsync("formulariocliente");
    }//Fin del metodo NuevoAsync
}//Fin de la clase ClientesViewModel