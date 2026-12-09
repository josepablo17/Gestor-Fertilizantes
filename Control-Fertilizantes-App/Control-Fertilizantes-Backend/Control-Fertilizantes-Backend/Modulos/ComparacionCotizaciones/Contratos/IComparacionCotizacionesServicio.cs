using Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.DTOs.Salidas;

namespace Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.Contratos;

public interface IComparacionCotizacionesServicio
{
    Task<ComparacionSolicitudDTO> CompararAsync(long idSolicitud, ComparacionSolicitudConsultaDTO entrada, CancellationToken cancelacion);
}
