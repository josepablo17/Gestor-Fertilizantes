import { solicitar } from "../../../api/cliente.js";
import { cambiarActivoCatalogo } from "./catalogosApi.js";

export const obtenerPresentacionesProducto = async (signal) =>
  (await solicitar("/PresentacionProducto/ListarPresentacionesProducto", { decimalesExactos: false, signal })) ?? [];

export const cambiarActivoPresentacionProducto = (id, activo) => cambiarActivoCatalogo("presentaciones", id, activo);
