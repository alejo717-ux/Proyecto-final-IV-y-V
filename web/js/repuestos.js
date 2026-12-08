// ============================================================================
// AutoTaller Pro · repuestos.js (E3)
// CRUD de repuestos contra la API en C#:
//   GET    /api/repuestos?q=&bajos=    consultar   -> 200
//   POST   /api/repuestos              crear       -> 201 | 409 | 422
//   PUT    /api/repuestos/{id}         actualizar  -> 204 | 404 | 409 | 422
//   DELETE /api/repuestos/{id}         baja lógica -> 204 | 404
// ============================================================================

// =========================================================
// AutoTaller Pro · repuestos.js  (E3)
// Pinta #seccion-repuestos · stock bajo resaltado
// =========================================================

function formatearDinero(valor) {
  return "B/. " + Number(valor || 0).toFixed(2);
}

function mostrarEstadoRepuestos(texto, esError) {
  const estado = document.getElementById("estado-repuestos");
  if (!estado) return;
  estado.textContent = texto || "";
  estado.style.color = esError ? "#d62828" : "#666";
}

async function cargarRepuestos() {
  const cuerpo = document.getElementById("filas-repuestos");
  const vacio = document.getElementById("sin-repuestos");
  if (!cuerpo) return;

  if (!tienePermiso("repuestos.ver") && !tienePermiso("inventario.ver")) {
    mostrarEstadoRepuestos("No tienes permiso para ver el inventario.", true);
    return;
  }

  mostrarEstadoRepuestos("Cargando repuestos...");

  try {
    const busqueda = document.getElementById("busqueda-repuesto");
    const soloBajos = document.getElementById("solo-bajos");
    const q = busqueda ? busqueda.value.trim() : "";
    const bajos = soloBajos ? soloBajos.checked : false;

    let ruta = "/repuestos";
    const params = [];
    if (q !== "") params.push("q=" + encodeURIComponent(q));
    if (bajos) params.push("soloBajos=true");
    if (params.length > 0) ruta += "?" + params.join("&");

    const datos = await peticion(ruta);
    const lista = Array.isArray(datos) ? datos : [];

    cuerpo.innerHTML = "";

    if (lista.length === 0) {
      if (vacio) vacio.hidden = false;
      mostrarEstadoRepuestos("No hay repuestos para mostrar.");
      return;
    }

    if (vacio) vacio.hidden = true;

    lista.forEach(function (r) {
      const stock = Number(r.stock ?? 0);
      const minimo = Number(r.stockMinimo ?? r.stock_minimo ?? 0);
      const esBajo = stock <= minimo;

      const tr = document.createElement("tr");
      if (esBajo) tr.className = "fila-stock-bajo";

      tr.innerHTML =
        "<td>" + (r.codigo || "") + "</td>" +
        "<td>" + (r.nombre || "") + "</td>" +
        "<td>" + formatearDinero(r.costo) + "</td>" +
        "<td class='" + (esBajo ? "stock-bajo" : "") + "'>" + stock + "</td>" +
        "<td>" + minimo + "</td>" +
        "<td>" +
          "<button type='button' class='boton-tabla btn-editar-repuesto' data-id='" + r.id + "'>Editar</button> " +
          "<button type='button' class='boton-tabla btn-baja-repuesto' data-id='" + r.id + "'>Baja</button>" +
        "</td>";

      cuerpo.appendChild(tr);
    });

    cuerpo.querySelectorAll(".btn-editar-repuesto").forEach(function (boton) {
      boton.addEventListener("click", function () {
        // E3 puede abrir un formulario propio más adelante;
        // por ahora dejamos el gancho claro.
        const id = boton.getAttribute("data-id");
        if (typeof abrirFormularioRepuesto === "function") {
          abrirFormularioRepuesto(id);
        } else {
          alert("Editar repuesto #" + id + " (conectar formulario E3).");
        }
      });
    });

    cuerpo.querySelectorAll(".btn-baja-repuesto").forEach(function (boton) {
      boton.addEventListener("click", function () {
        darBajaRepuesto(boton.getAttribute("data-id"));
      });
    });

    mostrarEstadoRepuestos(lista.length + " repuesto(s) encontrado(s).");
  } catch (error) {
    console.error("Error al listar repuestos:", error);
    mostrarEstadoRepuestos(error.message || "No se pudieron cargar los repuestos.", true);
  }
}

async function darBajaRepuesto(id) {
  if (!id) return;
  if (!confirm("¿Dar de baja este repuesto?")) return;

  try {
    await peticion("/repuestos/" + id, { method: "DELETE" });
    if (typeof mostrarToast === "function") {
      mostrarToast("Repuesto dado de baja.");
    }
    cargarRepuestos();
  } catch (error) {
    alert(error.message || "No se pudo dar de baja.");
  }
}

function iniciarRepuestos() {
  if (!document.getElementById("seccion-repuestos")) return;

  cargarRepuestos();

  const btnRefrescar = document.getElementById("btn-refrescar-repuestos");
  if (btnRefrescar) {
    btnRefrescar.addEventListener("click", cargarRepuestos);
  }

  const busqueda = document.getElementById("busqueda-repuesto");
  if (busqueda) {
    busqueda.addEventListener("input", function () {
      clearTimeout(window._temporizadorRepuestos);
      window._temporizadorRepuestos = setTimeout(cargarRepuestos, 350);
    });
  }

  const soloBajos = document.getElementById("solo-bajos");
  if (soloBajos) {
    soloBajos.addEventListener("change", cargarRepuestos);
  }

  const btnNuevo = document.getElementById("btn-nuevo-repuesto");
  if (btnNuevo) {
    btnNuevo.addEventListener("click", function () {
      if (typeof abrirFormularioRepuesto === "function") {
        abrirFormularioRepuesto(null);
      } else {
        alert("Formulario de nuevo repuesto (conectar E3).");
      }
    });
  }
}

document.addEventListener("DOMContentLoaded", iniciarRepuestos);