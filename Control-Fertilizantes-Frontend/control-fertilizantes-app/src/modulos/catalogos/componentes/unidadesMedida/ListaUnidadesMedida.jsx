import { obtenerUnidadesMedida, cambiarActivoUnidadMedida } from "../../api/unidadesMedidaApi.js";
import ContenidoListado from "../../../../componentes/comunes/ContenidoListado.jsx";
import { Mensajes } from "../../../../componentes/comunes/Pagina.jsx";
import useConsulta from "../../../../hooks/useConsulta.js";
import useCambiarEstadoRegistro from "../../../../hooks/useCambiarEstadoRegistro.js";
import { obtenerTextoResumen } from "../../utils/unidadesMedida.js";
import TablaUnidadesMedida from "./TablaUnidadesMedida.jsx";

const sinRegistros = [];

export default function ListaUnidadesMedida() {
  const estado = useConsulta(obtenerUnidadesMedida);
  const unidades = estado.datos ?? sinRegistros;
  const operacion = useCambiarEstadoRegistro(cambiarActivoUnidadMedida, estado.recargar);
  const resumen = obtenerTextoResumen(unidades.length);

  return (
    <>
      <Mensajes {...operacion} />
      <ContenidoListado estado={estado}
        mensajeVacio="No hay unidades de medida registradas"
        detalleVacio="Cuando agregues unidades de medida, aparecerán aquí para administrarlas."
        resumen={resumen}>
        <TablaUnidadesMedida unidadesMedida={unidades}
          ocupado={operacion.ocupado}
          onCambiarEstado={(item) => operacion.cambiarEstado(item.idUnidadMedida, item.nombre, item.activo)} />
      </ContenidoListado>
    </>
  );
}
