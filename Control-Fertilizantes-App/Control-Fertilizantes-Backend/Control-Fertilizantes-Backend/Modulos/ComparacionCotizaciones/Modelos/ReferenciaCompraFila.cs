namespace Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.Modelos;

public sealed class ReferenciaCompraFila
{
    public long IdSolicitudCotizacionDetalle { get; init; }
    public long IdCompra { get; init; }
    public DateTime FechaCompra { get; init; }
    public string? NombreProveedor { get; init; }
    public decimal PrecioPorUnidadBase { get; init; }
}
