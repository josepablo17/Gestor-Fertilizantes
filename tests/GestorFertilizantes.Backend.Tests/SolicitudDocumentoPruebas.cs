using Control_Fertilizantes_Backend.Modulos.Documentos.Contratos;
using Control_Fertilizantes_Backend.Modulos.Documentos.Modelos;
using Control_Fertilizantes_Backend.Modulos.SolicitudesCotizacion.Contratos;
using Control_Fertilizantes_Backend.Modulos.SolicitudesCotizacion.Modelos;
using Control_Fertilizantes_Backend.Modulos.SolicitudesCotizacion.Servicios;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestorFertilizantes.Backend.Tests;

// El PDF generado se guarda antes de registrarlo en SQL. Si SQL lo rechaza antes del
// COMMIT, el archivo no quedó registrado y debe retirarse; solo se conserva cuando
// el resultado del COMMIT es incierto.
public class SolicitudDocumentoPruebas
{
    [Fact]
    public async Task Un_rechazo_de_SQL_antes_del_commit_retira_el_archivo_generado()
    {
        var almacen = new AlmacenFalso();
        var servicio = Servicio(new RepositorioFalso(new InvalidOperationException("Rechazo antes del COMMIT.")), almacen);

        await Assert.ThrowsAsync<InvalidOperationException>(() => servicio.GenerarDocumentoAsync(Id, Destino, CancellationToken.None));

        Assert.Equal(["clave-generada"], almacen.Eliminados);
    }

    [Fact]
    public async Task Un_commit_incierto_conserva_el_archivo_generado()
    {
        var almacen = new AlmacenFalso();
        var incierto = new ConfirmacionRegistroIncierta(new TimeoutException());
        var servicio = Servicio(new RepositorioFalso(incierto), almacen);

        await Assert.ThrowsAsync<ConfirmacionRegistroIncierta>(() => servicio.GenerarDocumentoAsync(Id, Destino, CancellationToken.None));

        Assert.Empty(almacen.Eliminados);
    }

    private static readonly long Id = SolicitudesPdfPruebas.Ejemplo().IdSolicitudCotizacion;
    private const long Destino = 2001;

    private static SolicitudServicio Servicio(ISolicitudRepositorio repositorio, IAlmacenDocumentos almacen) =>
        new(repositorio, new GeneradorFalso(), almacen, TimeProvider.System, NullLogger<SolicitudServicio>.Instance);

    private sealed class GeneradorFalso : IGeneradorSolicitudPdf
    {
        public string VersionPlantilla => "GF-SOL-2";
        public byte[] Generar(Solicitud solicitud, SolicitudDestinatario destinatario) => "%PDF-1.7"u8.ToArray();
    }

    private sealed class AlmacenFalso : IAlmacenDocumentos
    {
        public List<string> Eliminados { get; } = [];
        public Task<ArchivoDocumentoGuardado> GuardarAsync(IdentidadDocumentoSolicitud identidad, byte[] contenido, CancellationToken cancelacion) =>
            Task.FromResult(new ArchivoDocumentoGuardado("clave-generada", new byte[32], contenido.Length));
        public Task EliminarNoRegistradoAsync(string clave) { Eliminados.Add(clave); return Task.CompletedTask; }
        public Task<byte[]> LeerVerificadoAsync(IdentidadDocumentoSolicitud identidad, Documento documento, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task<ArchivoDocumentoGuardado> GuardarRecibidoAsync(IdentidadDocumentoSolicitud identidad, byte[] contenido, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task<byte[]> LeerRecibidoVerificadoAsync(IdentidadDocumentoSolicitud identidad, Documento documento, CancellationToken cancelacion) => throw new NotSupportedException();
    }

    private sealed class RepositorioFalso(Exception fallo) : ISolicitudRepositorio
    {
        public Task<Solicitud> ObtenerAsync(long id, CancellationToken cancelacion) => Task.FromResult(SolicitudesPdfPruebas.Ejemplo(1));
        public Task<long?> RegistrarDocumentoAsync(long idSolicitud, long idDestinatario, string nombre, string versionPlantilla,
            ArchivoDocumentoGuardado archivo, CancellationToken cancelacion) => Task.FromException<long?>(fallo);
        public Task<long> GuardarBorradorAsync(long? id, SolicitudGuardar datos, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task<(long Total, IReadOnlyList<SolicitudListadoRegistro> Filas)> ListarAsync(string? estado, string? buscar, int pagina, int tamano, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task EmitirAsync(long id, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task<long> CrearRevisionAsync(long id, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task CambiarEstadoAsync(long id, string estado, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task<Documento> ObtenerDocumentoAsync(long id, CancellationToken cancelacion) => throw new NotSupportedException();
        public Task RegistrarEnvioAsync(long idSolicitud, long idDestinatario, long idDocumento, DateTime fecha, CancellationToken cancelacion) => throw new NotSupportedException();
    }
}
