
CREATE   PROCEDURE dbo.usp_Proveedor_Listar
 @SoloActivos bit=0,@Buscar nvarchar(150)=NULL
AS
BEGIN
 SET NOCOUNT ON;
SELECT IdProveedor,Nombre,Contacto,Telefono,Correo,Direccion,Provincia,Canton,Distrito,FuenteExterna,IdExterno,TipoIdentificacion,IdentificacionFiscal,PaisIdentificacion,EsProveedorAutorizado,FechaUltimaSincronizacion,Activo,FechaCreacion,FechaModificacion FROM dbo.Proveedores WHERE (@SoloActivos=0 OR Activo=1) AND (@Buscar IS NULL OR Nombre LIKE N'%'+dbo.ufn_EscaparLike(@Buscar)+N'%') ORDER BY Nombre,IdProveedor;
END;

GO
