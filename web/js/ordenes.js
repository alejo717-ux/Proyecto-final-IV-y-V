

(function () {
  "use strict";

  const seccion = document.getElementById("seccion-ordenes");
  if (!seccion) return;

  const NOMBRES = {
    RECIBIDA: "Recibida",
    EN_REPARACION: "En reparación",
    LISTA: "Lista",
    ENTREGADA: "Entregada",
    CANCELADA: "Cancelada"
  };
  const SIGUIENTE = {
    RECIBIDA: ["EN_REPARACION"],
    EN_REPARACION: ["LISTA"],
    LISTA: ["ENTREGADA"],
    ENTREGADA: [],
    CANCELADA: []
  };
  const CANCELABLES = ["RECIBIDA", "EN_REPARACION"];
  const EDITABLES = ["RECIBIDA", "EN_REPARACION", "LISTA"];

  const $ = (selector) => seccion.querySelector(selector);
  const ui = {
    nueva: $('[data-accion="nueva"]'),
    buscar: $('[data-rol="buscar"]'),
    filtro: $('[data-rol="filtro-estado"]'),
    estado: $(".crud-estado"),
    form: $(".crud-form"),
    tituloForm: $(".crud-form h3"),
    tipoLinea: $('[data-rol="tipo-linea"]'),
    itemLinea: $('[data-rol="item-linea"]'),
    cantidadLinea: $('[data-rol="cantidad-linea"]'),
    lineasForm: $('[data-rol="lineas-form"]'),
    subtotalForm: $('[data-rol="subtotal-form"]'),
    detalle: $('[data-rol="detalle"]'),
    lista: $('[data-rol="lista"]')
  };
  const campos = ui.form.elements;

  const catalogo = { vehiculos: null, servicios: [], repuestos: [] };
  let lineasForm = [];
  let editandoId = null;
  let temporizador = null;

  
  function el(tag, atributos, ...hijos) {
    const nodo = document.createElement(tag);
    Object.entries(atributos || {}).forEach(([clave, valor]) => {
      if (valor === null || valor === undefined || valor === false) return;
      if (clave === "class") nodo.className = valor;
      else if (clave.startsWith("on") && typeof valor === "function") nodo.addEventListener(clave.slice(2), valor);
      else nodo.setAttribute(clave, valor === true ? "" : valor);
    });
    hijos.flat().forEach((hijo) => {
      if (hijo !== null && hijo !== undefined && hijo !== false) nodo.append(hijo instanceof Node ? hijo : String(hijo));
    });
    return nodo;
  }

  const dinero = (n) =>
    "$" + Number(n || 0).toLocaleString("es-PA", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const fecha = (f) => (f ? new Date(f).toLocaleString("es-PA", { dateStyle: "short", timeStyle: "short" }) : "—");
  const chip = (estado) => el("span", { class: "chip-estado", "data-estado": estado }, NOMBRES[estado] || estado);
  const boton = (texto, clase, accion) =>
    el("button", { type: "button", class: ("crud-boton " + clase).trim(), onclick: accion }, texto);

  function avisar(texto, esError) {
    ui.estado.textContent = texto || "";
    ui.estado.classList.toggle("error", !!esError);
  }

  const puede = (permiso) => typeof tienePermiso !== "function" || tienePermiso(permiso);

  
  function enviar(ruta, metodo, datos) {
    const opciones = { method: metodo };
    if (datos !== undefined) opciones.body = JSON.stringify(datos);
    return peticion(ruta, opciones);
  }

  const precioDe = (tipo, item) =>
    tipo === "servicio"
      ? Number(item.precio || 0)
      : Math.round(Number(item.costo || 0) * (1 + Number(item.margenPct || 0) / 100) * 100) / 100;


  async function cargarLista(mensaje) {
    const parametros = new URLSearchParams();
    if (ui.filtro.value) parametros.set("estado", ui.filtro.value);
    const q = ui.buscar.value.trim();
    if (q) parametros.set("q", q);

    if (!mensaje) avisar("Cargando órdenes...");
    try {
      const texto = parametros.toString();
      const datos = await peticion("/ordenes" + (texto ? "?" + texto : ""));
      const ordenes = Array.isArray(datos) ? datos : [];
      pintarLista(ordenes);
      avisar(mensaje || (ordenes.length === 1 ? "1 orden." : ordenes.length + " órdenes."));
    } catch (error) {
      ui.lista.replaceChildren();
      avisar(error.message, true);
    }
  }

  function pintarLista(ordenes) {
    if (ordenes.length === 0) {
      ui.lista.replaceChildren(el("tr", null, el("td", { colspan: 7 }, "No hay órdenes con ese filtro.")));
      return;
    }
    ui.lista.replaceChildren(...ordenes.map((o) =>
      el("tr", null,
        el("td", null, "#" + o.id),
        el("td", null, el("b", null, o.placa || "")),
        el("td", null, o.clienteNombre || ""),
        el("td", null, chip(o.estado)),
        el("td", null, fecha(o.fechaIngreso)),
        el("td", null, dinero(o.total)),
        el("td", null, boton("Ver", "secundario", () => abrirDetalle(o.id))))));
  }


  async function abrirDetalle(id) {
    try {
      pintarDetalle(await peticion("/ordenes/" + id));
    } catch (error) {
      avisar(error.message, true);
    }
  }

  function pintarDetalle(o) {
    const lineas = (o.lineas || []).map((l) =>
      el("tr", null,
        el("td", null, l.servicioId ? "Servicio" : "Repuesto"),
        el("td", null, l.descripcion),
        el("td", null, l.cantidad),
        el("td", null, dinero(l.precioUnitario)),
        el("td", null, dinero(l.importe ?? l.cantidad * l.precioUnitario))));

    const acciones = [];
    if (puede("ordenes.cambiar_estado")) {
      (SIGUIENTE[o.estado] || []).forEach((nuevo) =>
        acciones.push(boton("Pasar a " + NOMBRES[nuevo].toLowerCase(), "", () => cambiarEstado(o, nuevo))));
    }
    if (EDITABLES.includes(o.estado) && o.activo !== false && puede("ordenes.editar"))
      acciones.push(boton("Editar", "secundario", () => abrirFormulario(o)));
    if (CANCELABLES.includes(o.estado) && puede("ordenes.cancelar"))
      acciones.push(boton("Cancelar orden", "peligro", () => cancelarOrden(o)));
    acciones.push(boton("Cerrar", "secundario", () => { ui.detalle.hidden = true; }));

    const datos = [
      ["Cliente", o.clienteNombre],
      ["Vehículo", [o.placa, o.vehiculoDescripcion].filter(Boolean).join(" – ")],
      ["Mecánico", o.mecanicoNombre || "Sin asignar"],
      ["Km de ingreso", Number(o.kmIngreso || 0).toLocaleString("es-PA") + " km"],
      ["Ingreso", fecha(o.fechaIngreso)],
      ["Entrega", fecha(o.fechaEntrega)],
      ["Problema", o.problema]
    ];

    ui.detalle.replaceChildren(
      el("h3", null, "Orden #" + o.id + " ", chip(o.estado)),
      el("dl", null, datos.map(([titulo, valor]) => [el("dt", null, titulo), el("dd", null, valor || "—")])),
      el("div", { class: "crud-tabla" },
        el("table", null,
          el("thead", null, el("tr", null, ["Tipo", "Descripción", "Cant.", "Precio", "Importe"].map((t) => el("th", null, t)))),
          el("tbody", null, lineas.length ? lineas : el("tr", null, el("td", { colspan: 5 }, "Todavía no tiene líneas."))))),
      el("p", { class: "orden-totales" },
        "Subtotal ", el("b", null, dinero(o.subtotal)),
        "   ITBMS ", el("b", null, dinero(o.itbms)),
        "   Total ", el("b", null, dinero(o.total))),
      el("div", { class: "crud-acciones" }, acciones));

    ui.detalle.hidden = false;
    ui.detalle.scrollIntoView({ behavior: "smooth", block: "nearest" });
  }

  async function cambiarEstado(o, nuevo) {
    if (nuevo === "ENTREGADA" &&
        !confirm("¿Entregar la orden #" + o.id + "? Se descontará el stock de sus repuestos y se programará el próximo mantenimiento del vehículo.")) {
      return;
    }
    try {
      await enviar("/ordenes/" + o.id + "/estado", "PATCH", { estado: nuevo });
      await refrescar(o.id, "La orden #" + o.id + " pasó a " + NOMBRES[nuevo].toLowerCase() + ".");
    } catch (error) {
      avisar(error.message, true);
    }
  }

  async function cancelarOrden(o) {
    if (!confirm("¿Cancelar la orden #" + o.id + "? Ya no se podrá editar ni entregar.")) return;
    try {
      await enviar("/ordenes/" + o.id, "DELETE");
      await refrescar(o.id, "La orden #" + o.id + " quedó cancelada.");
    } catch (error) {
      avisar(error.message, true);
    }
  }

  async function refrescar(id, mensaje) {
    await cargarLista(mensaje);
    if (id) await abrirDetalle(id);
  }


  async function cargarCatalogos() {
    if (catalogo.vehiculos) return;
    const [vehiculos, servicios, repuestos] = await Promise.all([
      peticion("/vehiculos"),
      peticion("/servicios"),
      peticion("/repuestos")
    ]);
    catalogo.vehiculos = Array.isArray(vehiculos) ? vehiculos : [];
    catalogo.servicios = Array.isArray(servicios) ? servicios : [];
    catalogo.repuestos = Array.isArray(repuestos) ? repuestos : [];
  }

  async function abrirFormulario(orden) {
    try {
      await cargarCatalogos();
    } catch (error) {
      avisar("No se pudieron cargar vehículos, servicios o repuestos: " + error.message, true);
      return;
    }

    editandoId = orden ? orden.id : null;
    ui.form.reset();
    ui.tituloForm.textContent = orden ? "Editar orden #" + orden.id : "Nueva orden";
    llenarVehiculos(orden);
    campos.vehiculoId.disabled = !!orden;          // el vehículo no cambia después de recibirlo
    campos.mecanicoId.disabled = !!orden && !puede("ordenes.crear"); // el mecánico no se reasigna
    if (orden) {
      campos.kmIngreso.value = orden.kmIngreso;
      campos.mecanicoId.value = orden.mecanicoId || "";
      campos.problema.value = orden.problema || "";
    }
    lineasForm = orden
      ? (orden.lineas || []).map((l) => ({
          servicioId: l.servicioId, repuestoId: l.repuestoId, descripcion: l.descripcion,
          cantidad: l.cantidad, precioUnitario: l.precioUnitario, estimado: false
        }))
      : [];

    llenarItems();
    pintarLineasForm();
    ui.form.hidden = false;
    (orden ? campos.problema : campos.vehiculoId).focus();
  }

  function cerrarFormulario() {
    ui.form.hidden = true;
    editandoId = null;
    lineasForm = [];
  }

  function llenarVehiculos(orden) {
    const opciones = [el("option", { value: "" }, "Elige un vehículo")];
    catalogo.vehiculos.forEach((v) =>
      opciones.push(el("option", { value: v.id }, v.placa + " – " + [v.marca, v.modelo].filter(Boolean).join(" "))));
    if (orden && !catalogo.vehiculos.some((v) => v.id === orden.vehiculoId)) {
      opciones.push(el("option", { value: orden.vehiculoId }, (orden.placa || "") + " – " + (orden.vehiculoDescripcion || "")));
    }
    campos.vehiculoId.replaceChildren(...opciones);
    campos.vehiculoId.value = orden ? orden.vehiculoId : "";
  }

  function llenarItems() {
    const tipo = ui.tipoLinea.value;
    const items = tipo === "servicio" ? catalogo.servicios : catalogo.repuestos;
    const opciones = items.map((x) => {
      let texto = x.nombre + " (" + dinero(precioDe(tipo, x)) + ")";
      if (tipo === "repuesto") texto += " – stock " + x.stock;
      return el("option", { value: x.id }, texto);
    });
    if (opciones.length === 0) opciones.push(el("option", { value: "" }, "No hay " + tipo + "s registrados"));
    ui.itemLinea.replaceChildren(...opciones);
  }

  function agregarLinea() {
    const tipo = ui.tipoLinea.value;
    const id = Number(ui.itemLinea.value);
    const cantidad = Number(ui.cantidadLinea.value);
    if (!id) return avisar("Elige un servicio o un repuesto.", true);
    if (!Number.isInteger(cantidad) || cantidad < 1) {
      ui.cantidadLinea.focus();
      return avisar("La cantidad debe ser un número entero mayor que 0.", true);
    }

    const item = (tipo === "servicio" ? catalogo.servicios : catalogo.repuestos).find((x) => x.id === id);
    if (!item) return;
    lineasForm.push({
      servicioId: tipo === "servicio" ? id : null,
      repuestoId: tipo === "repuesto" ? id : null,
      descripcion: item.nombre,
      cantidad: cantidad,
      precioUnitario: precioDe(tipo, item),
      estimado: true
    });
    ui.cantidadLinea.value = 1;

    if (tipo === "repuesto" && cantidad > Number(item.stock)) {
      avisar("Hay " + item.stock + " de «" + item.nombre + "» en stock. La orden no se podrá entregar hasta reponerlo.", true);
    } else {
      avisar("");
    }
    pintarLineasForm();
  }

  function pintarLineasForm() {
    if (lineasForm.length === 0) {
      ui.lineasForm.replaceChildren(el("tr", null, el("td", { colspan: 6 }, "Agrega al menos un servicio o repuesto (puedes hacerlo después).")));
      ui.subtotalForm.textContent = "";
      return;
    }
    ui.lineasForm.replaceChildren(...lineasForm.map((l, indice) =>
      el("tr", null,
        el("td", null, l.servicioId ? "Servicio" : "Repuesto"),
        el("td", null, l.descripcion),
        el("td", null, l.cantidad),
        el("td", null, dinero(l.precioUnitario), l.estimado ? el("small", null, " (estimado)") : null),
        el("td", null, dinero(l.cantidad * l.precioUnitario)),
        el("td", null, boton("Quitar", "peligro", () => { lineasForm.splice(indice, 1); pintarLineasForm(); })))));

    const subtotal = lineasForm.reduce((suma, l) => suma + l.cantidad * l.precioUnitario, 0);
    const hayEstimados = lineasForm.some((l) => l.estimado);
    ui.subtotalForm.replaceChildren(
      "Subtotal ", el("b", null, dinero(subtotal)),
      hayEstimados ? el("small", null, " · el precio final de las líneas nuevas lo fija el sistema al guardar") : null);
  }

  function invalido(campo, texto) {
    avisar(texto, true);
    campo.focus();
  }

  async function guardar(evento) {
    evento.preventDefault();
    const vehiculoId = Number(campos.vehiculoId.value);
    const km = Number(campos.kmIngreso.value);
    const mecanico = campos.mecanicoId.value.trim();
    const problema = campos.problema.value.trim();

    if (!vehiculoId) return invalido(campos.vehiculoId, "Elige el vehículo.");
    if (campos.kmIngreso.value === "" || !Number.isInteger(km) || km < 0)
      return invalido(campos.kmIngreso, "El kilometraje debe ser un número entero de 0 en adelante.");
    if (mecanico && !(Number.isInteger(Number(mecanico)) && Number(mecanico) > 0))
      return invalido(campos.mecanicoId, "El id del mecánico debe ser un número entero positivo.");
    if (!problema) return invalido(campos.problema, "Describe el problema que reporta el cliente.");

    const cuerpo = {
      vehiculoId: vehiculoId,
      kmIngreso: km,
      mecanicoId: mecanico ? Number(mecanico) : null,
      problema: problema,
      lineas: lineasForm.map((l) => ({
        servicioId: l.servicioId, repuestoId: l.repuestoId, cantidad: l.cantidad, descripcion: l.descripcion
      }))
    };

    const botonGuardar = ui.form.querySelector('[type="submit"]');
    botonGuardar.disabled = true;
    try {
      let id = editandoId;
      let mensaje;
      if (editandoId) {
        await enviar("/ordenes/" + editandoId, "PUT", cuerpo);
        mensaje = "Orden #" + id + " guardada.";
      } else {
        const creada = await enviar("/ordenes", "POST", cuerpo);
        id = creada && creada.id;
        mensaje = id ? "Orden #" + id + " creada como recibida." : "Orden creada.";
      }
      cerrarFormulario();
      await refrescar(id, mensaje);
    } catch (error) {
      avisar(error.message, true);
    } finally {
      botonGuardar.disabled = false;
    }
  }


  function iniciar() {
    if (typeof exigirSesion === "function") exigirSesion();
    if (!puede("ordenes.ver")) {
      avisar("No tienes permiso para ver las órdenes.", true);
      return;
    }

    ui.nueva.hidden = !puede("ordenes.crear");
    ui.nueva.addEventListener("click", () => abrirFormulario(null));
    ui.form.addEventListener("submit", guardar);
    $('[data-accion="cancelar"]').addEventListener("click", () => { cerrarFormulario(); avisar(""); });
    $('[data-accion="agregar-linea"]').addEventListener("click", agregarLinea);
    ui.tipoLinea.addEventListener("change", llenarItems);
    campos.vehiculoId.addEventListener("change", () => {
      const v = (catalogo.vehiculos || []).find((x) => x.id === Number(campos.vehiculoId.value));
      if (v && !editandoId) campos.kmIngreso.value = v.kmActual ?? "";
    });
    ui.filtro.addEventListener("change", () => cargarLista());
    ui.buscar.addEventListener("input", () => {
      clearTimeout(temporizador);
      temporizador = setTimeout(() => cargarLista(), 300);
    });

    cargarLista();
  }

  document.addEventListener("DOMContentLoaded", iniciar);
})();
