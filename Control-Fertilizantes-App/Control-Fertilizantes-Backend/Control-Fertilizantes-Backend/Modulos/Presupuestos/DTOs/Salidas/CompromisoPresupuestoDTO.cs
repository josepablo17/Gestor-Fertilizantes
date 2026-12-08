namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record CompromisoPresupuestoDTO(long IdCompromisoCompra, long IdCompromisoDetalle, long IdPartidaPresupuesto,
    int? IdProformaProveedorDetalle, DateTime FechaCompromiso, string Estado, decimal MontoReservado,
    decimal Pendiente, decimal Ejecutado, string? MotivoCierre);
