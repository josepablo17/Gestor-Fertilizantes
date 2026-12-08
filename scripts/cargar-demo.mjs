// Carga datos de demostración en FertiControl usando la API, igual que lo haría una persona desde la app.
//
// Uso (con la base y el backend ya levantados):
//   node scripts/cargar-demo.mjs
// Otra dirección de la API:
//   GF_API_URL=http://localhost:5018/api node scripts/cargar-demo.mjs
//
// Pasar por la API, y no insertar directo en SQL, tiene una ventaja: cada dato pasa por las mismas
// validaciones y procedimientos almacenados que usa la aplicación. Si algo no cumple una regla de negocio,
// el script falla con el mensaje de la API.
//
// Recorrido que deja listo:
//   1. Catálogos: productos base, marcas, productos, presentaciones y proveedores.
//   2. Una solicitud de cotización emitida a tres proveedores, con sus respuestas revisadas y validadas.
//      Uno de ellos ofrece urea en saco de 25 kg, para que la comparación por kg tenga sentido.
//   3. Dos fincas, dos rubros y un presupuesto aprobado.
//   4. Una reserva de presupuesto con la mejor oferta y la compra que la ejecuta.
//   5. Una segunda solicitud en borrador, para mostrar los distintos estados.

import { randomUUID } from "node:crypto";
import { env, exit } from "node:process";

const API = (env.GF_API_URL ?? "http://localhost:5018/api").replace(/\/$/, "");
const hoy = new Date().toISOString().slice(0, 10);
const anio = hoy.slice(0, 4);

// ---------------------------------------------------------------------------------------------
// Ayudantes HTTP. La API siempre responde { exito, mensaje, data }.
// ---------------------------------------------------------------------------------------------

async function api(metodo, ruta, datos) {
  const respuesta = await fetch(API + ruta, {
    method: metodo,
    headers: datos === undefined ? {} : { "Content-Type": "application/json" },
    body: datos === undefined ? undefined : JSON.stringify(datos),
  });
  const texto = await respuesta.text();
  if (!respuesta.ok) throw new Error(`${metodo} ${ruta} respondió ${respuesta.status}: ${texto}`);
  return texto ? JSON.parse(texto).data : null;
}

const get = (ruta) => api("GET", ruta);
const post = (ruta, datos = {}) => api("POST", ruta, datos);
const put = (ruta, datos) => api("PUT", ruta, datos);

// Sube un PDF como respuesta de un proveedor (multipart/form-data, campo "Archivo").
async function subirPdf(ruta, bytes, nombre) {
  const formulario = new FormData();
  formulario.append("Archivo", new Blob([bytes], { type: "application/pdf" }), nombre);
  const respuesta = await fetch(API + ruta, { method: "POST", body: formulario });
  const cuerpo = await respuesta.json();
  if (!respuesta.ok) throw new Error(`POST ${ruta} respondió ${respuesta.status}: ${cuerpo.mensaje}`);
  return cuerpo.data;
}

// Las operaciones de presupuesto y compras llevan un identificador único para no duplicarse si se reintentan.
const operacion = (motivo) => ({ idOperacion: randomUUID(), motivo });

// ---------------------------------------------------------------------------------------------
// 0. Comprobaciones previas
// ---------------------------------------------------------------------------------------------

try {
  await get("/Proveedor/ListarProveedor");
} catch (error) {
  console.error(`No se pudo conectar con la API en ${API}. ¿Está corriendo el backend?\n${error.message}`);
  exit(1);
}

if ((await get("/Proveedor/ListarProveedor")).some((p) => p.nombre === "Agroservicios El Valle")) {
  console.log("Los datos de demostración ya están cargados. No se cargó nada nuevo.");
  exit(0);
}

// ---------------------------------------------------------------------------------------------
// 1. Catálogos
// ---------------------------------------------------------------------------------------------

const unidades = await get("/UnidadMedida/ListarUnidadMedida");
const unidad = (codigo) => unidades.find((u) => u.codigo === codigo).idUnidadMedida;

// Producto base = la sustancia que se compara (la urea es urea, venga de la marca que venga).
const base = {};
for (const [clave, codigo, nombre, formula] of [
  ["urea", "UREA-46", "Urea 46%", "46-0-0"],
  ["dap", "DAP-18-46", "Fosfato diamónico (DAP)", "18-46-0"],
  ["kcl", "KCL-60", "Cloruro de potasio", "0-0-60"],
  ["foliar", "NPK-20-20-20", "Foliar NPK 20-20-20", "20-20-20"],
]) {
  base[clave] = (await post("/ProductoBase/InsertarProductoBase", {
    codigo, nombre, formulaDeclarada: formula, comparabilidadRevisada: true,
  })).idProductoBase;
}

// Marcas ficticias.
const marca = {};
for (const nombre of ["AgroNorte", "Campo Verde", "NutriSol"]) {
  marca[nombre] = (await post("/Marca/InsertarMarca", { nombre })).idMarca;
}

// Producto comercial = producto base + marca. La app muestra el nombre junto a la marca.
const producto = {};
for (const [clave, nombre, idBase, idMarca] of [
  ["ureaAgro", "Urea 46%", base.urea, marca.AgroNorte],
  ["ureaCampo", "Urea 46% perlada", base.urea, marca["Campo Verde"]],
  ["dap", "DAP 18-46-0", base.dap, marca.AgroNorte],
  ["kcl", "Cloruro de potasio", base.kcl, marca.NutriSol],
  ["foliar", "Foliar 20-20-20", base.foliar, marca.NutriSol],
]) {
  producto[clave] = (await post("/Producto/InsertarProducto", {
    nombre, idProductoBase: idBase, idMarca, categoria: "Fertilizante",
  })).idProducto;
}

// Presentación = cómo se vende: el empaque y cuánto trae.
const presentacion = {};
for (const [clave, idProducto, descripcion, cantidad, codigoUnidad] of [
  ["ureaAgro45", producto.ureaAgro, "Saco 45 kg", 45, "KG"],
  ["ureaCampo25", producto.ureaCampo, "Saco 25 kg", 25, "KG"],
  ["dap45", producto.dap, "Saco 45 kg", 45, "KG"],
  ["kcl50", producto.kcl, "Saco 50 kg", 50, "KG"],
  ["foliar1", producto.foliar, "Botella 1 L", 1, "L"],
]) {
  presentacion[clave] = (await post("/PresentacionProducto/InsertarPresentacionProducto", {
    idProducto, descripcion, cantidad, idUnidadMedida: unidad(codigoUnidad),
  })).idPresentacionProducto;
}

const proveedor = {};
for (const [clave, datos] of [
  ["valle", { nombre: "Agroservicios El Valle", contacto: "María Solís", telefono: "2222-1010", provincia: "Alajuela" }],
  ["norte", { nombre: "Distribuidora Agrícola del Norte", contacto: "Carlos Mora", telefono: "2460-2020", provincia: "Alajuela" }],
  ["cosecha", { nombre: "Insumos La Cosecha", contacto: "Ana Jiménez", telefono: "2771-3030", provincia: "Puntarenas" }],
]) {
  proveedor[clave] = (await post("/Proveedor/InsertarProveedor", datos)).idProveedor;
}
console.log("✓ Catálogos: 4 productos base, 3 marcas, 5 productos, 5 presentaciones y 3 proveedores.");

// ---------------------------------------------------------------------------------------------
// 2. Solicitud de cotización y respuestas de los proveedores
// ---------------------------------------------------------------------------------------------

const cliente = { nombre: "Finca La Esperanza", telefono: "8888-0000" };
const solicitud = await post("/solicitudes-cotizacion", {
  fechaSolicitud: hoy,
  datosCliente: cliente,
  observaciones: "Fertilización del segundo ciclo.",
  lineas: [
    { numeroLinea: 1, idProducto: producto.ureaAgro, idPresentacionProducto: presentacion.ureaAgro45, cantidadEmpaques: 20, permiteAlternativas: true },
    { numeroLinea: 2, idProducto: producto.dap, idPresentacionProducto: presentacion.dap45, cantidadEmpaques: 10, permiteAlternativas: false },
    { numeroLinea: 3, idProducto: producto.kcl, idPresentacionProducto: presentacion.kcl50, cantidadEmpaques: 10, permiteAlternativas: false },
  ],
  proveedores: [proveedor.valle, proveedor.norte, proveedor.cosecha],
});
const idSolicitud = solicitud.idSolicitudCotizacion;
await post(`/solicitudes-cotizacion/${idSolicitud}/emision`);
const emitida = await get(`/solicitudes-cotizacion/${idSolicitud}`);
const renglon = (numero) => emitida.lineas.find((l) => l.numeroLinea === numero);

// Precios por empaque que "devolvió" cada proveedor, en colones.
// null = el proveedor no cotizó ese producto.
const ofertas = {
  [proveedor.valle]: { numero: "EV-2041", precios: { 1: 20500, 2: 31800, 3: 27400 } },
  [proveedor.norte]: { numero: "DAN-778", precios: { 1: 21900, 2: 30900, 3: null } },
  // La Cosecha ofrece la urea en saco de 25 kg (alternativa): 36 sacos cubren los 900 kg pedidos.
  // El saco es más barato, pero por kg sale más cara. La comparación por kg lo deja ver.
  [proveedor.cosecha]: { numero: "LC-0915", precios: { 1: 12400, 2: 32500, 3: 26900 }, alternativaUrea: true },
};

let idDetalleMejorUrea = null;
for (const destinatario of emitida.destinatarios) {
  const ruta = `/solicitudes-cotizacion/${idSolicitud}/destinatarios/${destinatario.idSolicitudCotizacionProveedor}`;
  const oferta = ofertas[destinatario.idProveedor];

  // Generar el PDF para el proveedor, descargarlo y registrar que se envió.
  await post(`${ruta}/documento`);
  const pdf = new Uint8Array(await (await fetch(`${API}${ruta}/documento`)).arrayBuffer());
  await post(`${ruta}/envios`, {});

  // Subir la respuesta. Aquí se sube el mismo PDF y los precios se capturan a mano por la API.
  const recibida = await subirPdf(`${ruta}/respuestas`, pdf, `${oferta.numero}.pdf`);
  const id = recibida.respuesta.idProformaProveedor;
  const rutaRespuesta = `/respuestas-cotizacion/${id}`;

  let total = 0;
  for (const linea of recibida.lineas) {
    const precio = oferta.precios[linea.numeroLinea];
    const original = renglon(linea.numeroLinea);
    const alternativa = linea.numeroLinea === 1 && oferta.alternativaUrea;
    const cantidad = alternativa ? 36 : original.cantidadEmpaquesSolicitada;
    const cotizada = precio !== null;
    if (cotizada) total += precio * cantidad;
    await put(`${rutaRespuesta}/lineas/${linea.idProformaProveedorDetalle}`, {
      motivo: "Datos capturados del PDF del proveedor.",
      linea: {
        idSolicitudDetalle: original.idSolicitudCotizacionDetalle,
        numeroLinea: linea.numeroLinea,
        descripcion: alternativa ? "Urea 46% perlada Campo Verde, saco 25 kg" : original.nombreProductoOriginal,
        tipoOferta: alternativa ? "Alternativa" : "Solicitada",
        idPresentacionProducto: alternativa ? presentacion.ureaCampo25 : null,
        motivoAlternativa: alternativa ? "Solo tienen saco de 25 kg en inventario." : null,
        estadoOferta: cotizada ? "Cotizada" : "NoDisponible",
        baseTotalLinea: cotizada ? "Bruto" : "SinDefinir",
        cantidadEmpaques: cotizada ? cantidad : null,
        precioUnitario: precio,
        totalLinea: cotizada ? precio * cantidad : null,
      },
    });
    await post(`${rutaRespuesta}/lineas/${linea.idProformaProveedorDetalle}/revision`, {});
    if (linea.numeroLinea === 1 && destinatario.idProveedor === proveedor.valle) idDetalleMejorUrea = linea.idProformaProveedorDetalle;
  }

  await put(`${rutaRespuesta}/cabecera`, {
    cabecera: {
      numeroProforma: oferta.numero, fechaProforma: hoy, fechaVencimiento: `${anio}-12-31`, moneda: "CRC",
      subtotal: total, descuento: 0, iva: 0, otrosCargos: 0, total,
      datosProveedorOriginal: { nombre: destinatario.nombreProveedor }, datosClienteOriginal: { nombre: cliente.nombre },
    },
  });
  await post(`${rutaRespuesta}/conciliacion`, { estadoConciliacion: "Conciliada" });
  await post(`${rutaRespuesta}/validacion`);
}
console.log(`✓ Solicitud ${emitida.numeroSolicitud} emitida a 3 proveedores, con sus 3 respuestas validadas.`);

// ---------------------------------------------------------------------------------------------
// 3. Presupuesto
// ---------------------------------------------------------------------------------------------

await post("/presupuestos/fincas", { codigo: "ESP", nombre: "Finca La Esperanza" });
await post("/presupuestos/fincas", { codigo: "SRA", nombre: "Finca San Rafael" });
await post("/presupuestos/rubros", { codigo: "FERT", nombre: "Fertilizantes granulados" });
await post("/presupuestos/rubros", { codigo: "FOLI", nombre: "Fertilizantes foliares" });
const catalogos = await get("/presupuestos/catalogos");
const finca = catalogos.fincas.find((f) => f.codigo === "ESP").idFinca;
const rubro = (codigo) => catalogos.rubros.find((r) => r.codigo === codigo).idRubroPresupuesto;

const idPresupuesto = await post("/presupuestos", {
  ...operacion("Plan anual de fertilización."),
  nombre: `Fertilización ${anio} · La Esperanza`, fechaInicio: `${anio}-01-01`, fechaFin: `${anio}-12-31`,
  moneda: "CRC", idFinca: finca,
  partidas: [{ idRubroPresupuesto: rubro("FERT"), monto: 3000000 }, { idRubroPresupuesto: rubro("FOLI"), monto: 500000 }],
});
await post(`/presupuestos/${idPresupuesto}/aprobar`, operacion("Aprobado por administración."));
const partidaFert = (await get(`/presupuestos/${idPresupuesto}`)).partidas
  .find((p) => p.idRubroPresupuesto === rubro("FERT")).idPartidaPresupuesto;
console.log("✓ Presupuesto aprobado: ₡3.000.000 en granulados y ₡500.000 en foliares.");

// ---------------------------------------------------------------------------------------------
// 4. Reserva con la mejor oferta de urea y la compra que la ejecuta
// ---------------------------------------------------------------------------------------------

const montoUrea = 20 * 20500;
await post("/presupuestos/compromisos", {
  ...operacion("Reserva con la oferta de Agroservicios El Valle."),
  fechaCompromiso: hoy, moneda: "CRC", idSolicitudCotizacion: idSolicitud,
  distribucion: [{ idPartidaPresupuesto: partidaFert, monto: montoUrea, idProformaProveedorDetalle: idDetalleMejorUrea }],
});
const opciones = await get(`/presupuestos/opciones?fecha=${hoy}&moneda=CRC&idProducto=${producto.ureaAgro}`
  + `&idPresentacionProducto=${presentacion.ureaAgro45}&idProveedor=${proveedor.valle}`);
const compromiso = opciones.compromisos[0];

const compra = await post("/compras-documento", {
  idOperacion: randomUUID(), idProveedor: proveedor.valle, fechaCompra: hoy, moneda: "CRC",
  numeroFactura: "FE-00012345", observaciones: "Entrega en bodega de La Esperanza.",
  lineas: [
    {
      idProducto: producto.ureaAgro, idPresentacionProducto: presentacion.ureaAgro45, cantidadComprada: 20, precioTotal: montoUrea,
      imputacionPresupuesto: {
        motivo: "Compra de urea reservada.",
        distribucion: [{ idPartidaPresupuesto: partidaFert, monto: montoUrea, idCompromisoDetalle: compromiso.idCompromisoDetalle }],
      },
    },
    { idProducto: producto.foliar, idPresentacionProducto: presentacion.foliar1, cantidadComprada: 12, precioTotal: 12 * 6800 },
  ],
});
console.log(`✓ Compra ${compra.numeroCompra} registrada, con la urea imputada al presupuesto.`);

// ---------------------------------------------------------------------------------------------
// 5. Una solicitud en borrador
// ---------------------------------------------------------------------------------------------

await post("/solicitudes-cotizacion", {
  fechaSolicitud: hoy, datosCliente: { nombre: "Finca San Rafael" },
  lineas: [{ numeroLinea: 1, idProducto: producto.foliar, idPresentacionProducto: presentacion.foliar1, cantidadEmpaques: 24, permiteAlternativas: true }],
  proveedores: [proveedor.norte, proveedor.cosecha],
});
console.log("✓ Una segunda solicitud queda en borrador.");
console.log("\nListo. Abre http://localhost:5173 y empieza por Solicitudes de cotización.");
