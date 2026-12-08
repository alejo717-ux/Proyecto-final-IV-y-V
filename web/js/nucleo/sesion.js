// =========================================================
// AutoTaller Pro · sesion.js (E1)
// Manejo de sesión, token JWT y permisos en sessionStorage
// =========================================================

const CLAVE_SESION = "sesionAutoTaller";

function guardarSesion(datos) {
  let sesionNormalizada = datos;

  if (datos && datos.usuario && typeof datos.usuario === "object") {
    sesionNormalizada = {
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

  sessionStorage.setItem(CLAVE_SESION, JSON.stringify(sesionNormalizada));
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
  } catch (error) {
    console.error("Error al leer la sesión:", error);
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

  return sesion.permisos.some(function (item) {
    return String(item).toLowerCase() === String(permiso).toLowerCase();
  });
}