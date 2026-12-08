namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record PresupuestoResumenDTO(long IdPresupuesto, string Nombre, int? IdFinca, string? Finca,
    DateTime FechaInicio, DateTime FechaFin, string Moneda, string Estado, decimal MontoInicial,
    decimal Aprobado, decimal Comprometido, decimal Ejecutado, decimal Disponible);
