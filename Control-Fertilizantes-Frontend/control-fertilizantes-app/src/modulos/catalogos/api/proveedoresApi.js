import { cambiarActivoCatalogo, listarCatalogo } from "./catalogosApi.js";

export const obtenerProveedores = async (signal) => (await listarCatalogo("proveedores", undefined, signal)) ?? [];

export const cambiarActivoProveedor = (id, activo) => cambiarActivoCatalogo("proveedores", id, activo);
