
CREATE   PROCEDURE dbo.usp_PresentacionProducto_CambiarActivo
 @IdPresentacionProducto int,@Activo bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @TranInicial int=@@TRANCOUNT;
 IF @TranInicial=0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION OperacionCatalogo;
 BEGIN TRY
IF @Activo IS NULL THROW 52000,N'Activo es obligatorio.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.PresentacionesProducto WITH(UPDLOCK,HOLDLOCK) WHERE IdPresentacionProducto=@IdPresentacionProducto) THROW 52004,N'Presentación no existe.',1;
-- Reactivar exige que el producto y la unidad sigan activos.
IF @Activo=1 AND EXISTS(SELECT 1 FROM dbo.PresentacionesProducto pp JOIN dbo.Productos p ON p.IdProducto=pp.IdProducto JOIN dbo.UnidadesMedida u ON u.IdUnidadMedida=pp.IdUnidadMedida
 WHERE pp.IdPresentacionProducto=@IdPresentacionProducto AND (p.Activo=0 OR u.Activo=0)) THROW 52010,N'Active primero el producto y la unidad de la presentación.',1;
UPDATE dbo.PresentacionesProducto SET Activo=@Activo,FechaModificacion=SYSUTCDATETIME() WHERE IdPresentacionProducto=@IdPresentacionProducto; SELECT @IdPresentacionProducto AS IdPresentacionProducto;
  IF @TranInicial=0 COMMIT;
 END TRY BEGIN CATCH
  IF XACT_STATE()<>0 AND @TranInicial=0 ROLLBACK;
  ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION OperacionCatalogo;
  THROW;
 END CATCH;
END;

GO
