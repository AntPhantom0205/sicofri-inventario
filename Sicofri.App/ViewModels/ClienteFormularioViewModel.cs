using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Models;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Clientes;
using Sicofri.Shared.Enums;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Registrar, editar o consultar un cliente.
/// Todos registran; Jefe y Secretaria editan y eliminan; el Empleado ve en modo lectura.
/// </summary>
public partial class ClienteFormularioViewModel : ViewModelBase, IQueryAttributable
{
    // Mismos límites y formato que ClienteService de la API.
    private const int LargoMaximoNombre = 60;
    private const int LargoMaximoUbicacion = 150;
    private const int LargoMaximoContacto = 60;
    private static readonly Regex FormatoTelefono = new(@"^[0-9+\-\s()]{8,20}$");

    private readonly IClienteService _clientes;
    private readonly bool _esAdministrativo;

    private int? _idCliente;
    private bool _cargado;
    private ClienteDto? _clienteOriginal;

    public ClienteFormularioViewModel(IClienteService clientes, ISesionService sesion,
        INavegacionService navegacion)
        : base(navegacion)
    {
        _clientes = clientes;
        _esAdministrativo = sesion.TieneRol(Rol.Jefe) || sesion.TieneRol(Rol.Secretaria);

        Titulo = "Nuevo cliente";
        Nombre = string.Empty;
        UbicacionDetalle = string.Empty;
        Telefono = string.Empty;
        NombreContacto = string.Empty;
        TextoEntregas = string.Empty;
        MensajeError = string.Empty;
    }

    public List<OpcionProvincia> Provincias { get; } = OpcionProvincia.Todas();

    //Modo

    [ObservableProperty]
    public partial string Titulo { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsNuevo))]
    [NotifyPropertyChangedFor(nameof(PuedeModificar))]
    [NotifyPropertyChangedFor(nameof(SoloLectura))]
    [NotifyPropertyChangedFor(nameof(PuedeEliminar))]
    public partial bool EsEdicion { get; set; }

    public bool EsNuevo => !EsEdicion;

    /// <summary>
    /// Todos pueden registrar; solo Jefe y Secretaria pueden modificar uno existente.
    /// </summary>
    public bool PuedeModificar => EsNuevo || _esAdministrativo;

    public bool SoloLectura => !PuedeModificar;

    public bool PuedeEliminar => EsEdicion && _esAdministrativo;

    //Campos

    [ObservableProperty]
    public partial string Nombre { get; set; }

    [ObservableProperty]
    public partial OpcionProvincia? ProvinciaSeleccionada { get; set; }

    [ObservableProperty]
    public partial string UbicacionDetalle { get; set; }

    [ObservableProperty]
    public partial string Telefono { get; set; }

    [ObservableProperty]
    public partial string NombreContacto { get; set; }

    /// <summary>Solo al ver o editar: "3 entrega(s) recibida(s)".</summary>
    [ObservableProperty]
    public partial string TextoEntregas { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    public partial string MensajeError { get; set; }

    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    //Carga

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idCliente", out var valor) && valor is int idCliente)
            _idCliente = idCliente;
    }//Fin del metood ApplyQueryAttributes

    public async Task AlAparecerAsync()
    {
        if (_cargado || _idCliente is not int id)
            return;

        await EjecutarAsync(async () =>
        {
            var cliente = await _clientes.ObtenerAsync(id);
            _clienteOriginal = cliente;

            EsEdicion = true;
            Titulo = _esAdministrativo ? "Editar cliente" : "Cliente";

            Nombre = cliente.Nombre;
            ProvinciaSeleccionada = Provincias.FirstOrDefault(p => p.Provincia == cliente.Provincia);
            UbicacionDetalle = cliente.UbicacionDetalle;
            Telefono = cliente.Telefono ?? string.Empty;
            NombreContacto = cliente.NombreContacto ?? string.Empty;
            TextoEntregas = $"{cliente.EntregasRecibidas} entrega(s) recibida(s)";

            _cargado = true;
        });
    }//Fin del metodo AlAparecerAsync

    //Guardar

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;

        var errores = Validar();
        if (errores.Count > 0)
        {
            MensajeError = "Revise lo siguiente:\n• " + string.Join("\n• ", errores);
            return;
        }

        string nombre = Nombre.Trim();
        var provincia = ProvinciaSeleccionada!.Provincia!.Value;
        string ubicacion = UbicacionDetalle.Trim();
        // Los opcionales vacíos se envían como null, igual que los guarda la API.
        string? telefono = string.IsNullOrWhiteSpace(Telefono) ? null : Telefono.Trim();
        string? contacto = string.IsNullOrWhiteSpace(NombreContacto) ? null : NombreContacto.Trim();

        await EjecutarAsync(async () =>
        {
            if (_idCliente is int id)
            {
                await _clientes.ActualizarAsync(id, new ActualizarClienteRequest(
                    Nombre: nombre,
                    Provincia: provincia,
                    UbicacionDetalle: ubicacion,
                    Telefono: telefono,
                    NombreContacto: contacto));

                await Navegacion.MostrarMensajeAsync("Cliente actualizado",
                    $"Los datos de {nombre} se guardaron correctamente.");
            }
            else
            {
                await _clientes.CrearAsync(new CrearClienteRequest(
                    Nombre: nombre,
                    Provincia: provincia,
                    UbicacionDetalle: ubicacion,
                    Telefono: telefono,
                    NombreContacto: contacto));

                await Navegacion.MostrarMensajeAsync("Cliente registrado",
                    $"{nombre} se registró en {ProvinciaSeleccionada.Nombre}.");
            }

            await Navegacion.IrAAsync("..");
        }, alError: mensaje => MensajeError = mensaje);
    }//Fin del metodo GuardarAsync

    private List<string> Validar()
    {
        var errores = new List<string>();

        string nombre = Nombre.Trim();
        if (nombre.Length == 0)
            errores.Add("Digite el nombre del cliente.");
        else if (nombre.Length > LargoMaximoNombre)
            errores.Add($"El nombre debe tener máximo {LargoMaximoNombre} caracteres.");

        if (ProvinciaSeleccionada is null)
            errores.Add("Seleccione la provincia.");

        string ubicacion = UbicacionDetalle.Trim();
        if (ubicacion.Length == 0)
            errores.Add("Digite la ubicación o dirección del cliente.");
        else if (ubicacion.Length > LargoMaximoUbicacion)
            errores.Add($"La ubicación debe tener máximo {LargoMaximoUbicacion} caracteres.");

        string telefono = Telefono.Trim();
        if (telefono.Length > 0 && !FormatoTelefono.IsMatch(telefono))
            errores.Add("El teléfono no es válido. Use solo números (ej. 8888-7777 o +506 8888 7777).");

        if (NombreContacto.Trim().Length > LargoMaximoContacto)
            errores.Add($"El nombre del contacto debe tener máximo {LargoMaximoContacto} caracteres.");

        return errores;
    }//Fin del metodo Validar

    //Eliminar

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (_clienteOriginal is null)
            return;

        bool confirmado = await Navegacion.ConfirmarAsync(
         "Eliminar cliente",
         $"¿Eliminar a {_clienteOriginal.Nombre}? Esta acción no se puede deshacer.",
         esPeligroso: true);

        if (!confirmado)
            return;

        // Si tiene pedidos, la API responde 409 y el mensaje sale en una ventana.
        await EjecutarAsync(async () =>
        {
            await _clientes.EliminarAsync(_clienteOriginal.IdCliente);
            await Navegacion.MostrarMensajeAsync("Cliente eliminado",
                $"{_clienteOriginal.Nombre} se eliminó correctamente.");
            await Navegacion.IrAAsync("..");
        });
    }//FIn del metodo Eliminar
}//Fin de la clase ClienteFormularioViewModel