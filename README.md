# Gestor de fertilizantes

Sistema local para solicitudes de cotización, recepción de proformas y comparación de precios. La aplicación permite gestionar catálogos, emitir solicitudes con PDF rellenable por proveedor, revisar las respuestas recibidas y comparar ofertas validadas.

## Plataforma

SDK .NET **10.0.403**, fijado en global.json de raíz y database; API y pruebas dirigidas a net10.0. Se requieren PowerShell 7 y Docker Linux para el recorrido completo. El contexto SQL conserva su global.json porque se construye independientemente en Docker.

Instalar el SDK desde las [descargas oficiales](https://dotnet.microsoft.com/download/dotnet/10.0). Si se instala en una carpeta propia, agregarla al PATH y definir DOTNET_ROOT. Desde el repositorio, dotnet --version debe devolver 10.0.403.

## Uso local

Desde la raíz:

    ./database/scripts/Invoke-DockerDatabase.ps1 -Action Up
    ./scripts/Iniciar-Backend.ps1

Up prepara el usuario SQL limitado y la conexión del backend en appsettings.local.json. Ese archivo está excluido de Git y de publicación. La API lo carga solo en Development; ConnectionStrings__ConexionSql y los argumentos tienen prioridad. Fuera de Development se requiere configuración externa. La API valida la conexión al arrancar y rechaza configuración vacía, bases de sistema, ausencia de cifrado y usuario sa.

### Datos de demostración

Con la base y el backend levantados, carga un recorrido completo con un comando:

    node scripts/cargar-demo.mjs

Luego levanta el frontend (`npm ci` y `npm run dev` en `Control-Fertilizantes-Frontend/control-fertilizantes-app`) y abre `http://localhost:5173`. El script crea catálogos, una solicitud emitida a tres proveedores con sus respuestas validadas, un presupuesto aprobado, una reserva con la mejor oferta, la compra que la ejecuta y una segunda solicitud en borrador. Todo pasa por la API, con las mismas validaciones que la aplicación. Si los datos ya existen, no carga nada.

| Comparación por kg | Revisión de una respuesta |
|---|---|
| ![Comparación de ofertas por kg](docs/capturas/comparacion.png) | ![Revisión de la proforma](docs/capturas/respuesta.png) |
| **Presupuesto con reserva y compra** | **Compra con varios productos** |
| ![Saldos del presupuesto](docs/capturas/presupuesto.png) | ![Detalle de una compra](docs/capturas/compra.png) |

Productos base, marcas, productos, presentaciones, unidades y proveedores usan los contratos SQL nuevos. Los cuerpos antiguos de productos/presentaciones y las pantallas anteriores requieren migración. Consultar los [contratos](database/contracts/Contratos-backend.md).

El flujo de [solicitudes y PDF](docs/Solicitudes-y-PDF.md) se puede probar desde Swagger en Development. El original se guarda en disco; respaldar la carpeta de documentos junto con la base.

La guía de [recepción y revisión de proformas](docs/Recepcion-y-revision-de-proformas.md) explica cómo subir el PDF devuelto, corregir datos y validar la respuesta. Conserva el mismo DACPAC 1.0.2.0.

La guía de [comparación por solicitud](docs/Comparacion-de-cotizaciones.md) explica cómo comparar por kg o litro, qué significa cada mínimo y dónde consultar los ajustes globales del documento.

Para usar el flujo desde el navegador, consulta la [guía del frontend](docs/Frontend-cotizaciones.md).

En **Presupuestos**, registra las fincas y los rubros, crea un presupuesto para el período y apruébalo. En la comparación de una solicitud puedes reservar saldo con una oferta vigente. En **Compras**, puedes repartir el importe entre partidas y aplicar los compromisos correspondientes. El detalle del presupuesto muestra los saldos y el historial de movimientos.

## Verificación

    ./scripts/Probar-Backend.ps1
    ./database/scripts/Invoke-DockerDatabase.ps1 -Action Test -VerifyBackend -VerifyFrontend

La primera orden restaura en modo bloqueado, compila y ejecuta las pruebas unitarias y las comprobaciones HTTP sin SQL. La segunda verifica el DACPAC, los casos de integración SQL, la persistencia en Docker, la API con la cuenta de ejecución y el recorrido en el navegador. Usa una base, un usuario y un volumen temporales y guarda sus resultados en `artifacts`. Para la prueba de navegador, instala antes las dependencias del frontend con `npm ci` y el Chromium de Playwright con `npx playwright install chromium`.

Las 14 advertencias previas de nulabilidad se corrigieron sin supresiones. Todas las advertencias se tratan como errores. Los archivos generados bin/obj están fuera de Git. Los cambios deliberados de paquetes requieren actualizar su packages.lock.json y comprobar la restauración --locked-mode.

La API y las pruebas fijan System.Security.Cryptography.Pkcs 10.0.14 para corregir los avisos transitivos detectados: [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7), [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx).

## Base de datos

El DACPAC permite asociar el PDF original a un destinatario antes de registrar el envío. El acceso del rol `rol_gestor_api` se limita a ejecutar 79 procedimientos públicos. Los usuarios, las contraseñas y los SIDs se preparan fuera del DACPAC.

Docker usa SDK 10.0.403 y runtime 10.0.14 sobre Ubuntu Noble, fijados por digest. SqlPackage 170.5.96, distribuido para net8.0, se ejecuta sobre runtime 10 mediante DOTNET_ROLL_FORWARD=Major. No es necesario instalar runtime 8 o 9 en las imágenes.

Consultar [guía SQL](database/README.md), [guía Docker](database/docker/README.md) y [base técnica del backend](docs/Base-tecnica-backend.md).

## Integración continua

- Backend .NET 10: restauración bloqueada, compilación, pruebas unitarias y comprobaciones HTTP.
- Database DACPAC: compilación SQL, casos de integración, conservación de datos y recreación del contenedor. Incluye pruebas de permisos y de la API.

Referencias: [cambios de .NET 10](https://learn.microsoft.com/dotnet/core/compatibility/10), [imágenes sobre Ubuntu](https://learn.microsoft.com/dotnet/core/compatibility/containers/10.0/default-images-use-ubuntu).
La estructura por módulos, clasificación de DTOs y deudas funcionales están en [organización del backend](docs/Organizacion-backend.md).

Los contratos y cambios incompatibles de catálogos se describen en [catálogos del backend](docs/Catalogos-backend.md).
