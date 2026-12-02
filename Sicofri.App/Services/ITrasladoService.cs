using Sicofri.Shared.Dtos.Traslados;
using Sicofri.Shared.Dtos;

namespace Sicofri.App.Services;

/// <summary>Traslados entre ubicaciones y su bitacora.</summary>
public interface ITrasladoService
{
    Task<MovimientoDto> TrasladarAsync(CrearTrasladoRequest datos);
    /// <summary>
    /// Una pagina de la bitacora, del movimiento mas reciente al mas antiguo.
    /// </summary>
    Task<ResultadoPaginado<MovimientoDto>> ObtenerBitacoraAsync(
        string? producto, DateOnly? desde, DateOnly? hasta, int pagina, int tamanoPagina);
}//Fin de la Interfaz ITrasladoService