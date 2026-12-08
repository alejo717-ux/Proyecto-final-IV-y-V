// =========================================================
// AutoTaller Pro · bitacora.js (E1)
// Carga y muestra #seccion-bitacora desde GET /api/bitacora
// =========================================================

async function cargarBitacora() {
  const lista = document.getElementById("lista-bitacora");
  if (!lista) return;

  if (!tienePermiso("bitacora.ver")) {
    lista.innerHTML = "<p style='padding:18px;color:#777;font-size:13px;'>No tienes permiso para ver la bitácora.</p>";
    return;
  }

  try {
    const datos = await peticion("/bitacora?top=15");
    if (!Array.isArray(datos) || datos.length === 0) {
      lista.innerHTML = "<p style='padding:18px;color:#777;font-size:13px;'>No hay movimientos registrados.</p>";
      return;
    }

    lista.innerHTML = datos.map(function (item) {
      const usuario = item.usuarioLogin || "Sistema";
      const iniciales = usuario.substring(0, 2).toUpperCase();
      const fecha = item.fecha ? new Date(item.fecha).toLocaleString("es-PA") : "";
      const accion = item.accion || "";
      const entidad = item.entidad ? " · " + item.entidad : "";

      return (
        '<div class="item-bitacora">' +
          '<span class="avatar-mini">' + iniciales + "</span>" +
          "<div>" +
            "<b>" + usuario + "</b>" +
            "<p>" + accion + entidad + "</p>" +
          "</div>" +
          "<small>" + fecha + "</small>" +
        "</div>"
      );
    }).join("");
  } catch (error) {
    lista.innerHTML = "<p style='padding:18px;color:#d62828;font-size:13px;'>" + error.message + "</p>";
  }
}

document.addEventListener("DOMContentLoaded", cargarBitacora);