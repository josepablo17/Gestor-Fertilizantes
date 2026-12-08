namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record PresupuestoDetalleDTO(PresupuestoCabeceraDTO Presupuesto, IReadOnlyList<PartidaPresupuestoDTO> Partidas,
    IReadOnlyList<MovimientoPresupuestoDTO> Movimientos, IReadOnlyList<CompromisoPresupuestoDTO> Compromisos);
