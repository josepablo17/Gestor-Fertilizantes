using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public class OperacionPresupuestoDTO
{
    public Guid IdOperacion { get; init; }

    [Required, StringLength(1000)]
    public string Motivo { get; init; } = string.Empty;
}
