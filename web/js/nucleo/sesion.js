// =========================================================
// AutoTaller Pro · sesion.js  (E1 · núcleo compartido)
// Compatible con LoginResponseDto del backend C#
// =========================================================

const CLAVE_SESION = "sesionAutoTaller";

function guardarSesion(datos) {
  // datos puede venir ya normalizado desde login.js
  // o como respuesta cruda: { token, expiraEn, usuario: {...} }
  let normalizada = datos;

  if (datos && datos.usuario && typeof datos.usuario === "object") {
    normalizada = {
      token: datos.token,
      expiraEn: datos.expiraEn,
      usuario: datos.usuario.usuarioLogin,
      nombre: datos.usuario.nombreCompleto,
      correo: datos.usuario.correo,
      rol: datos.usuario.rolCodigo,
      rolNombre: datos.usuario.rolNombre,
      permisos: Array.isArray(datos.usuario.permisos) ? datos.usuario.permisos : []
    };
  }

  sessionStorage.setItem(CLAVE_SESION, JSON.stringify(normalizada));
}

function obtenerSesion() {
  const texto = sessionStorage.getItem(CLAVE_SESION);
  if (!texto) return null;
  try {
    const sesion = JSON.parse(texto);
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
    return String(p).toLowerCase() === String(permiso).toLowerCase();
  });
}