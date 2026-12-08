using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Control_Fertilizantes_Backend.Comun.Validacion;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class PartidaBorradorDTO
{
    [Range(1, int.MaxValue)] public int IdRubroPresupuesto { get; init; }
    [DecimalSql(18, 4), JsonConverter(typeof(DecimalCatalogoJsonConverter))] public decimal Monto { get; init; }
}
