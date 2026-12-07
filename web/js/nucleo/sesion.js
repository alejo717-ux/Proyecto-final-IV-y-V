// =========================================================
// AutoTaller Pro · sesion.js  (E1)
// =========================================================

const CLAVE_SESION = "sesionAutoTaller";

function guardarSesion(datos) {
  sessionStorage.setItem(CLAVE_SESION, JSON.stringify(datos));
}

function obtenerSesion() {
  const texto = sessionStorage.getItem(CLAVE_SESION);
  if (!texto) return null;
  try {
    return JSON.parse(texto);
  } catch {
    return null;
  }
}

function cerrarSesion() {
  sessionStorage.removeItem(CLAVE_SESION);
  window.location.href = "index.html";
}

function exigirSesion() {
  const sesion = obtenerSesion();
  if (!sesion || !sesion.token) {
    window.location.href = "index.html";
    return null;
  }
  return sesion;
}

function obtenerToken() {
  const sesion = obtenerSesion();
  return sesion ? sesion.token : null;
}

function tienePermiso(permiso) {
  const sesion = obtenerSesion();
  if (!sesion || !Array.isArray(sesion.permisos)) return false;
  return sesion.permisos.some(function (p) {
    return p.toLowerCase() === permiso.toLowerCase();
  });
}