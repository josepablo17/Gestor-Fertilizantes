# Contrato de integración del backend

El backend debe llamar a los procedimientos con parámetros tipados y `CommandType.StoredProcedure`. Usar `decimal` en C# para cantidades e importes; `long` para solicitudes, documentos, importaciones y compras; `int` para productos y proformas. No usar `double`, no convertir unidades mediante eliminación de dígitos y no interpretar un dato ausente como cero.

## Secuencia de trabajo

1. Cargar los catálogos y seleccionar productos comerciales y sus presentaciones. Un producto comercial pertenece a un producto base y opcionalmente a una marca por ID. La etiqueta de marca en `Productos.Marca` se mantiene como compatibilidad mediante los triggers.
2. Llamar a `usp_Solicitud_GuardarBorrador`, con `@IdSolicitudCotizacion = NULL` para crear o con su ID para reemplazar el borrador. Omitir `@NumeroSolicitud` para generar `SOL-000001` mediante `SecNumeroSolicitud`. El parámetro de número se conserva para llamadas SQL existentes. Editar mantiene el número original. La solicitud captura desde el catálogo nombre, marca, presentación, unidad, factor y contenido. Los proveedores se pasan como un arreglo JSON de IDs enteros.
3. Llamar a `usp_Solicitud_Emitir`. La emisión congela la identidad de los renglones. Generar el PDF con esos IDs y el número/versión de solicitud. El procedimiento no genera archivos.
4. Guardar el PDF generado sin sobrescribir otros archivos; calcular el SHA-256 y ejecutar `usp_Documento_Registrar` con origen `Generado` y `usp_Solicitud_AsignarDocumento` en la misma transacción SQL. El destinatario sigue en `PendienteEnvio`, con `FechaEnvio = NULL`. Después de compartir el PDF, registrar la evidencia por destinatario con `usp_Solicitud_RegistrarEnvio`.
5. Al recibir un PDF, almacenarlo como un nuevo documento con origen `Recibido`. Si se ejecuta el lector determinista, guardar su salida intacta en `usp_Importacion_Registrar`, incluyendo versión del lector, método, advertencias y resultado. El método `Manual` también está disponible; una respuesta puede tener documento sin importación.
6. Llamar a `usp_Proforma_GuardarBorrador` con el destinatario de la solicitud, documento, importación opcional, cabecera y líneas. La cabecera y todas sus líneas se guardan juntas. Devuelve el ID mediante parámetro `OUTPUT`. Siempre empieza como borrador con revisión pendiente. No crea compras.
7. Mostrar el documento y los datos extraídos al usuario. `usp_Proforma_ActualizarCabecera` conserva la conciliación en cambios informativos y vuelve a comprobar los importes modificados con tolerancia 0.01. Requiere motivo al corregir importes o moneda ya conciliados. La captura inicial registra su acción automáticamente. `usp_Proforma_ActualizarLinea` y `usp_Proforma_AgregarLinea` requieren motivo y reinician la conciliación. La actualización de una línea reinicia su revisión. Las modificaciones conservan antes/después, documento y extracción originales.
8. Confirmar cada renglón con `usp_Proforma_RevisarLinea`, que registra una revisión aunque se omita el motivo y conserva la conciliación. Conciliar la cabecera con `usp_Proforma_Conciliar` y finalizar con `usp_Proforma_Validar`. El motivo es opcional para `Conciliada`, que verifica la igualdad de la cabecera y registra la comprobación. `ConDiferencias` requiere una justificación. La base rechaza validaciones incompletas o vínculos cruzados.
9. Comparar con `usp_Cotizacion_CompararSolicitud`, indicando moneda, base del importe de línea y fecha para comprobar vencimiento.
10. Para corregir una respuesta finalizada, usar `usp_Proforma_CrearRevision` o guardar una nueva respuesta con su documento correspondiente. La primera opción clona la interpretación para corregirla sobre la misma evidencia. Ambas crean otra versión pendiente y conservan la anterior. Hasta validar la nueva, la última versión validada sigue disponible para comparar.

Un borrador de solicitud se guarda por reemplazo completo: los IDs de sus líneas y destinatarios pueden cambiar hasta emitir. Tras emitir, usar `usp_Solicitud_CrearRevision` para una nueva versión; no regenerar el PDF de una solicitud existente alterando sus datos.

## Presupuestos y compromisos

Las compras con varios productos usan `ComprasCabecera` y mantienen `Compras.IdCompra` como identificador del renglón para los movimientos de presupuesto y el historial. `usp_Compra_RegistrarDocumento` guarda cabecera, renglones e imputaciones en una transacción y reconoce reintentos mediante `@IdOperacion`. `usp_Compra_ListarDocumentos` devuelve total de registros y página; `usp_Compra_ObtenerDocumento` devuelve cabecera y renglones. La edición de cabecera y renglón exige `@Version`. Ver [flujo de compras](../../docs/Compras-con-varios-productos.md).

Un presupuesto tiene período inclusivo, moneda CRC o USD y una finca opcional. Una finca nula indica alcance general. Cada partida corresponde a un rubro y su saldo disponible es el aprobado menos el compromiso pendiente y el importe ejecutado.

| Operación | Contrato SQL |
| --- | --- |
| Preparar catálogos | `usp_Finca_Guardar`, `usp_RubroPresupuesto_Guardar` y `usp_Presupuesto_ListarCatalogos`. |
| Crear y aprobar | `usp_Presupuesto_Crear` recibe partidas `[{"idRubroPresupuesto":1,"monto":"1000000"}]` y devuelve el ID de borrador por parámetro `OUTPUT`. `usp_Presupuesto_Aprobar` registra los importes iniciales y evita períodos solapados para la misma finca o alcance general, moneda y rubro. |
| Editar borrador | `usp_Presupuesto_EditarBorrador` reemplaza los datos y partidas de un borrador, conserva los IDs de las partidas cuyos rubros continúan y exige la `Version` devuelta por la consulta. Registra la operación `EditarBorrador` con un motivo automático. No genera movimientos de fondos. |
| Establecer nuevo monto | `usp_Presupuesto_EstablecerMonto` recibe `@NuevoMonto` y `@MontoAprobadoEsperado`, calcula la diferencia bajo el bloqueo presupuestario y registra el ajuste mediante el procedimiento existente. Rechaza una pantalla desactualizada y una reducción que consuma fondos comprometidos o ejecutados. |
| Ajustar y cerrar | `usp_Presupuesto_AjustarPartida` aumenta o reduce el importe aprobado. `usp_Presupuesto_Cerrar` requiere que el compromiso pendiente sea cero. |
| Reservar | `usp_Compromiso_Registrar` acepta una distribución con `idPartidaPresupuesto` y `monto`. Si se indica una solicitud, cada renglón lleva también `idProformaProveedorDetalle` de una oferta vigente y revisada de esa solicitud. El monto incluye los ajustes comerciales que correspondan al pedido. |
| Ejecutar | `usp_Presupuesto_ImputarCompra` recibe el ID de una compra real y una distribución con `idPartidaPresupuesto`, `monto` y `idCompromisoDetalle` opcional. Cada partida puede figurar una vez. La suma debe coincidir con el importe total de la compra. Una compra que excede el saldo requiere `@MotivoExceso`. |
| Liberar y corregir | `usp_Compromiso_Finalizar` libera el remanente. Con compras ejecutadas se usa `Cerrado`. `usp_Presupuesto_RevertirCompra` deja una contrapartida y devuelve la reserva consumida cuando el compromiso sigue abierto. |
| Consultar | `usp_Presupuesto_Listar` devuelve saldos por presupuesto. `usp_Presupuesto_Consultar` devuelve, en orden, cabecera, partidas con saldo, movimientos y compromisos. `usp_Presupuesto_OpcionesImputacion` devuelve primero las partidas aprobadas por fecha y moneda y luego los detalles de compromisos compatibles con la compra. `usp_Presupuesto_ConsultarCompra` devuelve las imputaciones activas de la compra. |
| Crear compra con imputación | `usp_Compra_Insertar` acepta `@DistribucionPresupuestoJson`, `@IdOperacionPresupuesto`, `@MotivoPresupuesto` y `@MotivoExcesoPresupuesto` opcionales. Cuando se suministra la distribución, la compra y el gasto quedan en una transacción. |

Cada operación presupuestaria recibe un GUID y un motivo. Repetir un GUID produce el error 52009. La escritura es transaccional y el saldo se comprueba dentro del bloqueo presupuestario. Las fechas y monedas deben coincidir con el presupuesto. Los importes JSON aceptan hasta cuatro decimales significativos con punto decimal. El historial registra la cuenta SQL que ejecutó la operación.

El backend podrá registrar una compra e imputarla dentro de una sola transacción. Para corregir el importe, fecha, proveedor o producto de una compra ya imputada, primero debe revertir su distribución.

La cabecera consultada de presupuesto incluye `Version`: es la última operación de edición, o la operación de creación cuando aún no se ha editado. El formulario de edición de borrador no pide otro motivo al usuario; el motivo se registra automáticamente. En un presupuesto aprobado, la interfaz solicita el nuevo total de la partida y muestra la diferencia y el disponible resultante. El monto inicial queda como referencia. La operación de cambio de monto continúa requiriendo motivo. Ver [edición y saldos](../../docs/Edicion-y-saldos-de-presupuestos.md).

## JSON de solicitud

Los nombres distinguen mayúsculas y minúsculas. Sustituir los IDs del ejemplo por IDs relacionados del catálogo real. `cantidadEmpaques` es número de sacos/bidones/etc., **no** su contenido en kg/litros.

```json
[
  {
    "numeroLinea": 1,
    "idProducto": 1,
    "idPresentacionProducto": 1,
    "cantidadEmpaques": 48,
    "permiteAlternativas": true,
    "observaciones": "Cotizar esta presentacion o indicar alternativa"
  }
]
```

Proveedores: `[1, 2]`. `DatosClienteOriginalJson` es un objeto con, al menos para emitir, `nombre`. No confundir al cliente con el proveedor emisor de la proforma.

## JSON de respuesta

Ejemplo de cabecera; los importes y datos son ilustrativos, no una transcripción de la proforma real del usuario:

```json
{
  "numeroProforma": "PROV-0001",
  "fechaProforma": "2026-10-16",
  "fechaVencimiento": "2026-10-24",
  "moneda": "CRC",
  "subtotal": 200,
  "descuento": 20,
  "iva": 10,
  "otrosCargos": 5,
  "total": 195,
  "datosProveedorOriginal": { "nombre": "Proveedor del PDF" },
  "datosClienteOriginal": { "nombre": "Cliente del PDF" },
  "condicionesPago": "Efectivo o transferencia"
}
```

Campos adicionales admitidos: `diasCredito`, `tipoDocumento`, `nombreProveedorPdf`, `nombreNegocio`, `razonSocial`, `cedula`, `telefono`, `vendedor`, `condicionesEntrega`, `observaciones`.

Ejemplo de renglón, con IDs ilustrativos. Las copias de unidad, contenido y factor deben corresponder a la presentación seleccionada; no se permite inventarlas para hacer que los números cuadren.

```json
[
  {
    "idSolicitudDetalle": 101,
    "numeroLinea": 1,
    "codigo": "001-1728",
    "descripcion": "Producto como aparece en el documento",
    "idProducto": 1,
    "idPresentacionProducto": 1,
    "cantidadEmpaques": 2,
    "precioUnitario": 100,
    "descuentoPorcentaje": 0,
    "totalLinea": 200,
    "tipoOferta": "Solicitada",
    "estadoOferta": "Cotizada",
    "nombreProductoOriginal": "Nombre revisado",
    "marcaOriginal": "Marca del producto",
    "presentacionOriginal": "Saco 25 kg",
    "contenidoEmpaqueOriginal": 25,
    "idUnidadMedidaOriginal": 1,
    "codigoUnidadOriginal": "KG",
    "tipoBaseOriginal": "PESO",
    "factorConversionOriginal": 1,
    "contenidoNormalizadoOriginal": 25,
    "baseTotalLinea": "Bruto"
  }
]
```

Campos adicionales de línea: `descuentoMonto`, `impuestoMonto`, `motivoAlternativa`, `observacion`. Se conservan códigos alfanuméricos de longitud variable. El texto literal extraído sin corregir permanece en `ImportacionesDocumento`.

`ActualizarLinea` y `ActualizarCabecera` reciben **objetos completos**, no parches: los campos omitidos quedan nulos o toman los valores predeterminados documentados en SQL. `AgregarLinea` recibe un objeto, no un arreglo. El guardado inicial recibe un arreglo. Las propiedades desconocidas/duplicadas, textos JSON demasiado largos y decimales JSON que perderían precisión se rechazan. Para parámetros SQL escalares, validar longitudes y escala en la API antes de enviarlos, porque SQL Server puede convertir el valor al tipo del parámetro antes de entrar al procedimiento.

Tipos de oferta: `Solicitada`, `Alternativa`, `Adicional`. Las adicionales no apuntan a un renglón solicitado. Las alternativas necesitan motivo al revisarse y que la solicitud las permita.

Estados de oferta: `Cotizada`, `NoDisponible`, `SinCotizar`. En los dos últimos, precio, total, descuento por monto e impuesto por monto deben permanecer nulos; no llenar con ceros para simular una oferta. La revisión sigue siendo necesaria aunque el proveedor no cotice el renglón.

## Qué significa la comparación

Parámetros obligatorios: solicitud, moneda de tres letras mayúsculas, `BaseTotalLinea` y fecha de referencia. Bases admitidas:

- `Bruto`: total de línea antes de descuentos e impuestos de línea.
- `NetoSinImpuestos`: total de línea después de descuentos, antes de impuestos.
- `ConImpuestos`: total de línea con los impuestos de línea incluidos.

La base se declara después de revisar el documento. `SinDefinir` sirve durante la carga y bloquea la validación de una línea cotizada. No se infiere la base a partir del nombre de una columna del PDF.

Se usa el total de la línea, no el precio unitario aislado: un precio unitario bruto puede diferir del precio efectivo de esa línea. El denominador incluye la cantidad de empaques y el contenido normalizado de cada uno. KG y G se normalizan a peso; L y ML, a volumen. No se convierte entre peso, volumen y unidad.

El procedimiento selecciona la última respuesta **validada** de cada destinatario. Conserva los proveedores sin respuesta y renglones no cotizados. No pretende reconstruir qué versiones existían en una fecha histórica: `FechaReferencia` se usa para comprobar vencimiento.

Un producto distinto solo participa como equivalente si pertenece al mismo producto base y ese grupo tiene `ComparabilidadRevisada = 1`. No basta compartir una fórmula en el texto. Esta revisión es una decisión comercial del catálogo; modificarla puede cambiar comparaciones posteriores sin modificar las copias del documento histórico.

`EsMenorPrecioUnitario` considera las ofertas comparables e incluye las vencidas o parciales, cuyas condiciones se muestran. `EsMenorPrecioConCoberturaYVigencia` exige además cantidad suficiente y vencimiento conocido no anterior a la fecha de referencia. Los empates se mantienen; ninguna bandera constituye por sí sola una recomendación de compra completa.

Descuento global, IVA y otros cargos se muestran al nivel del documento. El backend debe presentarlos una sola vez por cotización, aunque se repitan como contexto en filas del comparador. No sumarlos por renglón. Tampoco volver a sumar automáticamente el IVA del documento sobre líneas declaradas con impuestos.

La conciliación comprueba exclusivamente `Total = Subtotal - Descuento + IVA + OtrosCargos` con tolerancia explícita de 0 a 1 unidad monetaria, predeterminada 0.01. Permite `ConDiferencias` si se explica el motivo. No reconcilia automáticamente suma de líneas, descuentos globales, bases imponibles o transporte. El usuario debe revisar esa correspondencia contra el PDF; aún no existe una política para asignar los ajustes globales.

## Resultados, transacciones y errores

- `usp_Solicitud_ObtenerPorId`: tres resultados ordenados: cabecera, renglones, destinatarios.
- `usp_Proforma_ObtenerCompleta`: tres resultados ordenados: cabecera con contexto/documento, renglones, historial de cambios. Usar `QueryMultipleAsync` de Dapper.
- Guardados/revisiones de solicitudes y proformas y registro de documentos/importaciones usan parámetros `OUTPUT` para sus IDs. Los CRUD tradicionales de catálogo devuelven una fila con el ID. Compras conserva IDs `bigint`.
- Los listados paginados (`usp_Solicitud_Listar`, `usp_Proforma_Listar`, `usp_Compra_ListarDocumentos`) devuelven dos resultados: primero `TotalRegistros` y después la página. Así el total es correcto aunque la página pedida quede fuera de rango.
- Los buscadores tratan `%`, `_` y `[` como texto, mediante `dbo.ufn_EscaparLike`.
- Respetar la transacción del llamador: las escrituras compuestas usan transacción propia o un savepoint. Con `XACT_ABORT`, algunos errores invalidan la transacción externa; el backend debe revertirla en ese caso. Reintentar una operación completa deliberadamente, sin asumir idempotencia general.
- `52000`: entrada inválida; `52004`: no encontrado; `52009`: conflicto o ambigüedad que requiere selección; `52010`: estado/operación no permitida. Algunos contratos núcleo conservan `51201–51206`; los triggers de integridad usan `511xx`; `547` indica restricciones y `2601/2627`, unicidad. Mapear por número y contexto, sin devolver detalles SQL internos al usuario.
- No hay control optimista con `rowversion` ni token general de idempotencia. Para este primer despliegue local se usan transacciones, bloqueos y restricciones; no se declara probado un escenario multiusuario bajo carga.

## Cambios incompatibles respecto a la API anterior

- Productos: `IdProductoBase` obligatorio, `IdMarca` opcional; `CodigoInterno` opcional al crear.
- Proveedores: datos fiscales tipados y una única identidad externa/fiscal según las restricciones.
- Presentaciones: contenido positivo y normalización calculada en SQL. Unidades y contenido usados en historia no se reinterpretan.
- Los análisis históricos de compras siguen siendo independientes del comparador de cotizaciones. Las funciones de comparación de importes requieren moneda explícita. Varias columnas devueltas cambiaron; generar DTOs desde los contratos actuales, no asumir compatibilidad por conservar el nombre del SP.

## Firmas de los procedimientos

La fuente de verdad son los archivos `.sql` de `database/GestorFertilizantes.Database/dbo/StoredProcedures`. Antes había aquí un volcado manual de firmas (`contratos.json`); se retiró porque nadie lo regeneraba y se desfasaba. La suite comprueba que la base desplegada coincide con el proyecto (cero diferencias de esquema), y el contrato HTTP se fija con `tests/GestorFertilizantes.Backend.Tests/Contratos/openapi-v1.json`.
