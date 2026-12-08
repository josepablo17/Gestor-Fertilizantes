using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Control_Fertilizantes_Backend.Comun.Validacion;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

// Partida con su monto inicial. La usan tanto la creación como la edición del borrador.
public sealed class PartidaInicialDTO
{
    [Range(1, int.MaxValue)] public int IdRubroPresupuesto { get; init; }
    [DecimalSql(18, 4), JsonConverter(typeof(DecimalCatalogoJsonConverter))] public decimal Monto { get; init; }
}
