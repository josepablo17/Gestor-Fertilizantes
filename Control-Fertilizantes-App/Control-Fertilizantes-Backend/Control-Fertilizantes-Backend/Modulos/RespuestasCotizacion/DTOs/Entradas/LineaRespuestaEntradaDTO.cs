using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Control_Fertilizantes_Backend.Comun.Validacion;

namespace Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.DTOs.Entradas;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class LineaRespuestaEntradaDTO
{
    public long? IdSolicitudDetalle { get; init; }
    public int? NumeroLinea { get; init; }
    public int? IdPresentacionProducto { get; init; }
    [StringLength(100, ErrorMessage = "{0} admite hasta {1} caracteres.")] public string? Codigo { get; init; }
    [StringLength(500, ErrorMessage = "{0} admite hasta {1} caracteres.")] public string? Descripcion { get; init; }
    [Required(ErrorMessage = "Indique el tipo de oferta.")]
    [RegularExpression("^(Solicitada|Alternativa|Adicional)$", ErrorMessage = "El tipo de oferta debe ser Solicitada, Alternativa o Adicional.")]
    public string TipoOferta { get; init; } = "";
    [Required(ErrorMessage = "Indique el estado de la oferta.")]
    [RegularExpression("^(Cotizada|SinCotizar|NoDisponible)$", ErrorMessage = "El estado de la oferta debe ser Cotizada, SinCotizar o NoDisponible.")]
    public string EstadoOferta { get; init; } = "";
    [Required(ErrorMessage = "Indique la base del total.")]
    [RegularExpression("^(Bruto|NetoSinImpuestos|ConImpuestos|SinDefinir)$", ErrorMessage = "La base del total debe ser Bruto, NetoSinImpuestos, ConImpuestos o SinDefinir.")]
    public string BaseTotalLinea { get; init; } = "SinDefinir";
    [DecimalSql(18, 4), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? CantidadEmpaques { get; init; }
    [DecimalSql(18, 6, PermiteCero = true), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? PrecioUnitario { get; init; }
    [DecimalSql(5, 2, PermiteCero = true), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    [Range(typeof(decimal), "0", "100", ErrorMessage = "El descuento porcentual no puede superar 100.")]
    public decimal? DescuentoPorcentaje { get; init; }
    [DecimalSql(18, 4, PermiteCero = true), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? TotalLinea { get; init; }
    [DecimalSql(18, 4, PermiteCero = true), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? DescuentoMonto { get; init; }
    [DecimalSql(18, 4, PermiteCero = true), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? ImpuestoMonto { get; init; }
    [StringLength(1000, ErrorMessage = "{0} admite hasta {1} caracteres.")] public string? MotivoAlternativa { get; init; }
    [StringLength(1000, ErrorMessage = "{0} admite hasta {1} caracteres.")] public string? Observacion { get; init; }
}
