using Sicofri.Shared.Dtos.Traslados;

namespace Sicofri.App.Services;

/// <summary>Traslados entre ubicaciones y su bitacora.</summary>
public interface ITrasladoService
{
    Task<MovimientoDto> TrasladarAsync(CrearTrasladoRequest datos);
}//Fin de la Interfaz ITrasladoService