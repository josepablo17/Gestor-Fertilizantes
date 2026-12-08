using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class CatalogoPresupuestoDTO
{
    [Required, StringLength(30)]
    public string Codigo { get; init; } = string.Empty;

    [Required, StringLength(150)]
    public string Nombre { get; init; } = string.Empty;
}
