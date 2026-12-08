namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;

public sealed class CompraDocumentoDTO : CompraDocumentoResumenDTO
{
    public byte[] Version { get; set; } = [];
    public IReadOnlyList<CompraRenglonDTO> Lineas { get; set; } = [];
}
