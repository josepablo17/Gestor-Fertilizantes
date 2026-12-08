using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Entradas;

public sealed class CompraCabeceraActualizarDTO : CabeceraCompraEntradaDTO
{
    [Required] public byte[] Version { get; init; } = [];
}
