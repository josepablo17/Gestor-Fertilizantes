import useOperacion from "./useOperacion.js";
import { mostrarConfirmacion } from "../utils/alertas.js";

// Activa o desactiva un registro de catálogo. Solo desactivar pide confirmación.
export default function useCambiarEstadoRegistro(cambiarActivo, recargar) {
  const operacion = useOperacion();

  async function ejecutar(id, nombre, activo) {
    if (activo) {
      const respuesta = await mostrarConfirmacion("Desactivar registro", `¿Deseas desactivar «${nombre}»?`);
      if (!respuesta.isConfirmed) return;
    }
    await operacion.ejecutar(async () => {
      await cambiarActivo(id, !activo);
      recargar();
    }, activo ? "Registro desactivado." : "Registro activado.");
  }

  return { ...operacion, cambiarEstado: ejecutar };
}
