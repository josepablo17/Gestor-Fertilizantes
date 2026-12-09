using Control_Fertilizantes_Backend.Comun.Paginacion;
using Control_Fertilizantes_Backend.Modulos.Documentos.Modelos;
using Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.DTOs.Salidas;

namespace Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.Contratos;

public interface IRespuestaCotizacionServicio
{
    Task<RespuestaCotizacionDTO> RecibirAsync(long idSolicitud, long idDestinatario, string nombreArchivo, Stream contenido, long longitud, CancellationToken ct);
    Task<PaginaRespuesta<RespuestaResumenDTO>> ListarAsync(long idSolicitud, long idDestinatario, int pagina, int tamano, CancellationToken ct);
    Task<RespuestaCotizacionDTO> ObtenerAsync(int id, CancellationToken ct);
    Task<ArchivoDocumentoDescarga> DescargarAsync(int id, CancellationToken ct);
    Task<RespuestaCotizacionDTO> AjustarCabeceraAsync(int id, AjustarCabeceraRespuestaDTO entrada, CancellationToken ct);
    Task<RespuestaCotizacionDTO> GuardarLineaAsync(int id, int? idLinea, AjustarLineaRespuestaDTO entrada, CancellationToken ct);
    Task<RespuestaCotizacionDTO> RevisarLineaAsync(int id, int idLinea, RevisionLineaRespuestaDTO entrada, CancellationToken ct);
    Task<RespuestaCotizacionDTO> ConciliarAsync(int id, ConciliarRespuestaDTO entrada, CancellationToken ct);
    Task<RespuestaCotizacionDTO> ValidarAsync(int id, CancellationToken ct);
    Task<RespuestaCotizacionDTO> CancelarAsync(int id, MotivoRespuestaDTO entrada, CancellationToken ct);
    Task<RespuestaCotizacionDTO> CrearRevisionAsync(int id, CancellationToken ct);
}
