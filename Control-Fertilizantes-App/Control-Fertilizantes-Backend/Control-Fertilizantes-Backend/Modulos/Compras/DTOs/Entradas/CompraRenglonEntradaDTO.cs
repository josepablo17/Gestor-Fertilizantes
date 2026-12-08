using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Control_Fertilizantes_Backend.Comun.Validacion;

namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Entradas;

public class CompraRenglonEntradaDTO
{
    [Range(1, int.MaxValue)] public int IdProducto { get; init; }
    [Range(1, int.MaxValue)] public int IdPresentacionProducto { get; init; }
    [DecimalSql(14, 0), JsonConverter(typeof(DecimalCatalogoJsonConverter))]
    public decimal CantidadComprada { get; init; }
    [DecimalSql(18, 4), JsonConverter(typeof(DecimalCatalogoJsonConverter))]
    public decimal PrecioTotal { get; init; }
    [StringLength(500)] public string? Observaciones { get; init; }
}
