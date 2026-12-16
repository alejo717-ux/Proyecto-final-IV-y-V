// =========================================================
// AutoTaller Pro · repuestos.js (E3)
// CRUD de repuestos en inventario.html con validaciones estrictas
// =========================================================

let repuestoEditandoId = null;

function formatearDinero(valor) {
  return "B/. " + Number(valor || 0).toFixed(2);
}

function notificarError(texto) {
  if (typeof mostrarError === "function") {
    mostrarError(texto);
  } else if (typeof mostrarToast === "function") {
    mostrarToast(texto, true);
  }
}

function mostrarEstadoRepuestos(texto, esError) {
  const estado = document.getElementById("estado-repuestos");
  if (!estado) return;
  estado.textContent = texto || "";
  estado.classList.toggle("error", Boolean(esError));
  if (esError && texto) {
    notificarError(texto);
  }
}

function configurarColumnaAccionesRepuestos() {
  const puedeEditar = tienePermiso("repuestos.editar");
  const puedeEliminar = tienePermiso("repuestos.eliminar");
  const tieneAlgunaAccion = puedeEditar || puedeEliminar;

  const seccion = document.getElementById("seccion-repuestos");
  const tabla = seccion ? seccion.querySelector("table") : null;
  if (!tabla) return tieneAlgunaAccion;

  const cabeceras = tabla.querySelectorAll("thead th");
  const ultimaTh = cabeceras[cabeceras.length - 1];
  if (ultimaTh && ultimaTh.textContent.trim().toLowerCase() === "acciones") {
    ultimaTh.hidden = !tieneAlgunaAccion;
  }

  return tieneAlgunaAccion;
}

function validarRepuesto(datos) {
  if (!datos.codigo || datos.codigo.length > 30 || !/^[A-Za-z0-9\-_]+$/.test(datos.codigo)) {
    return "El código del repuesto es obligatorio (máx. 30 caracteres, letras, números o guion).";
  }
  if (!datos.nombre || datos.nombre.length > 100 || /[<>`{}]/.test(datos.nombre)) {
    return "El nombre del repuesto es obligatorio y no debe superar 100 caracteres.";
  }
  if (datos.descripcion && (datos.descripcion.length > 250 || /[<>`{}]/.test(datos.descripcion))) {
    return "La descripción no debe superar 250 caracteres ni contener símbolos inválidos.";
  }
  if (Number.isNaN(datos.costo) || datos.costo < 0 || datos.costo > 99999999.99) {
    return "El costo debe estar entre B/. 0.00 y B/. 99,999,999.99.";
  }
  if (Number.isNaN(datos.margenPct) || datos.margenPct < 0 || datos.margenPct > 500) {
    return "El margen debe estar entre 0% y 500%.";
  }
  if (!Number.isInteger(datos.stock) || datos.stock < 0) {
    return "El stock debe ser un número entero igual o mayor que 0.";
  }
  if (!Number.isInteger(datos.stockMinimo) || datos.stockMinimo < 0) {
    return "El stock mínimo debe ser un número entero igual o mayor que 0.";
  }
  return null;
}

function abrirFormularioRepuesto(repuesto) {
  const form = document.getElementById("form-repuesto");
  const titulo = document.getElementById("titulo-dialogo");
  const estadoForm = document.getElementById("estado-formulario");
  if (!form) return;

  form.reset();
  repuestoEditandoId = repuesto ? repuesto.id : null;

  if (estadoForm) {
    estadoForm.textContent = "";
    estadoForm.classList.remove("error");
  }

  if (titulo) {
    titulo.textContent = repuesto ? "Editar repuesto" : "Nuevo repuesto";
  }

  if (repuesto) {
    document.getElementById("codigo").value = repuesto.codigo || "";
    document.getElementById("nombre").value = repuesto.nombre || "";
    document.getElementById("descripcion").value = repuesto.descripcion || "";
    document.getElementById("costo").value = repuesto.costo ?? "";
    document.getElementById("margenPct").value = repuesto.margenPct ?? 30;
    document.getElementById("stock").value = repuesto.stock ?? 0;
    document.getElementById("stockMinimo").value = repuesto.stockMinimo ?? repuesto.stock_minimo ?? 5;
  }

  form.hidden = false;
  form.scrollIntoView({ behavior: "smooth", block: "nearest" });
}

async function cargarRepuestos() {
  const cuerpo = document.getElementById("filas-repuestos");
  const vacio = document.getElementById("sin-repuestos");
  if (!cuerpo) return;

  if (!tienePermiso("repuestos.ver")) {
    mostrarEstadoRepuestos("No tienes permiso para ver el inventario.", true);
    return;
  }

  const puedeEditar = tienePermiso("repuestos.editar");
  const puedeEliminar = tienePermiso("repuestos.eliminar");
  const tieneAlgunaAccion = configurarColumnaAccionesRepuestos();

  mostrarEstadoRepuestos("Cargando repuestos...");

  try {
    const busqueda = document.getElementById("busqueda-repuesto");
    const soloBajos = document.getElementById("solo-bajos");
    const q = busqueda ? busqueda.value.trim() : "";
    const bajos = soloBajos ? soloBajos.checked : false;

    const params = new URLSearchParams();
    if (q !== "") params.set("q", q);
    if (bajos) params.set("bajos", "true");

    const queryString = params.toString();
    const ruta = "/repuestos" + (queryString ? "?" + queryString : "");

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
      if (esBajo) tr.classList.add("fila-stock-bajo");

      const tdCodigo = document.createElement("td");
      tdCodigo.textContent = r.codigo || "";

      const tdNombre = document.createElement("td");
      tdNombre.textContent = r.nombre || "";

      const tdCosto = document.createElement("td");
      tdCosto.textContent = formatearDinero(r.costo);

      const tdStock = document.createElement("td");
      tdStock.textContent = String(stock);
      if (esBajo) tdStock.classList.add("stock-bajo");

      const tdMin = document.createElement("td");
      tdMin.textContent = String(minimo);

      tr.appendChild(tdCodigo);
      tr.appendChild(tdNombre);
      tr.appendChild(tdCosto);
      tr.appendChild(tdStock);
      tr.appendChild(tdMin);

      if (tieneAlgunaAccion) {
        const tdAcc = document.createElement("td");

        if (puedeEditar) {
          const bEdit = document.createElement("button");
          bEdit.type = "button";
          bEdit.className = "crud-boton secundario";
          bEdit.textContent = "Editar";
          bEdit.addEventListener("click", function () {
            abrirFormularioRepuesto(r);
          });
          tdAcc.appendChild(bEdit);
        }

        if (puedeEliminar) {
          const bBaja = document.createElement("button");
          bBaja.type = "button";
          bBaja.className = "crud-boton peligro";
          bBaja.textContent = "Baja";
          bBaja.style.marginLeft = "6px";
          bBaja.addEventListener("click", function () {
            darBajaRepuesto(r.id);
          });
          tdAcc.appendChild(bBaja);
        }

        tr.appendChild(tdAcc);
      }

      cuerpo.appendChild(tr);
    });

    mostrarEstadoRepuestos(lista.length + " repuesto(s) encontrado(s).");
  } catch (error) {
    console.error("Error al listar repuestos:", error);
    mostrarEstadoRepuestos(error.message || "No se pudieron cargar los repuestos.", true);
  }
}

async function guardarRepuesto(evento) {
  evento.preventDefault();
  const form = document.getElementById("form-repuesto");
  const estado = document.getElementById("estado-formulario");
  const btnGuardar = document.getElementById("btn-guardar");

  if (form && !form.reportValidity()) return;

  const cuerpo = {
    codigo: document.getElementById("codigo").value.trim().toUpperCase(),
    nombre: document.getElementById("nombre").value.trim(),
    descripcion: document.getElementById("descripcion").value.trim() || null,
    costo: Number(document.getElementById("costo").value),
    margenPct: Number(document.getElementById("margenPct").value),
    stock: Number(document.getElementById("stock").value),
    stockMinimo: Number(document.getElementById("stockMinimo").value)
  };

  const errorValidacion = validarRepuesto(cuerpo);
  if (errorValidacion) {
    if (estado) {
      estado.textContent = errorValidacion;
      estado.classList.add("error");
    }
    notificarError(errorValidacion);
    return;
  }

  if (btnGuardar) btnGuardar.disabled = true;

  try {
    if (repuestoEditandoId) {
      await peticion("/repuestos/" + repuestoEditandoId, {
        method: "PUT",
        body: JSON.stringify(cuerpo)
      });
    } else {
      await peticion("/repuestos", {
        method: "POST",
        body: JSON.stringify(cuerpo)
      });
    }

    document.getElementById("form-repuesto").hidden = true;
    if (typeof mostrarToast === "function") {
      mostrarToast("Repuesto guardado correctamente.");
    }
    await cargarRepuestos();
  } catch (error) {
    const msg = error.message || "No se pudo guardar.";
    if (estado) {
      estado.textContent = msg;
      estado.classList.add("error");
    }
    notificarError(msg);
  } finally {
    if (btnGuardar) btnGuardar.disabled = false;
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
    await cargarRepuestos();
  } catch (error) {
    notificarError(error.message || "No se pudo dar de baja.");
  }
}

function iniciarRepuestos() {
  if (!obtenerSesion()) return;
  if (!document.getElementById("seccion-repuestos")) return;
  if (!document.getElementById("filas-repuestos")) return;

  const esPaginaInventario = Boolean(document.getElementById("btn-nuevo-repuesto"));
  if (!esPaginaInventario) return;

  const formRepuesto = document.getElementById("form-repuesto");
  if (formRepuesto) {
    Array.from(formRepuesto.elements).forEach(function (control) {
      if (control.type === "number") {
        control.addEventListener("keydown", function (e) {
          const permitidas = ["Backspace", "Delete", "Tab", "Escape", "Enter", "ArrowLeft", "ArrowRight", "Home", "End"];
          if (permitidas.includes(e.key) || e.ctrlKey || e.metaKey) return;
          const permiteDecimal = ["costo", "margenPct"].includes(control.id) && (e.key === "." || e.key === ",");
          if (!/^[0-9]$/.test(e.key) && !permiteDecimal) {
            e.preventDefault();
          }
        });
      }
    });
  }

  const btnNuevo = document.getElementById("btn-nuevo-repuesto");
  if (btnNuevo) {
    btnNuevo.hidden = !tienePermiso("repuestos.crear");
    btnNuevo.addEventListener("click", function () {
      abrirFormularioRepuesto(null);
    });
  }

  configurarColumnaAccionesRepuestos();
  cargarRepuestos();

  document.getElementById("btn-refrescar-repuestos")?.addEventListener("click", cargarRepuestos);

  document.getElementById("busqueda-repuesto")?.addEventListener("input", function () {
    clearTimeout(window._temporizadorRepuestos);
    window._temporizadorRepuestos = setTimeout(cargarRepuestos, 350);
  });

  document.getElementById("solo-bajos")?.addEventListener("change", cargarRepuestos);
  document.getElementById("form-repuesto")?.addEventListener("submit", guardarRepuesto);

  document.getElementById("btn-cancelar")?.addEventListener("click", function () {
    document.getElementById("form-repuesto").hidden = true;
  });
}

document.addEventListener("DOMContentLoaded", iniciarRepuestos);