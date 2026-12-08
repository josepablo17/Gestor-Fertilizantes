using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class FinalizarCompromisoDTO : OperacionPresupuestoDTO
{
    [Required, RegularExpression("Cerrado|Cancelado")]
    public string Estado { get; init; } = string.Empty;
}
