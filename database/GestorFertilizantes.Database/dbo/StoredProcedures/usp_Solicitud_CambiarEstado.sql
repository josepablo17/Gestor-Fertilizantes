
CREATE   PROCEDURE dbo.usp_Solicitud_CambiarEstado @IdSolicitudCotizacion bigint,@Estado varchar(20) AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 IF @Estado IS NULL OR @Estado NOT IN('Cerrada','Cancelada') THROW 52000,N'Use Emitir para emitir; aqui solo cerrar o cancelar.',1;
 DECLARE @TranInicial int=@@TRANCOUNT;
 IF @TranInicial=0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION CambiarEstadoSolicitud;
 BEGIN TRY
  DECLARE @Actual varchar(20);
  SELECT @Actual=Estado FROM dbo.SolicitudesCotizacion WITH(UPDLOCK,HOLDLOCK) WHERE IdSolicitudCotizacion=@IdSolicitudCotizacion;
  IF @Actual IS NULL THROW 52004,N'Solicitud no existe.',1;
  -- Cerrar solo aplica a una solicitud emitida; cancelar, a un borrador o una emitida.
  IF (@Estado='Cerrada' AND @Actual<>'Emitida') OR (@Estado='Cancelada' AND @Actual NOT IN('Borrador','Emitida'))
   THROW 52010,N'El estado actual de la solicitud no permite ese cambio.',1;
  UPDATE dbo.SolicitudesCotizacion SET Estado=@Estado,FechaModificacion=SYSUTCDATETIME() WHERE IdSolicitudCotizacion=@IdSolicitudCotizacion;
  IF @TranInicial=0 COMMIT;
 END TRY BEGIN CATCH
  IF XACT_STATE()<>0 AND @TranInicial=0 ROLLBACK;
  ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION CambiarEstadoSolicitud;
  THROW;
 END CATCH;
END;

GO
