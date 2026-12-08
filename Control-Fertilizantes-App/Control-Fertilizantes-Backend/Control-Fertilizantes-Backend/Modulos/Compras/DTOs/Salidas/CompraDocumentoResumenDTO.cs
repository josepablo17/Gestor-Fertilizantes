namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;

public class CompraDocumentoResumenDTO
{
    public long IdCompraCabecera { get; set; }
    public string NumeroCompra => $"COM-{IdCompraCabecera:D6}";
    public int IdProveedor { get; set; }
    public string NombreProveedor { get; set; } = string.Empty;
    public DateTime FechaCompra { get; set; }
    public string Moneda { get; set; } = string.Empty;
    public string? NumeroFactura { get; set; }
    public string? Observaciones { get; set; }
    public int CantidadProductos { get; set; }
    public decimal Total { get; set; }
}
