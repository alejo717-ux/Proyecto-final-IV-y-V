// ============================================================================
// AutoTaller Pro · alertas.js (E3)
//   GET   /api/alertas             ejecuta el motor y devuelve las no leídas -> 200
//   PATCH /api/alertas/{id}/leida  marca una alerta como leída              -> 204 | 404
// La campana consulta cada 60 s con setInterval y se detiene con clearInterval.
// ============================================================================
import { peticion, feedback, tienePermiso } from "./inventario-comun.js";

const $ = (id) => document.getElementById(id);
const INTERVALO_MS = 60000;

const etiquetasTipo = {
    STOCK_BAJO: "Stock bajo",
    MANTENIMIENTO_PROXIMO: "Mantenimiento próximo"
};

let intervalo = null;
let iniciado = false;

export function iniciarAlertas() {
    if (!iniciado) {
        $("btn-refrescar-alertas").addEventListener("click", cargarAlertas);
        // Si cambia el inventario (crear, editar, eliminar) se revisa al instante
        window.addEventListener("taller:inventario-cambio", cargarAlertas);
        iniciado = true;
    }
    detenerAlertas();
    cargarAlertas();
    intervalo = setInterval(cargarAlertas, INTERVALO_MS);
}

export function detenerAlertas() {
    clearInterval(intervalo);
    intervalo = null;
}

async function cargarAlertas() {
    const estado = $("estado-alertas");

    try {
        const data = await peticion("/alertas");
        if (!Array.isArray(data)) throw new Error("La respuesta de la API no es una lista de alertas.");

        mostrarAlertas(data);
        feedback(estado, `Última revisión: ${new Date().toLocaleTimeString("es-PA")}`, "info");
    } catch (error) {
        console.error("Error al cargar alertas:", error);
        feedback(estado, `No se pudieron revisar las alertas. ${error.message}`, "error");
    }
}

function mostrarAlertas(alertas) {
    const puedeMarcar = tienePermiso("alertas.marcar_leida");

    const elementos = alertas.map((a) => {
        const item = document.createElement("li");
        item.className = `alerta alerta--${a.tipo === "STOCK_BAJO" ? "stock" : "mantenimiento"}`;

        const cuerpo = document.createElement("div");

        const tipo = document.createElement("span");
        tipo.className = "insignia";
        tipo.textContent = etiquetasTipo[a.tipo] ?? a.tipo;

        const mensaje = document.createElement("p");
        mensaje.className = "alerta__mensaje";
        mensaje.textContent = a.mensaje;

        const fecha = document.createElement("small");
        fecha.className = "texto-suave";
        fecha.textContent = new Date(a.creadoEn).toLocaleString("es-PA");

        cuerpo.append(tipo, mensaje, fecha);
        item.appendChild(cuerpo);

        if (puedeMarcar) {
            const boton = document.createElement("button");
            boton.type = "button";
            boton.className = "boton boton--secundario boton--chico";
            boton.textContent = "Marcar leída";
            boton.addEventListener("click", () => marcarLeida(a, boton));
            item.appendChild(boton);
        }
        return item;
    });

    $("lista-alertas").replaceChildren(...elementos);
    $("sin-alertas").hidden = elementos.length !== 0;

    const contador = $("contador-alertas");
    contador.textContent = String(alertas.length);
    contador.hidden = alertas.length === 0;
}

async function marcarLeida(alerta, boton) {
    boton.disabled = true;
    try {
        await peticion(`/alertas/${alerta.id}/leida`, { method: "PATCH" });   // 204
        await cargarAlertas();
        feedback($("estado-alertas"), "Alerta marcada como leída.", "exito");
    } catch (error) {
        console.error("Error al marcar alerta:", error);
        feedback($("estado-alertas"), `No se pudo marcar la alerta. ${error.message}`, "error");
        boton.disabled = false;
    }
}

export const puedeVerAlertas = () => tienePermiso("alertas.ver");
