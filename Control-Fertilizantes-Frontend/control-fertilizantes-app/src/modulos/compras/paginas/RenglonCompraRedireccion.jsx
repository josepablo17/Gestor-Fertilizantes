import { useCallback } from "react";
import { Link, Navigate, useParams } from "react-router-dom";
import { obtenerCompraPorId } from "../../../api/compraApi.js";
import Pagina, { EstadoConsulta } from "../../../componentes/comunes/Pagina.jsx";
import useConsulta from "../../../hooks/useConsulta.js";

// Algunos enlaces (presupuestos, comparación de ofertas) solo conocen el renglón de una compra.
// Esta página busca a qué compra pertenece y abre su detalle completo.
export default function RenglonCompraRedireccion() {
  const { idCompra } = useParams();
  const cargar = useCallback(async (signal) => {
    const renglon = await obtenerCompraPorId(idCompra, signal);
    if (!renglon?.idCompraCabecera) throw new Error("No se encontró la compra.");
    return renglon;
  }, [idCompra]);
  const estado = useConsulta(cargar);
  if (estado.datos) return <Navigate to={`/compras/${estado.datos.idCompraCabecera}`} replace />;
  return <Pagina titulo="Abriendo compra" acciones={<Link className="btn btn--secondary" to="/compras">Volver al listado</Link>}>
    <EstadoConsulta estado={estado} />
  </Pagina>;
}
