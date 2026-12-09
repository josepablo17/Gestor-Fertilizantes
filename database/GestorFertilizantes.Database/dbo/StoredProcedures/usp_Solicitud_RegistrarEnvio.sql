
CREATE   PROCEDURE dbo.usp_Solicitud_RegistrarEnvio
 @IdSolicitudCotizacionProveedor bigint,@IdDocumentoEnviado bigint,@FechaEnvio datetime2(3)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 DECLARE @TranInicial int=@@TRANCOUNT;
 IF @TranInicial=0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION RegistrarEnvio;
 BEGIN TRY
  DECLARE @DocAnterior bigint,@FechaAnterior datetime2(3);
  IF NOT EXISTS(SELECT 1 FROM dbo.SolicitudesCotizacionProveedor sp WITH(UPDLOCK,HOLDLOCK)
   JOIN dbo.SolicitudesCotizacion s ON s.IdSolicitudCotizacion=sp.IdSolicitudCotizacion AND s.Estado='Emitida'
   JOIN dbo.Proveedores p ON p.IdProveedor=sp.IdProveedor AND p.Activo=1 WHERE sp.IdSolicitudCotizacionProveedor=@IdSolicitudCotizacionProveedor)
  THROW 52010,N'El destinatario requiere una solicitud emitida y un proveedor activo.',1;
  SELECT @DocAnterior=IdDocumentoEnviado,@FechaAnterior=FechaEnvio FROM dbo.SolicitudesCotizacionProveedor WHERE IdSolicitudCotizacionProveedor=@IdSolicitudCotizacionProveedor;
  IF @DocAnterior IS NOT NULL AND @DocAnterior<>@IdDocumentoEnviado THROW 52009,N'El documento original del destinatario no se sobrescribe.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Documentos WHERE IdDocumento=@IdDocumentoEnviado AND Origen='Generado') THROW 52000,N'PDF de salida inexistente o no generado.',1;
  -- La proforma pudo cargarse antes de registrar el envio: entonces el destinatario ya respondio.
  DECLARE @PrimeraRespuesta datetime2(3)=(SELECT MIN(FechaCreacion) FROM dbo.ProformasProveedor WHERE IdSolicitudCotizacionProveedor=@IdSolicitudCotizacionProveedor);
  SET @FechaEnvio=COALESCE(@FechaEnvio,SYSUTCDATETIME());
  IF @FechaAnterior IS NULL AND @FechaEnvio>@PrimeraRespuesta
   THROW 52000,N'La fecha de envío no puede ser posterior a la primera respuesta recibida.',1;
  IF @FechaAnterior IS NULL
   UPDATE dbo.SolicitudesCotizacionProveedor SET IdDocumentoEnviado=@IdDocumentoEnviado,FechaEnvio=@FechaEnvio,
    Estado=CASE WHEN @PrimeraRespuesta IS NULL THEN 'Enviada' ELSE 'Respondida' END,
    FechaRespuesta=CASE WHEN @PrimeraRespuesta IS NULL THEN FechaRespuesta ELSE COALESCE(FechaRespuesta,@PrimeraRespuesta) END
   WHERE IdSolicitudCotizacionProveedor=@IdSolicitudCotizacionProveedor;
  IF @TranInicial=0 COMMIT;
 END TRY BEGIN CATCH
  IF XACT_STATE()<>0 AND @TranInicial=0 ROLLBACK; ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION RegistrarEnvio;
  THROW;
 END CATCH;
END;

GO
