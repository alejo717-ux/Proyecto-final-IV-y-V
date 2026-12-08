// =========================================================
// AutoTaller Pro · reportes.js (E1)
// Pinta las tarjetas de reportes y descarga CSV con token
// =========================================================

const catalogoReportes = [
  { codigo: "clientes",   nombre: "Clientes y vehículos",    descripcion: "Directorio completo y flota registrada", icono: "👥" },
  { codigo: "inventario", nombre: "Inventario de repuestos", descripcion: "Existencias, mínimos y valorización",    icono: "📦" },
  { codigo: "ordenes",    nombre: "Órdenes por estado",      descripcion: "Filtrado por estado y rango de fechas",  icono: "📋" },
  { codigo: "ingresos",   nombre: "Reporte de ingresos",     descripcion: "Facturación y rendimiento mensual",      icono: "📈", destacada: true },
  { codigo: "auditoria",  nombre: "Auditoría / Bitácora",    descripcion: "Historial completo de actividad",        icono: "👤" }
];

function notificarError(texto) {
  if (typeof mostrarError === "function") {
    mostrarError(texto);
  } else if (typeof mostrarToast === "function") {
    mostrarToast(texto, true);
  }
}

function pintarReportes() {
  const contenedor = document.getElementById("seccion-reportes");
  if (!contenedor) return;

  contenedor.innerHTML = "";

  catalogoReportes.forEach(function (reporte) {
    const tarjeta = document.createElement("button");
    tarjeta.type = "button";
    tarjeta.className = "tarjeta-reporte" + (reporte.destacada ? " destacada" : "");
    tarjeta.innerHTML =
      '<div class="icono-reporte">' + reporte.icono + "</div>" +
      "<small>REPORTE</small>" +
      "<b>" + reporte.nombre + "</b>" +
      "<em>" + reporte.descripcion + "</em>" +
      '<span class="descarga">↓ CSV</span>';

    tarjeta.addEventListener("click", function () {
      descargarReporte(reporte.codigo);
    });

    contenedor.appendChild(tarjeta);
  });
}

async function descargarReporte(codigo) {
  try {
    const blob = await peticion("/reportes/" + codigo);
    const url = URL.createObjectURL(blob);
    const enlace = document.createElement("a");
    enlace.href = url;
    enlace.download = "reporte-" + codigo + ".csv";
    document.body.appendChild(enlace);
    enlace.click();
    enlace.remove();
    URL.revokeObjectURL(url);
  } catch (error) {
    notificarError(error.message || "No tienes permiso para descargar este reporte.");
  }
}

document.addEventListener("DOMContentLoaded", pintarReportes);