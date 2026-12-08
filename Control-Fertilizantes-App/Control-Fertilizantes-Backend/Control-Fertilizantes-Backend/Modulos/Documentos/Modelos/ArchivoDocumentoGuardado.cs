namespace Control_Fertilizantes_Backend.Modulos.Documentos.Modelos;

public record ArchivoDocumentoGuardado(string Clave, byte[] Sha256, long TamanoBytes);
