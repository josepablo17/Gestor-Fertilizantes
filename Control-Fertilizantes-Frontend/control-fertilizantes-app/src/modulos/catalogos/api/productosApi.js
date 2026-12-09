import { cambiarActivoCatalogo, listarCatalogo } from "./catalogosApi.js";

export const obtenerProductos = async (signal) => (await listarCatalogo("productos", undefined, signal)) ?? [];

export const cambiarActivoProducto = (id, activo) => cambiarActivoCatalogo("productos", id, activo);
