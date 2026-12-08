namespace Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.DTOs.Salidas;

public sealed record ReferenciaCompraDTO(long IdCompra, DateOnly FechaCompra, string? NombreProveedor, decimal PrecioPorUnidadBase);
