// =========================================================
// AutoTaller Pro · alertas.js  (E3)
// Pinta #seccion-alertas y la campana · botón Marcar leída
// =========================================================

function iconoAlerta(tipo) {
  const t = String(tipo || "").toUpperCase();
  if (t.indexOf("STOCK") >= 0) return "📦";
  if (t.indexOf("ORDEN") >= 0 || t.indexOf("ATRAS") >= 0) return "⏰";
  if (t.indexOf("MANT") >= 0) return "🚗";
  return "🔔";
}

function actualizarContadoresAlertas(cantidad) {
  const badge = document.getElementById("badge-campana");
  const badgePend = document.getElementById("badge-pendientes");
  const contador = document.getElementById("contador-alertas");

  if (badge) {
    badge.textContent = cantidad;
    badge.style.display = cantidad > 0 ? "grid" : "none";
  }
  if (badgePend) {
    badgePend.textContent = cantidad + " pendientes";
  }
  if (contador) {
    contador.textContent = cantidad;
  }
}

function pintarItemAlerta(alerta, paraCampana) {
  const id = alerta.id || "";
  const titulo = alerta.titulo || alerta.tipo || "Alerta";
  const detalle = alerta.mensaje || alerta.detalle || "";
  const hace = alerta.hace || alerta.tiempo || "";
  const icono = iconoAlerta(alerta.tipo);

  if (paraCampana) {
    return (
      '<div class="item-campana" data-id="' + id + '">' +
        '<span class="icono-alerta-mini">' + icono + "</span>" +
        "<div>" +
          "<b>" + titulo + "</b>" +
          "<p>" + detalle + "</p>" +
          (hace ? "<small>" + hace + "</small>" : "") +
        "</div>" +
        '<button type="button" class="boton-atender-campana" data-id="' + id + '">Marcar leída</button>' +
      "</div>"
    );
  }

  return (
    '<div class="item-alerta" data-id="' + id + '">' +
      '<span class="icono-alerta">' + icono + "</span>" +
      "<div>" +
        "<b>" + titulo + "</b>" +
        "<p>" + detalle + "</p>" +
        (hace ? "<small>" + hace + "</small>" : "") +
      "</div>" +
      '<button type="button" class="boton-atender" data-id="' + id + '">Marcar leída</button>' +
    "</div>"
  );
}

async function marcarAlertaLeida(id) {
  if (!id) return;
  try {
    // Ruta típica LITE-2; si E3 expone otra, se cambia solo aquí
    await peticion("/alertas/" + id + "/leer", { method: "POST" });
    if (typeof mostrarToast === "function") {
      mostrarToast("Alerta marcada como leída.");
    }
    cargarAlertas();
  } catch (error) {
    // fallback por si el endpoint es /atender
    try {
      await peticion("/alertas/" + id + "/atender", { method: "POST" });
      if (typeof mostrarToast === "function") {
        mostrarToast("Alerta marcada como leída.");
      }
      cargarAlertas();
    } catch (error2) {
      alert(error2.message || error.message || "No se pudo marcar la alerta.");
    }
  }
}

async function cargarAlertas() {
  const listaPagina = document.getElementById("lista-alertas");
  const itemsCampana = document.getElementById("items-campana");

  // Si no hay ninguno de los dos contenedores, no hace nada
  if (!listaPagina && !itemsCampana) return;

  try {
    const datos = await peticion("/alertas?soloActivas=true");
    const lista = Array.isArray(datos) ? datos : [];

    actualizarContadoresAlertas(lista.length);

    if (listaPagina) {
      if (lista.length === 0) {
        listaPagina.innerHTML =
          "<p style='padding:18px;color:#777;font-size:13px;'>No hay alertas pendientes.</p>";
      } else {
        listaPagina.innerHTML = lista
          .map(function (a) { return pintarItemAlerta(a, false); })
          .join("");

        listaPagina.querySelectorAll(".boton-atender").forEach(function (boton) {
          boton.addEventListener("click", function () {
            marcarAlertaLeida(boton.getAttribute("data-id"));
          });
        });
      }
    }

    if (itemsCampana) {
      if (lista.length === 0) {
        itemsCampana.innerHTML =
          "<p style='padding:14px;font-size:12px;color:#777;'>No hay alertas pendientes.</p>";
      } else {
        itemsCampana.innerHTML = lista
          .map(function (a) { return pintarItemAlerta(a, true); })
          .join("");

        itemsCampana.querySelectorAll(".boton-atender-campana").forEach(function (boton) {
          boton.addEventListener("click", function (evento) {
            evento.stopPropagation();
            marcarAlertaLeida(boton.getAttribute("data-id"));
          });
        });
      }
    }
  } catch (error) {
    console.error("Error al cargar alertas:", error);
    if (listaPagina) {
      listaPagina.innerHTML =
        "<p style='padding:18px;color:#d62828;font-size:13px;'>" +
        (error.message || "No se pudieron cargar las alertas.") +
        "</p>";
    }
  }
}

function iniciarAlertas() {
  if (!obtenerSesion()) return;

  cargarAlertas();
  // Revisión automática cada 60 segundos
  setInterval(cargarAlertas, 60000);
}

document.addEventListener("DOMContentLoaded", iniciarAlertas);