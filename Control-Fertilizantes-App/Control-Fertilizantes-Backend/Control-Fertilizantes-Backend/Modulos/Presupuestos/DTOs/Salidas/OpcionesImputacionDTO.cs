namespace Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Salidas;

public record OpcionesImputacionDTO(IReadOnlyList<OpcionPartidaDTO> Partidas, IReadOnlyList<OpcionCompromisoDTO> Compromisos);
