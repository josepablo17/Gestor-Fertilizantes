using System.ComponentModel.DataAnnotations;

namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Entradas;

public sealed class CompraDocumentoCrearDTO : CabeceraCompraEntradaDTO
{
    public Guid IdOperacion { get; init; }
    [Required, MinLength(1), MaxLength(100)] public CompraRenglonCrearDTO[] Lineas { get; init; } = [];
}
