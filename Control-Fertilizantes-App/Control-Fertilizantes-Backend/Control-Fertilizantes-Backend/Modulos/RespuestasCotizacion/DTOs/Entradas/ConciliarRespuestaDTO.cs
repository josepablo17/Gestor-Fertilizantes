using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Control_Fertilizantes_Backend.Comun.Validacion;

namespace Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.DTOs.Entradas;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class ConciliarRespuestaDTO
{
    [StringLength(1000, ErrorMessage = "El motivo admite hasta 1000 caracteres.")]
    public string? Motivo { get; init; }
    [Required(ErrorMessage = "Indique el estado de conciliación.")]
    [RegularExpression("^(Conciliada|ConDiferencias)$", ErrorMessage = "Indique Conciliada o ConDiferencias.")]
    public string EstadoConciliacion { get; init; } = "";
    [DecimalSql(18, 4, PermiteCero = true), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    [Range(typeof(decimal), "0", "1", ErrorMessage = "La tolerancia debe estar entre 0 y 1.")]
    public decimal? Tolerancia { get; init; }
}
