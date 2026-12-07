// =========================================================
// AutoTaller Pro · peticiones.js  (E1)
// Estilo Chirú: un solo lugar para fetch + mensajes HTTP
// =========================================================

const mensajesHttp = {
  401: "Tu sesión expiró o no estás autenticado. Vuelve a iniciar sesión.",
  403: "No tienes permiso para realizar esta acción.",
  404: "No se encontró el recurso solicitado.",
  409: "Ya existe un registro con esos datos.",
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
    const mensaje = mensajesHttp[respuesta.status] || "Ocurrió un error inesperado.";
    throw new Error(mensaje);
  }

  // 204 No Content
  if (respuesta.status === 204) {
    return null;
  }

  // Si es un archivo (CSV)
  const tipo = respuesta.headers.get("content-type") || "";
  if (tipo.includes("text/csv") || tipo.includes("application/octet-stream")) {
    return await respuesta.blob();
  }

  return await respuesta.json();
}