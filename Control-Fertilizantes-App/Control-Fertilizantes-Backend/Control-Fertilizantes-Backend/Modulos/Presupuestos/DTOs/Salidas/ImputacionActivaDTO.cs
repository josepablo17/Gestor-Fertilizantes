namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record ImputacionActivaDTO(long IdPresupuesto, string Presupuesto, string? Finca, string Rubro,
    string Estado, decimal Monto, long? IdCompromisoDetalle);
