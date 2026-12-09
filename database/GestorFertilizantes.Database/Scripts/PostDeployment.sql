-- Solo datos tecnicos imprescindibles. Nunca importar catalogos del equipo original.
-- No actualizar unidades existentes: una conversion usada en historia es inmutable.
DECLARE @Unidades table(Codigo nvarchar(20),Nombre nvarchar(50),TipoBase nvarchar(20),FactorConversion decimal(18,6),EsUnidadBase bit);
INSERT @Unidades VALUES
 (N'KG',N'Kilogramo',N'PESO',1,1),
 (N'G',N'Gramo',N'PESO',0.001,0),
 (N'L',N'Litro',N'VOLUMEN',1,1),
 (N'ML',N'Mililitro',N'VOLUMEN',0.001,0),
 (N'UND',N'Unidad',N'UNIDAD',1,1);
IF EXISTS(SELECT 1 FROM @Unidades s JOIN dbo.UnidadesMedida u ON u.Codigo=s.Codigo
 WHERE u.TipoBase<>s.TipoBase OR u.FactorConversion<>s.FactorConversion OR u.EsUnidadBase<>s.EsUnidadBase)
 THROW 52010,N'Una unidad tecnica existente difiere del modelo. Revisar antes de desplegar; no se reinterpretan datos historicos.',1;
INSERT dbo.UnidadesMedida(Codigo,Nombre,TipoBase,FactorConversion,EsUnidadBase)
SELECT s.Codigo,s.Nombre,s.TipoBase,s.FactorConversion,s.EsUnidadBase FROM @Unidades s
WHERE NOT EXISTS(SELECT 1 FROM dbo.UnidadesMedida u WITH(UPDLOCK,HOLDLOCK) WHERE u.Codigo=s.Codigo);

-- Retirar solo los procedimientos de los modulos reemplazados, tambien en instalaciones existentes.
DROP PROCEDURE IF EXISTS dbo.SP_ComparadorProveedor_ObtenerComparativa;
DROP PROCEDURE IF EXISTS dbo.SP_ComparadorProveedor_ObtenerDetalleHistoricoProveedor;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_AlertasPorProducto;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_EvaluarCompra;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_HistorialPreciosPorProducto;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_ResumenInteligentePrecios;

-- Convención de nombres (usp_<Entidad>_<Accion>, ufn_): retirar los nombres anteriores y los
-- procedimientos del flujo viejo de compra automática, también en instalaciones existentes.
DROP PROCEDURE IF EXISTS dbo.SP_CompraAutomatica_BuscarEquivalencia;
DROP PROCEDURE IF EXISTS dbo.SP_CompraAutomatica_BuscarPresentacion;
DROP PROCEDURE IF EXISTS dbo.SP_CompraAutomatica_BuscarProducto;
DROP PROCEDURE IF EXISTS dbo.SP_CompraAutomatica_BuscarProveedor;
DROP PROCEDURE IF EXISTS dbo.SP_CompraAutomatica_InsertarCompraDesdeProforma;
DROP PROCEDURE IF EXISTS dbo.SP_CompraAutomatica_InsertarEquivalencia;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_Actualizar;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_HistorialPorProducto;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_Listar;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_ObtenerPorId;
DROP PROCEDURE IF EXISTS dbo.SP_Compra_UltimoPrecio;
DROP PROCEDURE IF EXISTS dbo.SP_PresentacionesProducto_Actualizar;
DROP PROCEDURE IF EXISTS dbo.SP_PresentacionesProducto_Desactivar;
DROP PROCEDURE IF EXISTS dbo.SP_PresentacionesProducto_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_PresentacionesProducto_Listar;
DROP PROCEDURE IF EXISTS dbo.SP_PresentacionesProducto_ObtenerPorId;
DROP PROCEDURE IF EXISTS dbo.SP_Producto_Actualizar;
DROP PROCEDURE IF EXISTS dbo.SP_Producto_Desactivar;
DROP PROCEDURE IF EXISTS dbo.SP_Producto_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_Producto_Listar;
DROP PROCEDURE IF EXISTS dbo.SP_Producto_ObtenerPorId;
DROP PROCEDURE IF EXISTS dbo.SP_Productos_ListarParaDropdown;
DROP PROCEDURE IF EXISTS dbo.SP_ProformaProveedorDetalle_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_ProformaProveedorDetalle_ListarPorProforma;
DROP PROCEDURE IF EXISTS dbo.SP_ProformaProveedor_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_ProformaProveedor_Listar;
DROP PROCEDURE IF EXISTS dbo.SP_ProformaProveedor_ObtenerPorId;
DROP PROCEDURE IF EXISTS dbo.SP_Proveedor_Actualizar;
DROP PROCEDURE IF EXISTS dbo.SP_Proveedor_Desactivar;
DROP PROCEDURE IF EXISTS dbo.SP_Proveedor_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_Proveedor_Listar;
DROP PROCEDURE IF EXISTS dbo.SP_Proveedor_ObtenerPorId;
DROP PROCEDURE IF EXISTS dbo.SP_UnidadMedida_Actualizar;
DROP PROCEDURE IF EXISTS dbo.SP_UnidadMedida_Desactivar;
DROP PROCEDURE IF EXISTS dbo.SP_UnidadMedida_Insertar;
DROP PROCEDURE IF EXISTS dbo.SP_UnidadMedida_Listar;
DROP PROCEDURE IF EXISTS dbo.SP_UnidadMedida_ObtenerPorId;
DROP PROCEDURE IF EXISTS dbo.SP_UnidadesMedida_ListarParaDropdown;
DROP PROCEDURE IF EXISTS dbo.usp_Cotizaciones_CompararSolicitud;
DROP FUNCTION IF EXISTS dbo.fn_Compra_UltimoPrecio;
DROP PROCEDURE IF EXISTS dbo.usp_Compra_Listar;
DROP PROCEDURE IF EXISTS dbo.usp_Compra_HistorialPorProducto;
DROP PROCEDURE IF EXISTS dbo.usp_Equivalencia_Actualizar;
DROP PROCEDURE IF EXISTS dbo.usp_Equivalencia_CambiarActivo;
DROP PROCEDURE IF EXISTS dbo.usp_Equivalencia_Listar;
DROP PROCEDURE IF EXISTS dbo.usp_Proveedor_Desactivar;
DROP PROCEDURE IF EXISTS dbo.usp_Producto_Desactivar;
DROP PROCEDURE IF EXISTS dbo.usp_PresentacionProducto_Desactivar;
DROP PROCEDURE IF EXISTS dbo.usp_UnidadMedida_Desactivar;
DROP PROCEDURE IF EXISTS dbo.usp_Producto_BuscarCandidatos;
DROP FUNCTION IF EXISTS dbo.ufn_NormalizarTextoCatalogo;
-- Procedimientos internos: solo los llama otro procedimiento (encadenamiento de propiedad).
-- Las instalaciones anteriores conservaban el GRANT, porque el despliegue no retira permisos.
REVOKE EXECUTE ON OBJECT::dbo.usp_Compra_Insertar FROM rol_gestor_api;
REVOKE EXECUTE ON OBJECT::dbo.usp_Compra_Actualizar FROM rol_gestor_api;
REVOKE EXECUTE ON OBJECT::dbo.usp_Presupuesto_AjustarPartida FROM rol_gestor_api;
REVOKE EXECUTE ON OBJECT::dbo.usp_ProformaDetalle_ListarPorProforma FROM rol_gestor_api;
REVOKE EXECUTE ON OBJECT::dbo.usp_Proforma_HistorialCambios FROM rol_gestor_api;
REVOKE EXECUTE ON OBJECT::dbo.usp_Proforma_ObtenerPorId FROM rol_gestor_api;
-- Tabla de la compra automática retirada: se borra solo si no tiene datos.
-- Va en SQL dinámico: en una base nueva la tabla no existe y el lote no compilaría.
IF OBJECT_ID(N'dbo.CompraAutomaticaEquivalencias',N'U') IS NOT NULL
    EXEC sys.sp_executesql N'IF NOT EXISTS(SELECT 1 FROM dbo.CompraAutomaticaEquivalencias) DROP TABLE dbo.CompraAutomaticaEquivalencias;';

-- Cada compra histórica conserva su IdCompra y sus referencias presupuestarias.
-- No se agrupan documentos antiguos por coincidencias de proveedor y fecha.
INSERT dbo.ComprasCabecera(IdProveedor,FechaCompra,Moneda,Observaciones,IdCompraMigrada)
SELECT c.IdProveedor,c.FechaCompra,c.Moneda,c.Observaciones,c.IdCompra
FROM dbo.Compras c WHERE c.IdCompraCabecera IS NULL
AND NOT EXISTS(SELECT 1 FROM dbo.ComprasCabecera h WHERE h.IdCompraMigrada=c.IdCompra);
UPDATE c SET IdCompraCabecera=h.IdCompraCabecera,NumeroLinea=1
FROM dbo.Compras c JOIN dbo.ComprasCabecera h ON h.IdCompraMigrada=c.IdCompra
WHERE c.IdCompraCabecera IS NULL;
