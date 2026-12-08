using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Entradas;

public class CabeceraCompraEntradaDTO
{
    [Range(1, int.MaxValue)] public int IdProveedor { get; init; }
    public DateOnly FechaCompra { get; init; }
    [Required, RegularExpression("^(CRC|USD)$", ErrorMessage = "La moneda debe ser CRC o USD.")] public string Moneda { get; init; } = string.Empty;
    [StringLength(100)] public string? NumeroFactura { get; init; }
    [StringLength(500)] public string? Observaciones { get; init; }
}
