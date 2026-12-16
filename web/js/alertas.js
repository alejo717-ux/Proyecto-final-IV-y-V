// =========================================================
// AutoTaller Pro · alertas.js (E3)
// Carga alertas desde GET /api/alertas y marca leída en PATCH /api/alertas/{id}/leida
// =========================================================

let intervaloAlertas = null;

function iconoAlerta(tipo) {
  const t = String(tipo || "").toUpperCase();
  if (t.includes("STOCK")) return "📦";
  if (t.includes("ORDEN") || t.includes("ATRAS")) return "⏰";
  if (t.includes("MANT")) return "🚗";
  return "🔔";
}

function esPendiente(alerta) {
  if (!alerta) return false;
  if (alerta.leida === true) return false;
  const estado = String(alerta.estado || "").toUpperCase();
  return estado !== "LEIDA" && estado !== "ATENDIDA" && estado !== "RESUELTA";
}

function actualizarContadores(cantidad) {
  const badge = document.getElementById("badge-campana");
  const badgePend = document.getElementById("badge-pendientes");
  const contador = document.getElementById("contador-alertas");

  if (badge) {
    badge.textContent = String(cantidad);
    badge.style.display = cantidad > 0 ? "grid" : "none";
  }
  if (badgePend) {
    badgePend.textContent = cantidad + " pendientes";
  }
  if (contador) {
    contador.textContent = String(cantidad);
  }
}

function crearElementoAlerta(alerta, esCampana) {
  const id = alerta.id;
  const tipo = alerta.tipo || "ALERTA";
  const titulo = alerta.titulo || tipo;
  const detalle = alerta.mensaje || alerta.detalle || "";
  const fecha = alerta.creadoEn ? new Date(alerta.creadoEn).toLocaleString("es-PA") : "";

  const contenedor = document.createElement("div");
  contenedor.className = esCampana ? "item-campana" : "item-alerta";
  contenedor.dataset.id = String(id);

  const icono = document.createElement("span");
  icono.className = esCampana ? "icono-alerta-mini" : "icono-alerta";
  icono.textContent = iconoAlerta(tipo);

  const info = document.createElement("div");
  const b = document.createElement("b");
  b.textContent = titulo;
  const p = document.createElement("p");
  p.textContent = detalle;
  info.appendChild(b);
  info.appendChild(p);

  if (fecha) {
    const small = document.createElement("small");
    small.textContent = fecha;
    info.appendChild(small);
  }

  const boton = document.createElement("button");
  boton.type = "button";
  boton.className = esCampana ? "boton-atender-campana" : "boton-atender";
  boton.textContent = "Marcar leída";
  boton.addEventListener("click", function (evento) {
    if (esCampana) evento.stopPropagation();
    marcarComoLeida(id, boton);
  });

  contenedor.appendChild(icono);
  contenedor.appendChild(info);
  contenedor.appendChild(boton);

  return contenedor;
}

function removerAlertaVisual(id) {
  document
    .querySelectorAll('.item-alerta[data-id="' + id + '"], .item-campana[data-id="' + id + '"]')
    .forEach(function (elemento) {
      elemento.remove();
    });

  const idsRestantes = new Set();
  document
    .querySelectorAll(".item-alerta[data-id], .item-campana[data-id]")
    .forEach(function (elemento) {
      idsRestantes.add(elemento.dataset.id);
    });
  actualizarContadores(idsRestantes.size);

  const listaPagina = document.getElementById("lista-alertas");
  if (listaPagina && listaPagina.querySelectorAll(".item-alerta").length === 0) {
    listaPagina.innerHTML = "<p style='padding:18px;color:#777;font-size:13px;'>No hay alertas pendientes.</p>";
  }

  const itemsCampana = document.getElementById("items-campana");
  if (itemsCampana && itemsCampana.querySelectorAll(".item-campana").length === 0) {
    itemsCampana.innerHTML = "<p style='padding:14px;font-size:12px;color:#777;'>No hay alertas pendientes.</p>";
  }
}

async function marcarComoLeida(id, boton) {
  if (!id) return;

  if (boton) boton.disabled = true;

  try {
    await peticion("/alertas/" + id + "/leida", { method: "PATCH" });
    removerAlertaVisual(id);

    if (typeof mostrarToast === "function") {
      mostrarToast("Alerta marcada como leída.");
    }
  } catch (error) {
    if (boton) boton.disabled = false;
    const msg = error.message || "No se pudo marcar la alerta como leída.";
    if (typeof mostrarError === "function") {
      mostrarError(msg);
    } else if (typeof mostrarToast === "function") {
      mostrarToast(msg, true);
    }
  }
}

async function cargarAlertas() {
  const listaPagina = document.getElementById("lista-alertas");
  const itemsCampana = document.getElementById("items-campana");

  if (!listaPagina && !itemsCampana) return;
  if (!tienePermiso("alertas.ver")) return;

  try {
    const datos = await peticion("/alertas");
    const pendientes = (Array.isArray(datos) ? datos : []).filter(esPendiente);

    actualizarContadores(pendientes.length);

    if (listaPagina) {
      if (pendientes.length === 0) {
        listaPagina.innerHTML = "<p style='padding:18px;color:#777;font-size:13px;'>No hay alertas pendientes.</p>";
      } else {
        listaPagina.replaceChildren(...pendientes.map(function (a) {
          return crearElementoAlerta(a, false);
        }));
      }
    }

    if (itemsCampana) {
      if (pendientes.length === 0) {
        itemsCampana.innerHTML = "<p style='padding:14px;font-size:12px;color:#777;'>No hay alertas pendientes.</p>";
      } else {
        itemsCampana.replaceChildren(...pendientes.map(function (a) {
          return crearElementoAlerta(a, true);
        }));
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
  if (!intervaloAlertas) {
    intervaloAlertas = setInterval(cargarAlertas, 60000);
  }
}

document.addEventListener("DOMContentLoaded", iniciarAlertas);