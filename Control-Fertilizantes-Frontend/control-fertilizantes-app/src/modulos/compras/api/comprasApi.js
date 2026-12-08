import { consulta, solicitar } from "../../../api/cliente.js";

export const obtenerCompraPorId = async (idCompra, signal) =>
  (await solicitar(`/Compra/ObtenerCompra/${idCompra}`, { signal })) ?? null;

export async function obtenerUltimoPrecioCompra(filtros, signal) {
  try {
    return (await solicitar("/Compra/ObtenerUltimoPrecio" + consulta(filtros),
      { decimalesExactos: false, signal })) ?? null;
  } catch (error) {
    if (error.estadoHttp === 404) return null;
    throw error;
  }
}
