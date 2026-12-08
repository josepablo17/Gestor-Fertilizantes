using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Control_Fertilizantes_Backend.Comun.Validacion;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class EstablecerMontoPartidaDTO : OperacionPresupuestoDTO
{
    [Required, DecimalOferta(18, 4), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? NuevoMonto { get; init; }
    [Required, DecimalOferta(28, 4), JsonConverter(typeof(DecimalOfertaJsonConverter))]
    public decimal? MontoAprobadoEsperado { get; init; }
}
