// ============================================================================
// AutoTaller Pro · repuestos.js (E3)
// CRUD de repuestos contra la API en C#:
//   GET    /api/repuestos?q=&bajos=    consultar   -> 200
//   POST   /api/repuestos              crear       -> 201 | 409 | 422
//   PUT    /api/repuestos/{id}         actualizar  -> 204 | 404 | 409 | 422
//   DELETE /api/repuestos/{id}         baja lógica -> 204 | 404
// ============================================================================
import { peticion, feedback, tienePermiso, formatearDinero } from "./inventario-comun.js";

const $ = (id) => document.getElementById(id);

const CAMPOS = ["codigo", "nombre", "descripcion", "costo", "margenPct", "stock", "stockMinimo"];

let repuestos = [];        // última lista recibida de la API
let editandoId = null;     // null = creando; número = editando ese id
let iniciado = false;
let temporizadorBusqueda = null;

export function iniciarRepuestos() {
    if (!iniciado) {
        registrarEventos();
        iniciado = true;
    }
    $("btn-nuevo").hidden = !tienePermiso("repuestos.crear");
    listarRepuestos();
}

function registrarEventos() {
    $("btn-nuevo").addEventListener("click", () => abrirFormulario(null));
    $("btn-refrescar").addEventListener("click", listarRepuestos);
    $("solo-bajos").addEventListener("change", listarRepuestos);

    // Búsqueda con espera de 300 ms tras la última tecla (debounce)
    $("busqueda").addEventListener("input", () => {
        clearTimeout(temporizadorBusqueda);
        temporizadorBusqueda = setTimeout(listarRepuestos, 300);
    });

    $("form-repuesto").addEventListener("submit", guardarRepuesto);

    // Al corregir un campo se quita su mensaje de error
    $("form-repuesto").addEventListener("input", (evento) => {
        const campo = evento.target.name;
        if (!CAMPOS.includes(campo)) return;
        evento.target.removeAttribute("aria-invalid");
        $(`error-${campo}`).textContent = "";
    });
    $("btn-cancelar").addEventListener("click", () => $("dialogo-repuesto").close());
    $("costo").addEventListener("input", actualizarPrecioEstimado);
    $("margenPct").addEventListener("input", actualizarPrecioEstimado);
}

// ---------------------------------------------------------------------------
// Consultar (GET)
// ---------------------------------------------------------------------------
export async function listarRepuestos() {
    const estado = $("estado-repuestos");
    const botonRefrescar = $("btn-refrescar");

    feedback(estado, "Cargando repuestos...", "info");
    botonRefrescar.disabled = true;

    try {
        const parametros = new URLSearchParams();
        const texto = $("busqueda").value.trim();
        if (texto) parametros.set("q", texto);
        if ($("solo-bajos").checked) parametros.set("bajos", "true");

        const consulta = parametros.toString();
        const data = await peticion(`/repuestos${consulta ? `?${consulta}` : ""}`);

        if (!Array.isArray(data)) {
            throw new Error("La respuesta de la API no es una lista de repuestos.");
        }

        repuestos = data;
        mostrarRepuestos(repuestos);

        const bajos = repuestos.filter((r) => r.stockBajo).length;
        feedback(estado,
            `${repuestos.length} repuesto(s) cargado(s)` + (bajos ? ` · ${bajos} con stock bajo.` : "."),
            "exito");
    } catch (error) {
        console.error("Error al listar repuestos:", error);
        feedback(estado, `No se pudieron cargar los repuestos. ${error.message}`, "error");
    } finally {
        botonRefrescar.disabled = false;
    }
}

function mostrarRepuestos(lista) {
    const puedeEditar = tienePermiso("repuestos.editar");
    const puedeEliminar = tienePermiso("repuestos.eliminar");

    const filas = lista.map((r) => {
        const fila = document.createElement("tr");
        if (r.stockBajo) fila.classList.add("fila--alerta");

        const codigo = document.createElement("th");
        codigo.scope = "row";
        codigo.dataset.etiqueta = "Código";
        codigo.textContent = r.codigo;

        const nombre = celda("Nombre", r.nombre);
        if (r.descripcion) nombre.title = r.descripcion;

        const stock = celda("Stock", "", "num");
        const valorStock = document.createElement("span");
        valorStock.textContent = String(r.stock);
        if (r.stockBajo) {
            const insignia = document.createElement("span");
            insignia.className = "insignia insignia--peligro";
            insignia.textContent = r.stock === 0 ? "Agotado" : "Bajo";
            valorStock.append(" ", insignia);
        }
        stock.appendChild(valorStock);

        const acciones = document.createElement("td");
        acciones.dataset.etiqueta = "Acciones";
        acciones.className = "acciones";

        if (puedeEditar) {
            const editar = boton("Editar", "boton boton--secundario boton--chico");
            editar.addEventListener("click", () => abrirFormulario(r));
            acciones.appendChild(editar);
        }
        if (puedeEliminar) {
            const eliminar = boton("Eliminar", "boton boton--peligro boton--chico");
            eliminar.addEventListener("click", () => eliminarRepuesto(r, eliminar));
            acciones.appendChild(eliminar);
        }
        if (!puedeEditar && !puedeEliminar) acciones.textContent = "Solo lectura";

        fila.append(
            codigo,
            nombre,
            celda("Costo", formatearDinero(r.costo), "num"),
            celda("Margen", `${Number(r.margenPct).toFixed(2)} %`, "num"),
            celda("Precio venta", formatearDinero(r.precioVenta), "num"),
            stock,
            celda("Mínimo", String(r.stockMinimo), "num"),
            acciones
        );
        return fila;
    });

    $("filas-repuestos").replaceChildren(...filas);
    $("contenedor-tabla").hidden = filas.length === 0;
    $("sin-repuestos").hidden = filas.length !== 0;
}

function celda(etiqueta, texto, clase = "") {
    const td = document.createElement("td");
    td.dataset.etiqueta = etiqueta;   // en el teléfono la fila se ve como tarjeta
    td.textContent = texto;           // textContent: nunca se interpreta como HTML
    if (clase) td.className = clase;
    return td;
}

function boton(texto, clase) {
    const b = document.createElement("button");
    b.type = "button";
    b.className = clase;
    b.textContent = texto;
    return b;
}

// ---------------------------------------------------------------------------
// Crear (POST) y actualizar (PUT)
// ---------------------------------------------------------------------------
function abrirFormulario(repuesto) {
    const formulario = $("form-repuesto");
    formulario.reset();
    limpiarErrores();
    feedback($("estado-formulario"), "");

    editandoId = repuesto ? repuesto.id : null;
    $("titulo-dialogo").textContent = repuesto ? `Editar repuesto ${repuesto.codigo}` : "Nuevo repuesto";

    if (repuesto) {
        for (const campo of CAMPOS) {
            formulario.elements[campo].value = repuesto[campo] ?? "";
        }
    }

    actualizarPrecioEstimado();
    $("dialogo-repuesto").showModal();
    $("codigo").focus();
}

async function guardarRepuesto(evento) {
    evento.preventDefault();
    const formulario = evento.target;
    const estado = $("estado-formulario");
    const botonGuardar = $("btn-guardar");

    limpiarErrores();

    // 1) Reglas propias con un mensaje claro por campo (las mismas que pide la API).
    //    El HTML también trae required, min, max y pattern como primera barrera.
    const datos = leerFormulario(formulario);
    const errores = validar(datos, formulario);

    if (Object.keys(errores).length > 0) {
        marcarErrores(errores);
        feedback(estado, "Revisa los campos marcados en rojo.", "error");
        return;
    }

    // 2) Envío a la API (se deshabilita el botón para evitar doble clic)
    botonGuardar.disabled = true;
    feedback(estado, editandoId ? "Guardando cambios..." : "Registrando repuesto...", "info");

    try {
        if (editandoId) {
            await peticion(`/repuestos/${editandoId}`, { method: "PUT", body: datos });   // 204
        } else {
            await peticion("/repuestos", { method: "POST", body: datos });                // 201
        }

        const mensaje = editandoId
            ? `Repuesto ${datos.codigo} actualizado correctamente.`
            : `Repuesto ${datos.codigo} registrado correctamente.`;

        $("dialogo-repuesto").close();
        formulario.reset();

        // Se vuelve a consultar para comprobar que el cambio quedó guardado
        await listarRepuestos();
        feedback($("estado-repuestos"), `${mensaje} La lista se actualizó desde la API.`, "exito");
        window.dispatchEvent(new CustomEvent("taller:inventario-cambio"));
    } catch (error) {
        console.error("Error al guardar repuesto:", error);
        // 422: la API indica qué campos fallaron; 409: código repetido
        const erroresApi = {};
        for (const [campo, mensajes] of Object.entries(error.errores ?? {})) {
            erroresApi[campo] = Array.isArray(mensajes) ? mensajes.join(" ") : String(mensajes);
        }
        if (error.status === 409) erroresApi.codigo = "Ya existe un repuesto con ese código.";
        marcarErrores(erroresApi);
        feedback(estado, error.message, "error");
    } finally {
        botonGuardar.disabled = false;
    }
}

function leerFormulario(formulario) {
    const f = new FormData(formulario);
    const descripcion = String(f.get("descripcion") ?? "").trim();
    return {
        codigo: String(f.get("codigo") ?? "").trim().toUpperCase(),
        nombre: String(f.get("nombre") ?? "").trim(),
        descripcion: descripcion || null,
        costo: Number(f.get("costo")),
        margenPct: Number(f.get("margenPct")),
        stock: Number(f.get("stock")),
        stockMinimo: Number(f.get("stockMinimo"))
    };
}

function validar(d, formulario) {
    const errores = {};
    const vacio = (campo) => String(formulario.elements[campo].value).trim() === "";

    if (!d.codigo) errores.codigo = "El código es obligatorio.";
    else if (d.codigo.length > 30) errores.codigo = "El código no puede superar 30 caracteres.";
    else if (!/^[A-Z0-9-]+$/.test(d.codigo)) errores.codigo = "Usa solo letras, números y guiones (ej.: REP-013).";

    if (!d.nombre) errores.nombre = "El nombre es obligatorio.";
    else if (d.nombre.length < 3 || d.nombre.length > 100) errores.nombre = "El nombre debe tener entre 3 y 100 caracteres.";

    if (d.descripcion && d.descripcion.length > 250) errores.descripcion = "La descripción no puede superar 250 caracteres.";

    if (vacio("costo")) errores.costo = "El costo es obligatorio.";
    else if (!Number.isFinite(d.costo) || d.costo < 0) errores.costo = "El costo debe ser un número igual o mayor que 0.";
    if (vacio("margenPct")) errores.margenPct = "El margen es obligatorio.";
    else if (!Number.isFinite(d.margenPct) || d.margenPct < 0 || d.margenPct > 500) errores.margenPct = "El margen debe estar entre 0 y 500 %.";
    if (vacio("stock")) errores.stock = "El stock es obligatorio.";
    else if (!Number.isInteger(d.stock) || d.stock < 0) errores.stock = "El stock debe ser un número entero igual o mayor que 0.";
    if (vacio("stockMinimo")) errores.stockMinimo = "El stock mínimo es obligatorio.";
    else if (!Number.isInteger(d.stockMinimo) || d.stockMinimo < 0) errores.stockMinimo = "El stock mínimo debe ser un entero igual o mayor que 0.";

    return errores;
}

function marcarErrores(errores) {
    for (const [campo, mensaje] of Object.entries(errores)) {
        const control = $("form-repuesto").elements[campo];
        const texto = $(`error-${campo}`);
        if (control) control.setAttribute("aria-invalid", "true");
        if (texto) texto.textContent = mensaje;
    }
    const primero = CAMPOS.find((c) => errores[c]);
    if (primero) $("form-repuesto").elements[primero].focus();
}

function limpiarErrores() {
    for (const campo of CAMPOS) {
        $("form-repuesto").elements[campo].removeAttribute("aria-invalid");
        $(`error-${campo}`).textContent = "";
    }
}

function actualizarPrecioEstimado() {
    const costo = Number($("costo").value) || 0;
    const margen = Number($("margenPct").value) || 0;
    $("precio-estimado").textContent = formatearDinero(costo * (1 + margen / 100));
}

// ---------------------------------------------------------------------------
// Eliminar (DELETE = baja lógica)
// ---------------------------------------------------------------------------
async function eliminarRepuesto(repuesto, botonEliminar) {
    const confirmado = window.confirm(
        `¿Dar de baja el repuesto ${repuesto.codigo} · ${repuesto.nombre}?\nDejará de aparecer en el inventario.`);
    if (!confirmado) return;

    const estado = $("estado-repuestos");
    botonEliminar.disabled = true;
    feedback(estado, `Dando de baja ${repuesto.codigo}...`, "info");

    try {
        await peticion(`/repuestos/${repuesto.id}`, { method: "DELETE" });   // 204
        await listarRepuestos();
        feedback(estado, `Repuesto ${repuesto.codigo} dado de baja. La lista se actualizó desde la API.`, "exito");
        window.dispatchEvent(new CustomEvent("taller:inventario-cambio"));
    } catch (error) {
        console.error("Error al eliminar repuesto:", error);
        feedback(estado, `No se pudo dar de baja ${repuesto.codigo}. ${error.message}`, "error");
        botonEliminar.disabled = false;
    }
}
