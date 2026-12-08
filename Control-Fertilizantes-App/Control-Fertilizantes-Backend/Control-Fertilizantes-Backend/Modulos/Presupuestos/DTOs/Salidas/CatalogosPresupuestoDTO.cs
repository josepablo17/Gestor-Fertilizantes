namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record CatalogosPresupuestoDTO(IReadOnlyList<FincaPresupuestoDTO> Fincas, IReadOnlyList<RubroPresupuestoDTO> Rubros);
