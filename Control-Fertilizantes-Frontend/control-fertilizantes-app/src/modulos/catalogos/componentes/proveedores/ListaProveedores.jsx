import { useMemo, useState } from "react";
import { obtenerProveedores, cambiarActivoProveedor } from "../../api/proveedoresApi.js";
import ContenidoListado from "../../../../componentes/comunes/ContenidoListado.jsx";
import { Mensajes } from "../../../../componentes/comunes/Pagina.jsx";
import useConsulta from "../../../../hooks/useConsulta.js";
import useCambiarEstadoRegistro from "../../../../hooks/useCambiarEstadoRegistro.js";
import Paginador from "../../../../componentes/comunes/Paginador.jsx";
import usePaginacion from "../../../../hooks/usePaginacion.js";
import { filtrarProveedores } from "../../utils/proveedores.js";
import FiltroProveedores from "./FiltroProveedores.jsx";
import TablaProveedores from "./TablaProveedores.jsx";

const sinRegistros = [];

export default function ListaProveedores() {
  const estado = useConsulta(obtenerProveedores);
  const proveedores = estado.datos ?? sinRegistros;
  const operacion = useCambiarEstadoRegistro(cambiarActivoProveedor, estado.recargar);

  const [busqueda, setBusqueda] = useState("");
  const [filtroEstado, setFiltroEstado] = useState("todos");

  const filtrados = useMemo(
    () => filtrarProveedores(proveedores, busqueda, filtroEstado),
    [proveedores, busqueda, filtroEstado]
  );
  const { itemsPaginados, indiceInicial, indiceFinal, ...paginador } =
    usePaginacion(filtrados, 5, [busqueda, filtroEstado]);
  const cantidad = filtrados.length;
  const resumen = `Mostrando ${indiceInicial + 1}-${Math.min(indiceFinal, cantidad)} de ${cantidad} ${cantidad === 1 ? "proveedor" : "proveedores"}`;

  function limpiarFiltros() {
    setBusqueda("");
    setFiltroEstado("todos");
  }

  return (
    <>
      <Mensajes {...operacion} />
      <ContenidoListado estado={estado}
        mensajeVacio="No hay proveedores registrados"
        detalleVacio="Cuando agregues proveedores, aparecerán aquí para administrarlos."
        resumen={resumen}
        sinCoincidencias={cantidad === 0}
        filtros={<FiltroProveedores
          busqueda={busqueda} setBusqueda={setBusqueda}
          filtroEstado={filtroEstado} setFiltroEstado={setFiltroEstado}
          onLimpiarFiltros={limpiarFiltros}
        />}>
        <TablaProveedores proveedores={itemsPaginados}
          ocupado={operacion.ocupado}
          onCambiarEstado={(item) => operacion.cambiarEstado(item.idProveedor, item.nombre, item.activo)} />
        <Paginador {...paginador} />
      </ContenidoListado>
    </>
  );
}
