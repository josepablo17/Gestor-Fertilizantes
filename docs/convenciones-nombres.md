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
- La acción es un verbo en español: `Insertar`, `Actualizar`, `Listar`, `ObtenerPorId`, `Desactivar`, `Validar`...

### Renombrar o retirar un objeto

El perfil de publicación usa `DropObjectsNotInSource=False`, así que el DACPAC **no borra** los objetos que ya no existen en el proyecto. Al renombrar o eliminar un procedimiento hay que:

1. Agregar `DROP PROCEDURE IF EXISTS dbo.<NombreAnterior>;` en `Scripts/PostDeployment.sql`.
2. Agregar el nombre anterior a `procedimientosRetirados` en `database/tests/GestorFertilizantes.Database.Tests/Program.cs`. La prueba lo crea en una base existente y comprueba que el despliegue lo elimina.
3. Actualizar el `GRANT EXECUTE` de `Security/rol_gestor_api.sql` y el conteo de procedimientos de esa misma prueba.
