namespace Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.DTOs.Salidas;

public sealed record ReferenciaCompraDTO(int IdCompra, DateOnly FechaCompra, string? NombreProveedor, decimal PrecioPorUnidadBase);
