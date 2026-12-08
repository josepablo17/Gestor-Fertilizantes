namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;

public record ImputacionPartidaDTO(long IdPartidaPresupuesto, decimal Monto, long? IdCompromisoDetalle);
