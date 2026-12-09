
CREATE   PROCEDURE dbo.usp_UnidadMedida_Listar
 @SoloActivos bit=0
AS
BEGIN
 SET NOCOUNT ON;
SELECT IdUnidadMedida,Codigo,Nombre,TipoBase,FactorConversion,EsUnidadBase,Activo FROM dbo.UnidadesMedida WHERE @SoloActivos=0 OR Activo=1 ORDER BY TipoBase,Codigo;
END;

GO
