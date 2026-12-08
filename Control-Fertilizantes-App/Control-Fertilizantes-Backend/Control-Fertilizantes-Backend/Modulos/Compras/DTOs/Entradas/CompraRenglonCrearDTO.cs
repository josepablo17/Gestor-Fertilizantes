using Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

namespace Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Entradas;

public sealed class CompraRenglonCrearDTO : CompraRenglonEntradaDTO
{
    public ImputacionCompraDTO? ImputacionPresupuesto { get; init; }
}
