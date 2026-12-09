
/* Convierte el texto de un buscador en literal para LIKE: %, _ y [ dejan de ser comodines. */
CREATE   FUNCTION dbo.ufn_EscaparLike(@Texto nvarchar(1000)) RETURNS nvarchar(4000)
WITH SCHEMABINDING AS
BEGIN
 RETURN REPLACE(REPLACE(REPLACE(@Texto,N'[',N'[[]'),N'%',N'[%]'),N'_',N'[_]');
END;

GO
