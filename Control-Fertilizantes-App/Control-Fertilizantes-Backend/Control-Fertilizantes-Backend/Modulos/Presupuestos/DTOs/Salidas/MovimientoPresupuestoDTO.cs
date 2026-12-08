namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record MovimientoPresupuestoDTO(long IdMovimientoPresupuesto, Guid IdOperacion, long IdPartidaPresupuesto,
    string Tipo, decimal CambioAprobado, decimal CambioComprometido, decimal CambioEjecutado, long? IdCompra,
    long? IdCompromisoDetalle, long? IdMovimientoRevertido, string? MotivoExceso, string Motivo,
    DateTime FechaRegistro, string UsuarioSql);
