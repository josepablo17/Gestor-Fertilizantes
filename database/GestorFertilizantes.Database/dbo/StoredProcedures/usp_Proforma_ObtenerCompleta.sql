
CREATE   PROCEDURE dbo.usp_Proforma_ObtenerCompleta
 @IdProformaProveedor int
AS
BEGIN
 SET NOCOUNT ON;

 EXEC dbo.usp_Proforma_ObtenerPorId @IdProformaProveedor;
 EXEC dbo.usp_ProformaDetalle_ListarPorProforma @IdProformaProveedor;
 EXEC dbo.usp_Proforma_HistorialCambios @IdProformaProveedor;
END;

GO
