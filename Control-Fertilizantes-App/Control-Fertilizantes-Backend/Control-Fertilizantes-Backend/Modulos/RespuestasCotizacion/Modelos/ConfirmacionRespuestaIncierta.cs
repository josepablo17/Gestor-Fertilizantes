namespace Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.Modelos;

public sealed class ConfirmacionRespuestaIncierta(Exception causa)
    : Exception("No se pudo confirmar el resultado del registro de la proforma.", causa);
