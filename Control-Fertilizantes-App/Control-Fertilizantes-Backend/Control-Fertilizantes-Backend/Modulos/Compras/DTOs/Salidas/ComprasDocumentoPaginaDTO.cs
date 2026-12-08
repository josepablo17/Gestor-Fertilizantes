namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;

public record ComprasDocumentoPaginaDTO(long TotalRegistros, IReadOnlyList<CompraDocumentoResumenDTO> Elementos);
