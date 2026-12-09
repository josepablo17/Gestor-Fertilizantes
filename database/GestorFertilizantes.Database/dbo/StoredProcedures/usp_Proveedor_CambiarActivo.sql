
CREATE   PROCEDURE dbo.usp_Proveedor_CambiarActivo
 @IdProveedor int,@Activo bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @TranInicial int=@@TRANCOUNT;
 IF @TranInicial=0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION OperacionCatalogo;
 BEGIN TRY
IF @Activo IS NULL THROW 52000,N'Activo es obligatorio.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.Proveedores WITH(UPDLOCK,HOLDLOCK) WHERE IdProveedor=@IdProveedor) THROW 52004,N'Proveedor no existe.',1;
UPDATE dbo.Proveedores SET Activo=@Activo,FechaModificacion=SYSUTCDATETIME() WHERE IdProveedor=@IdProveedor; SELECT @IdProveedor AS IdProveedor;
  IF @TranInicial=0 COMMIT;
 END TRY BEGIN CATCH
  IF XACT_STATE()<>0 AND @TranInicial=0 ROLLBACK;
  ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION OperacionCatalogo;
  THROW;
 END CATCH;
END;

GO
