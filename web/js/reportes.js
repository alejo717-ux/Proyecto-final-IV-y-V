// js/reportes.js
const catalogoReportes = [
  { codigo: "clientes",   nombre: "Clientes y vehículos",     descripcion: "Directorio completo y flota registrada",   icono: "👥" },
  { codigo: "inventario", nombre: "Inventario de repuestos",  descripcion: "Existencias, mínimos y valorización",     icono: "📦" },
  { codigo: "ordenes",    nombre: "Órdenes por estado",       descripcion: "Filtrado por estado y rango de fechas",   icono: "📋" },
  { codigo: "ingresos",   nombre: "Reporte de ingresos",      descripcion: "Facturación y rendimiento mensual",       icono: "📈", destacada: true },
  { codigo: "auditoria",  nombre: "Auditoría / Bitácora",     descripcion: "Historial completo de actividad",         icono: "👤" }
];

function pintarReportes() {
  const contenedor = document.getElementById("seccion-reportes");
  if (!contenedor) return;
  contenedor.innerHTML = "";

  catalogoReportes.forEach(function (r) {
    const tarjeta = document.createElement("button");
    tarjeta.className = "tarjeta-reporte" + (r.destacada ? " destacada" : "");
    tarjeta.innerHTML =
      '<div class="icono-reporte">' + r.icono + '</div>' +
      '<small>REPORTE</small>' +
      '<b>' + r.nombre + '</b>' +
      '<em>' + r.descripcion + '</em>' +
      '<span class="descarga">↓ CSV</span>';
    tarjeta.addEventListener("click", function () {
      descargarReporte(r.codigo, r.nombre);
    });
    contenedor.appendChild(tarjeta);
  });
}

async function descargarReporte(codigo, nombre) {
  try {
    const blob = await peticion("/reportes/" + codigo);
    const enlace = document.createElement("a");
    enlace.href = URL.createObjectURL(blob);
    enlace.download = "reporte-" + codigo + ".csv";
    enlace.click();
    URL.revokeObjectURL(enlace.href);
  } catch (error) {
    alert(error.message);
  }
}

document.addEventListener("DOMContentLoaded", pintarReportes);