using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class EditarBorradorPresupuestoDTO
{
    public Guid IdOperacion { get; init; }
    public Guid Version { get; init; }
    [Required, StringLength(150)] public string Nombre { get; init; } = string.Empty;
    public int? IdFinca { get; init; }
    public DateOnly FechaInicio { get; init; }
    public DateOnly FechaFin { get; init; }
    [Required, RegularExpression("^(CRC|USD)$", ErrorMessage = "La moneda debe ser CRC o USD.")] public string Moneda { get; init; } = string.Empty;
    [Required, MinLength(1), MaxLength(100)] public PartidaBorradorDTO[] Partidas { get; init; } = [];
}
