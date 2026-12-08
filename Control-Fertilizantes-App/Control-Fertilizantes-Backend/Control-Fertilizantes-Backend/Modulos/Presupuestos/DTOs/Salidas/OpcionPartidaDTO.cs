namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record OpcionPartidaDTO(long IdPartidaPresupuesto, long IdPresupuesto, string Presupuesto, string? Finca,
    string Rubro, decimal Disponible);
