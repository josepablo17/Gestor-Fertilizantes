using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class ImputacionCompraDTO : OperacionPresupuestoDTO
{
    [StringLength(1000)]
    public string? MotivoExceso { get; init; }

    [Required, MinLength(1), MaxLength(100)]
    public ImputacionPartidaDTO[] Distribucion { get; init; } = [];
}
