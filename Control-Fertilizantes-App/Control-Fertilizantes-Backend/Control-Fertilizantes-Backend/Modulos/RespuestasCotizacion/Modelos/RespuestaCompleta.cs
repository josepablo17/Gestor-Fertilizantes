namespace Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.Modelos;

public sealed record RespuestaCompleta(RespuestaRegistro Cabecera, IReadOnlyList<LineaRespuestaRegistro> Lineas,
    IReadOnlyList<CambioRespuestaRegistro> Historial);
