// ============================================================================
// AutoTaller Pro · inventario-comun.js (E3)
// Funciones compartidas por las vistas de inventario: sesión, peticiones a la
// API y mensajes. Cuando E1 suba js/nucleo/, este archivo se puede sustituir
// por peticiones.js y sesion.js sin cambiar repuestos.js ni alertas.js.
// ============================================================================

// Un solo lugar para cambiar el puerto de la API
export const API_BASE = "https://localhost:7001/api";

const CLAVE_SESION = "autotaller.sesion";
const TIEMPO_ESPERA_MS = 10000;

// ---------------------------------------------------------------------------
// Sesión (sessionStorage: se borra al cerrar la pestaña)
// ---------------------------------------------------------------------------
export function obtenerSesion() {
    try {
        const sesion = JSON.parse(sessionStorage.getItem(CLAVE_SESION));
        if (!sesion || !sesion.token) return null;

        if (sesion.expiraEn && new Date(sesion.expiraEn) <= new Date()) {
            cerrarSesion();
            return null;
        }
        return sesion;
    } catch {
        return null;
    }
}

export function guardarSesion(respuestaLogin) {
    const sesion = {
        token: respuestaLogin.token,
        expiraEn: respuestaLogin.expiraEn,
        usuario: respuestaLogin.usuario
    };
    sessionStorage.setItem(CLAVE_SESION, JSON.stringify(sesion));
}

export function cerrarSesion() {
    sessionStorage.removeItem(CLAVE_SESION);
}

// Solo oculta botones: la que decide de verdad es la API (401 / 403)
export function tienePermiso(permiso) {
    const sesion = obtenerSesion();
    return Array.isArray(sesion?.usuario?.permisos) && sesion.usuario.permisos.includes(permiso);
}

// ---------------------------------------------------------------------------
// Peticiones a la API
// ---------------------------------------------------------------------------

// Objeto como tabla de despacho: código HTTP -> mensaje para el usuario
const mensajesHttp = {
    400: "La solicitud no es válida. Revisa los datos enviados.",
    401: "Tu sesión no es válida o ya expiró. Inicia sesión de nuevo.",
    403: "No tienes permiso para realizar esta acción.",
    404: "El registro ya no existe. Actualiza la lista.",
    409: "Conflicto: ya existe un registro con ese valor o tiene datos relacionados.",
    422: "Los datos no cumplen las reglas de validación.",
    500: "Error interno del servidor. Intenta más tarde."
};

export class ApiError extends Error {
    constructor(status, mensaje, errores = {}) {
        super(mensaje);
        this.name = "ApiError";
        this.status = status;     // 0 = no hubo respuesta (API apagada, CORS, tiempo agotado)
        this.errores = errores;   // { campo: ["mensaje", ...] } cuando la API responde 422
    }
}

export async function peticion(ruta, { method = "GET", body } = {}) {
    const headers = { Accept: "application/json" };
    if (body !== undefined) headers["Content-Type"] = "application/json";

    const sesion = obtenerSesion();
    if (sesion) headers.Authorization = `Bearer ${sesion.token}`;

    const control = new AbortController();
    const temporizador = setTimeout(() => control.abort(), TIEMPO_ESPERA_MS);

    let response;
    try {
        response = await fetch(`${API_BASE}${ruta}`, {
            method,
            headers,
            body: body !== undefined ? JSON.stringify(body) : undefined,
            signal: control.signal
        });
    } catch (error) {
        // fetch solo lanza excepción cuando NO hubo respuesta (red, CORS, timeout)
        console.error(`Fallo de red en ${method} ${ruta}:`, error);
        throw new ApiError(0, error.name === "AbortError"
            ? "La API tardó demasiado en responder. Intenta de nuevo."
            : "No se pudo conectar con la API (https://localhost:7001). ¿Está encendida?");
    } finally {
        clearTimeout(temporizador);
    }

    // Un 404 o 409 NO lanza excepción por sí solo: hay que revisar response.ok
    if (!response.ok) {
        let problema = null;
        try {
            problema = await response.json();   // ProblemaApi: { title, status, detail, errores }
        } catch {
            problema = null;                    // 401/403 del JWT llegan sin cuerpo
        }

        const mensaje = problema?.detail || mensajesHttp[response.status] || `Error HTTP ${response.status}.`;

        if (response.status === 401 && ruta !== "/auth/login") {
            cerrarSesion();
            window.dispatchEvent(new CustomEvent("taller:sesion-expirada"));
        }

        throw new ApiError(response.status, mensaje, problema?.errores ?? {});
    }

    if (response.status === 204) return null;   // PUT, PATCH y DELETE correctos: sin cuerpo

    const tipo = response.headers.get("content-type") ?? "";
    return tipo.includes("json") ? response.json() : null;
}

// ---------------------------------------------------------------------------
// Mensajes en pantalla (tipo: info | exito | error)
// ---------------------------------------------------------------------------
export function feedback(elemento, mensaje, tipo = "info") {
    elemento.textContent = mensaje;
    elemento.dataset.tipo = tipo;
    elemento.hidden = !mensaje;
}

export function formatearDinero(valor) {
    return `B/. ${Number(valor).toFixed(2)}`;
}
