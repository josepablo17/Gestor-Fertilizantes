using System.Text.Json;

namespace Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.DTOs.Salidas;

public sealed record CambioRespuestaDTO(long IdCambioCotizacion, int? IdProformaProveedorDetalle, string Origen,
    string? Motivo, DateTimeOffset FechaCambio, JsonElement Cambios);
