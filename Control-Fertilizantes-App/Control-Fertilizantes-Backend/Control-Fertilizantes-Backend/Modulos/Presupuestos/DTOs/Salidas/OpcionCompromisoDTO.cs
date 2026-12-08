namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record OpcionCompromisoDTO(long IdCompromisoDetalle, long IdCompromisoCompra, long IdPartidaPresupuesto,
    decimal Pendiente, DateTime FechaCompromiso, string? Producto, string? Proveedor);
