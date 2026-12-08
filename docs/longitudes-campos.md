# Longitudes de campos

Cada concepto tiene **una sola longitud**, y esa misma longitud se aplica en las cuatro capas:

1. la columna de la tabla,
2. el parámetro del procedimiento almacenado (o el `OPENJSON ... WITH`),
3. el `[StringLength]` del DTO de entrada,
4. el `maxLength` del formulario de React.

Si una capa acepta más que la siguiente, el usuario escribe un texto que después falla en el servidor. Si un parámetro SQL es más corto que su columna, SQL Server **recorta el valor sin avisar**, que es el peor de los casos. Por eso, al agregar un campo, se toma la longitud de esta tabla y se repite en las cuatro capas.

| Concepto | Longitud | Dónde se usa |
| --- | --- | --- |
| Moneda | `CRC` o `USD` | Compras, presupuestos, compromisos, respuestas y comparación |
| Nombre | 150 | Proveedores, productos, productos base, marcas, fincas, rubros, presupuestos, datos del cliente |
| Nombre de unidad de medida | 50 | Unidades de medida |
| Identificación (cédula) | 50 | Proveedor, cédula de la proforma, datos del cliente y del proveedor en la solicitud y la respuesta |
| Teléfono | 50 | Proveedor, proforma y datos del cliente |
| Correo | 150 | Proveedor y datos del cliente |
| Dirección | 250 | Proveedor y datos del cliente |
| Motivo o justificación | 1000 | Operaciones de presupuesto, exceso de imputación, cambios y conciliación de respuestas |
| Observaciones de cabecera | 2000 | Solicitud y respuesta |
| Observaciones de línea | 1000 | Línea de solicitud, destinatario y línea de respuesta |
| Observaciones de compra | 500 | Cabecera y renglón de compra |
| Búsqueda | 150 | Buscadores de catálogos y de compras |
| Búsqueda de solicitudes | 50 | Se busca por `NumeroSolicitud`, que mide 50 |

## Diferencias intencionales

- **Descripción:** 150 en presentación, 250 en producto y 500 en producto base. Son textos distintos: la presentación es una etiqueta corta y el producto base describe una familia completa.
- **Código:** 20 en unidad de medida, 30 en finca y rubro, 40 en producto base y 100 en el código que usa el proveedor en su proforma, que viene de un sistema ajeno.

## Excepción conocida

`Compras.Moneda` y `ComprasCabecera.Moneda` siguen siendo `nvarchar(10)` en la tabla, aunque solo admiten `CRC` o `USD` gracias a su restricción `CHECK`. Para cambiarlas a `char(3)` hay que reducir el tipo de una columna que ya tiene datos, y el perfil de publicación del DACPAC (`BlockOnPossibleDataLoss=True`) bloquea ese despliegue a propósito. La regla de negocio es la misma; lo único que cambia es el tipo físico.
