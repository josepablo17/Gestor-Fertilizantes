# Convenciones de nombres

Un nombre predecible permite encontrar el código sin buscarlo. Estas reglas siguen lo que ya usaba la mayor parte del proyecto, así que aplicarlas cambió pocos archivos.

## Base de datos

| Objeto | Patrón | Ejemplo |
| --- | --- | --- |
| Procedimiento almacenado | `usp_<Entidad>_<Accion>` | `usp_Producto_Insertar`, `usp_Proforma_Validar` |
| Función | `ufn_<Entidad>_<Accion>` | `ufn_Compra_UltimoPrecio` |
| Vista | `vw_<Descripcion>` | `vw_SaldosPresupuesto` |

- **La entidad va en singular** (`usp_Producto_ListarParaDropdown`, no `Productos`), aunque la tabla esté en plural.
- **Nunca se usa `sp_` ni `SP_`.** SQL Server busca primero en la base `master` los procedimientos que empiezan con `sp_`. Como la intercalación del proyecto no distingue mayúsculas, `SP_` cae en la misma regla: es más lento y puede chocar con un procedimiento del sistema.
- La acción es un verbo en español: `Insertar`, `Actualizar`, `Listar`, `ObtenerPorId`, `CambiarActivo`, `Validar`...

### Renombrar o retirar un objeto

El perfil de publicación usa `DropObjectsNotInSource=False`, así que el DACPAC **no borra** los objetos que ya no existen en el proyecto. Al renombrar o eliminar un procedimiento hay que:

1. Agregar `DROP PROCEDURE IF EXISTS dbo.<NombreAnterior>;` en `Scripts/PostDeployment.sql`.
2. Agregar el nombre anterior a `procedimientosRetirados` en `database/tests/GestorFertilizantes.Database.Tests/Program.cs`. La prueba lo crea en una base existente y comprueba que el despliegue lo elimina.
3. Actualizar el `GRANT EXECUTE` de `Security/rol_gestor_api.sql` y el conteo de procedimientos de esa misma prueba.

## Backend (C#)

| Elemento | Patrón | Ejemplo |
| --- | --- | --- |
| Controlador | `<Recurso en plural>Controller` | `ProductosController`, `SolicitudesCotizacionController` |
| Servicio | `<Entidad>Servicio` + `I<Entidad>Servicio` | `ProductoServicio` |
| Repositorio | `<Entidad>Repositorio` + `I<Entidad>Repositorio` | `ProductoRepositorio` |
| DTO de entrada | `<Entidad><Accion>DTO` en `DTOs/Entradas` | `ProductoCrearDTO` |
| DTO de salida | `<Entidad><Vista>DTO` en `DTOs/Salidas` | `ProductoListarDTO` |

- **Un tipo público por archivo**, y el archivo se llama igual que el tipo. Así `PartidaInicialDTO` se encuentra en `PartidaInicialDTO.cs` y no dentro de un archivo con otros diez tipos.
- **Cada controlador fija su ruta** con `[Route("api/...")]` y nunca usa `[controller]`. Si la URL dependiera del nombre de la clase, renombrarla rompería el frontend. La prueba `Las_rutas_no_dependen_del_nombre_de_la_clase_del_controlador` lo comprueba.
- **La carpeta del repositorio es la de su módulo**: `Infraestructura/Persistencia/Repositorios/<Modulo>/`, con el mismo nombre que `Modulos/<Modulo>/`.
- Los namespaces siguen las carpetas.

## Frontend (React)

Cada módulo de negocio vive en `src/modulos/<modulo>/` con la misma estructura:

```
src/modulos/<modulo>/
  api/          llamadas HTTP del módulo (<recurso>Api.js)
  componentes/  piezas que usan sus páginas
  paginas/      una por ruta
  utils/        funciones puras del módulo (fáciles de probar con node --test)
```

Los módulos son `catalogos`, `compras`, `cotizaciones` y `presupuestos`. Fuera de `modulos/` solo queda lo compartido: `api/cliente.js`, `componentes/comunes`, `componentes/layout`, `hooks` y `utils`.

- **Componentes y páginas en PascalCase**, y el archivo se llama igual que su `export default` (`PresentacionesProducto.jsx` exporta `PresentacionesProducto`).
- **Carpetas, utilidades y archivos de API en camelCase** (`presentacionesProducto/`, `productosApi.js`).
- **El recurso va en plural**, igual que en el backend: `ListaProductos`, `TablaPresentacionesProducto`, `proveedoresApi.js`.
- Mover archivos no cambia las URLs de la aplicación: las rutas se definen en `App.jsx`.
