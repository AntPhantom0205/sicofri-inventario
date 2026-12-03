using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sicofri.App.Services;
using Sicofri.Shared.Dtos.Configuracion;

namespace Sicofri.App.ViewModels;

/// <summary>
/// Configuracion del sistema (solo Jefe): dias de anticipacion para las alertas
/// de caducidad y revision manual de caducidades.
/// </summary>
public partial class ConfiguracionViewModel : ViewModelBase
{
    private readonly IConfiguracionService _configuracion;
    private readonly INotificacionService _notificaciones;
    // Límites de los botones − y +.
    private const int DiasMinimo = 1;
    private const int DiasMaximo = 60;

    public ConfiguracionViewModel(IConfiguracionService configuracion,
        INotificacionService notificaciones, INavegacionService navegacion)
        : base(navegacion)
    {
        _configuracion = configuracion;
        _notificaciones = notificaciones;

        TextoReglaFresco = string.Empty;
        ResultadoRevision = string.Empty;
        Dias = 10;

    }

    /// <summary>
    /// Es double porque el Stepper trabaja con double. Al guardar se convierte a int.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextoDias))]
    [NotifyCanExecuteChangedFor(nameof(RestarDiaCommand))]
    [NotifyCanExecuteChangedFor(nameof(SumarDiaCommand))]
    public partial int Dias { get; set; }

    public string TextoDias => $"{Dias} día(s)";

    /// <summary>
    /// Explicacion de la regla fija de los frescos, con los numeros que da la API.\
    /// </summary>
    [ObservableProperty]
    public partial string TextoReglaFresco { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayResultado))]
    public partial string ResultadoRevision { get; set; }

    public bool HayResultado => !string.IsNullOrEmpty(ResultadoRevision);

    //Carga

    public async Task AlAparecerAsync()
    {
        await EjecutarAsync(async () =>
        {
            var configuracion = await _configuracion.ObtenerAsync();
            MostrarConfiguracion(configuracion);
        });
    }//Fin del metodo AlParecerAsync

    private void MostrarConfiguracion(ConfiguracionDto configuracion)
    {
        Dias = configuracion.DiasAnticipacion;
        TextoReglaFresco =
            $"Los productos frescos duran {configuracion.DiasVidaFresco} días desde su producción " +
            $"y avisan {configuracion.DiasAvisoFresco} día(s) antes de vencer. Esta regla es fija " +
            "(definida con Calimar) y no depende de este valor.";
    }

    //Botones − y +

    [RelayCommand(CanExecute = nameof(PuedeRestarDia))]
    private void RestarDia() => Dias--;

    [RelayCommand(CanExecute = nameof(PuedeSumarDia))]
    private void SumarDia() => Dias++;

    private bool PuedeRestarDia() => Dias > DiasMinimo;

    private bool PuedeSumarDia() => Dias < DiasMaximo;

    //Guardar

    [RelayCommand]
    private async Task GuardarAsync()
    {
        int dias = Dias;

        await EjecutarAsync(async () =>
        {
            var actualizada = await _configuracion.ActualizarAsync(new ActualizarConfiguracionRequest(dias));
            MostrarConfiguracion(actualizada);

            await Navegacion.MostrarMensajeAsync("Configuración guardada",
                $"Ahora los lotes empacados y congelados propios aparecen en riesgo cuando les quedan " +
                $"{actualizada.DiasAnticipacion} día(s) o menos.");
        });
    }//Fun del metodo GuardarAsync

    //Revision manual

    [RelayCommand]
    private async Task RevisarAhoraAsync()
    {
        ResultadoRevision = string.Empty;

        await EjecutarAsync(async () =>
        {
            var resultado = await _notificaciones.RevisarAsync();

            // Deconstrucción del record: toma sus valores por posicion, sin depender de los nombres.
            var (nuevas, cerradas, avisos, _) = resultado;

            ResultadoRevision =
                $"Revisión completada: {nuevas} notificación(es) nueva(s), " +
                $"{cerradas} cerrada(s) por lotes agotados o eliminados, " +
                $"{avisos} aviso(s) enviados al celular del Jefe.";
        });
    }//Fin de la clase RevisarAhoraAsync
}//Fin de la clase ConfiguracionMovel