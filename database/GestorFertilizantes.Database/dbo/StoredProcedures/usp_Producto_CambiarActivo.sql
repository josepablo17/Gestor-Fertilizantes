
CREATE   PROCEDURE dbo.usp_Producto_CambiarActivo
 @IdProducto int,@Activo bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @TranInicial int=@@TRANCOUNT;
 IF @TranInicial=0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION OperacionCatalogo;
 BEGIN TRY
IF @Activo IS NULL THROW 52000,N'Activo es obligatorio.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.Productos WITH(UPDLOCK,HOLDLOCK) WHERE IdProducto=@IdProducto) THROW 52004,N'Producto no existe.',1;
-- Reactivar exige que su agrupacion y su marca sigan disponibles.
IF @Activo=1 AND EXISTS(SELECT 1 FROM dbo.Productos p JOIN dbo.ProductosBase b ON b.IdProductoBase=p.IdProductoBase LEFT JOIN dbo.Marcas m ON m.IdMarca=p.IdMarca
 WHERE p.IdProducto=@IdProducto AND (b.Activo=0 OR m.Activo=0)) THROW 52010,N'Active primero el producto base y la marca del producto.',1;
UPDATE dbo.Productos SET Activo=@Activo,FechaModificacion=SYSUTCDATETIME() WHERE IdProducto=@IdProducto; SELECT @IdProducto AS IdProducto;
  IF @TranInicial=0 COMMIT;
 END TRY BEGIN CATCH
  IF XACT_STATE()<>0 AND @TranInicial=0 ROLLBACK;
  ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION OperacionCatalogo;
  THROW;
 END CATCH;
END;

GO
