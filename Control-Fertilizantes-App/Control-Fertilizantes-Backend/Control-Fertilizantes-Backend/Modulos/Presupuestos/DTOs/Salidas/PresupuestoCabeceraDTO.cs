namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record PresupuestoCabeceraDTO(long IdPresupuesto, string Nombre, int? IdFinca, string? Finca,
    DateTime FechaInicio, DateTime FechaFin, string Moneda, string Estado, DateTime FechaCreacion,
    DateTime? FechaAprobacion, DateTime? FechaCierre, string? MotivoCierre, Guid Version);
