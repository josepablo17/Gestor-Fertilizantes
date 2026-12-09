
CREATE   PROCEDURE dbo.usp_Proveedor_ObtenerPorId
 @IdProveedor int
AS
BEGIN
 SET NOCOUNT ON;
IF NOT EXISTS(SELECT 1 FROM dbo.Proveedores WHERE IdProveedor=@IdProveedor) THROW 52004,N'Proveedor no existe.',1; SELECT IdProveedor,Nombre,Contacto,Telefono,Correo,Direccion,Provincia,Canton,Distrito,FuenteExterna,IdExterno,TipoIdentificacion,IdentificacionFiscal,PaisIdentificacion,EsProveedorAutorizado,FechaUltimaSincronizacion,Activo,FechaCreacion,FechaModificacion FROM dbo.Proveedores WHERE IdProveedor=@IdProveedor;
END;

GO
