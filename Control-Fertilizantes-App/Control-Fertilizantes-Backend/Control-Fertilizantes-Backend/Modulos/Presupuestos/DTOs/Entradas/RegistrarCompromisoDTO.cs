using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public sealed class RegistrarCompromisoDTO : OperacionPresupuestoDTO
{
    public DateOnly FechaCompromiso { get; init; }

    [Required, RegularExpression("^(CRC|USD)$", ErrorMessage = "La moneda debe ser CRC o USD.")]
    public string Moneda { get; init; } = string.Empty;

    public long? IdSolicitudCotizacion { get; init; }

    [Required, MinLength(1), MaxLength(100)]
    public ReservaPartidaDTO[] Distribucion { get; init; } = [];
}
