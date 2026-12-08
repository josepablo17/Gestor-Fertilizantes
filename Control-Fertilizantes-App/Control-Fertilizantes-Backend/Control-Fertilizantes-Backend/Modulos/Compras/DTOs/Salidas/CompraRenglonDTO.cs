namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;

public sealed class CompraRenglonDTO
{
    public long IdCompra { get; set; }
    public int NumeroLinea { get; set; }
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public int IdPresentacionProducto { get; set; }
    public string Presentacion { get; set; } = string.Empty;
    public decimal CantidadPresentacion { get; set; }
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal CantidadComprada { get; set; }
    public decimal PrecioTotal { get; set; }
    public decimal PrecioUnitarioCalculado { get; set; }
    public string? Observaciones { get; set; }
}
