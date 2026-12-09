
CREATE   PROCEDURE dbo.usp_UnidadMedida_CambiarActivo
 @IdUnidadMedida int,@Activo bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @TranInicial int=@@TRANCOUNT;
 IF @TranInicial=0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION OperacionCatalogo;
 BEGIN TRY
IF @Activo IS NULL THROW 52000,N'Activo es obligatorio.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.UnidadesMedida WITH(UPDLOCK,HOLDLOCK) WHERE IdUnidadMedida=@IdUnidadMedida) THROW 52004,N'Unidad no existe.',1;
IF @Activo=0 AND EXISTS(SELECT 1 FROM dbo.UnidadesMedida WHERE IdUnidadMedida=@IdUnidadMedida AND EsUnidadBase=1) THROW 52010,N'No se desactiva una unidad base.',1;
IF @Activo=0 AND EXISTS(SELECT 1 FROM dbo.PresentacionesProducto WHERE IdUnidadMedida=@IdUnidadMedida AND Activo=1) THROW 52010,N'Hay presentaciones activas que utilizan la unidad.',1;
UPDATE dbo.UnidadesMedida SET Activo=@Activo WHERE IdUnidadMedida=@IdUnidadMedida; SELECT @IdUnidadMedida AS IdUnidadMedida;
  IF @TranInicial=0 COMMIT;
 END TRY BEGIN CATCH
  IF XACT_STATE()<>0 AND @TranInicial=0 ROLLBACK;
  ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION OperacionCatalogo;
  THROW;
 END CATCH;
END;

GO
