using CommunityToolkit.Maui.Views;
using Sicofri.App.Services;

namespace Sicofri.App.Views;

/// <summary>
/// Cuadro de mensaje o confirmacion con el diseño de Sicofri.
/// Devuelve true si se toco el boton de aceptar y false si se toco cancelar.
/// Lo usa NavegacionService; los ViewModels no lo conocen.
/// </summary>
public partial class DialogoPopup : Popup<bool>
{
    public DialogoPopup(string titulo, string mensaje, TipoDialogo tipo, string aceptar, string? cancelar)
    {
        InitializeComponent();

        LblTitulo.Text = titulo;
        LblMensaje.Text = mensaje;
        BtnAceptar.Text = aceptar;

        // Icono y color segun el tipo de cuadro
        var (icono, color) = tipo switch
        {
            TipoDialogo.Exito => ("icono_dlg_exito.png", "#66BB6A"),
            TipoDialogo.Error => ("icono_dlg_error.png", "#EF9A9A"),
            TipoDialogo.Peligro => ("icono_dlg_peligro.png", "#EF9A9A"),
            TipoDialogo.Pregunta => ("icono_dlg_pregunta.png", "#81D4FA"),
            _ => ("icono_dlg_info.png", "#81D4FA")
        };
        Icono.Source = icono;
        CirculoIcono.BackgroundColor = Color.FromArgb(color).WithAlpha(0.18f);

        // Un mensaje no tiene "Cancelar": Aceptar pasa a ocupar las dos columnas.
        if (cancelar is null)
        {
            BtnCancelar.IsVisible = false;
            Grid.SetColumn(BtnAceptar, 0);
            Grid.SetColumnSpan(BtnAceptar, 2);
        }
        else
        {
            BtnCancelar.Text = cancelar;
        }

        // Acciones que no se deshacen: boton rojo.
        if (tipo == TipoDialogo.Peligro &&
            Application.Current is not null &&
            Application.Current.Resources.TryGetValue("BotonPeligro", out var estilo))
        {
            BtnAceptar.Style = (Style)estilo;
        }
    }

    private async void OnAceptarClicked(object? sender, EventArgs e)
    {
        await CloseAsync(true);
    }//Fin del metodo OnAceptarClicked

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await CloseAsync(false);
    }//Fin del metodo OnCancelarClicked
}//Fin de la clase DialogoPopup