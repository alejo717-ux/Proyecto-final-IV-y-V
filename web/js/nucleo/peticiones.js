// =========================================================
// AutoTaller Pro · peticiones.js (E1)
// Consumo centralizado de fetch con token JWT y códigos HTTP
// =========================================================

const mensajesHttp = {
  400: "La solicitud enviada no es válida.",
  401: "Tu sesión expiró o no estás autenticado. Vuelve a iniciar sesión.",
  403: "No tienes permiso para realizar esta acción.",
  404: "No se encontró el recurso solicitado.",
  409: "Ya existe un registro con esos datos o hay un conflicto.",
  422: "Los datos enviados no son válidos.",
  500: "Error interno del servidor. Intenta más tarde."
};

async function peticion(ruta, opciones = {}) {
  const token = obtenerToken();

  const cabeceras = {
    "Content-Type": "application/json",
    ...(opciones.headers || {})
  };

  if (token) {
    cabeceras["Authorization"] = "Bearer " + token;
  }

  const respuesta = await fetch(API_BASE + ruta, {
    ...opciones,
    headers: cabeceras
  });

  if (respuesta.status === 401) {
    cerrarSesion();
    throw new Error(mensajesHttp[401]);
  }

  if (!respuesta.ok) {
    let detalle = mensajesHttp[respuesta.status] || "Ocurrió un error inesperado.";
    try {
      const errorJson = await respuesta.clone().json();
      if (errorJson && errorJson.detail) {
        detalle = errorJson.detail;
      }
    } catch {
      // Si la respuesta no es JSON, se mantiene el mensaje por código HTTP
    }
    throw new Error(detalle);
  }

  if (respuesta.status === 204) {
    return null;
  }

  const tipoContenido = respuesta.headers.get("content-type") || "";
  if (tipoContenido.includes("text/csv") || tipoContenido.includes("application/octet-stream")) {
    return await respuesta.blob();
  }

  return await respuesta.json();
}