import { solicitar } from "../../../api/cliente.js";
import { cambiarActivoCatalogo } from "./catalogosApi.js";

export const obtenerUnidadesMedida = async (signal) =>
  (await solicitar("/UnidadMedida/ListarUnidadMedida", { decimalesExactos: false, signal })) ?? [];

export const cambiarActivoUnidadMedida = (id, activo) => cambiarActivoCatalogo("unidades", id, activo);
