namespace Control_Fertilizantes_Backend.Modulos.Documentos.Modelos;

// El COMMIT se envió pero no se supo si SQL lo confirmó. El archivo ya guardado
// se conserva, porque podría estar registrado.
public sealed class ConfirmacionRegistroIncierta(Exception causa)
    : Exception("No se pudo confirmar el resultado del registro del documento.", causa);
