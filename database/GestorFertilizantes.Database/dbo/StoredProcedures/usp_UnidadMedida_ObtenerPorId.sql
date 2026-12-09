
CREATE   PROCEDURE dbo.usp_UnidadMedida_ObtenerPorId
 @IdUnidadMedida int
AS
BEGIN
 SET NOCOUNT ON;
IF NOT EXISTS(SELECT 1 FROM dbo.UnidadesMedida WHERE IdUnidadMedida=@IdUnidadMedida) THROW 52004,N'Unidad no existe.',1; SELECT IdUnidadMedida,Codigo,Nombre,TipoBase,FactorConversion,EsUnidadBase,Activo FROM dbo.UnidadesMedida WHERE IdUnidadMedida=@IdUnidadMedida;
END;

GO
