namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record PartidaPresupuestoDTO(long IdPartidaPresupuesto, int IdRubroPresupuesto, string Rubro,
    decimal MontoInicial, decimal Aprobado, decimal Comprometido, decimal Ejecutado, decimal Disponible);
