// =========================================================
// AutoTaller Pro · servicios.js (E2)
// CRUD de servicios con validaciones estrictas en #seccion-servicios
// =========================================================

(function () {
  if (!obtenerSesion()) return;

  const seccion = document.getElementById("seccion-servicios");
  const formulario = seccion.querySelector(".crud-form");
  const tabla = seccion.querySelector("table");
  const cuerpo = seccion.querySelector("tbody");
  const estado = seccion.querySelector(".crud-estado");
  const buscar = seccion.querySelector("[data-rol=buscar]");
  const nuevo = seccion.querySelector("[data-accion=nuevo]");
  const botonGuardar = formulario.querySelector("button[type=submit]");
  let editando = null;
  let espera = null;

  const puedeEditar = tienePermiso("servicios.editar");
  const puedeEliminar = tienePermiso("servicios.eliminar");
  const tieneAlgunaAccion = puedeEditar || puedeEliminar;

  Array.from(formulario.elements).forEach(function (control) {
    if (control.type === "number") {
      control.addEventListener("keydown", function (e) {
        const permitidas = ["Backspace", "Delete", "Tab", "Escape", "Enter", "ArrowLeft", "ArrowRight", "Home", "End"];
        if (permitidas.includes(e.key) || e.ctrlKey || e.metaKey) return;
        const esDecimal = control.name === "precio" && (e.key === "." || e.key === ",");
        if (!/^[0-9]$/.test(e.key) && !esDecimal) {
          e.preventDefault();
        }
      });
    }
  });

  function notificarError(texto) {
    if (typeof mostrarError === "function") {
      mostrarError(texto);
    } else if (typeof mostrarToast === "function") {
      mostrarToast(texto, true);
    }
  }

  function configurarColumnaAcciones() {
    if (!tabla) return;
    const cabeceras = tabla.querySelectorAll("thead th");
    const ultimaTh = cabeceras[cabeceras.length - 1];
    if (ultimaTh && ultimaTh.textContent.trim().toLowerCase() === "acciones") {
      ultimaTh.hidden = !tieneAlgunaAccion;
    }
  }

  configurarColumnaAcciones();

  function avisar(texto, esError) {
    estado.textContent = texto;
    estado.classList.toggle("error", Boolean(esError));
    if (esError) {
      notificarError(texto);
    }
  }

  function mensajeDe(error) {
    return error instanceof TypeError ? "No se pudo conectar con la API." : error.message;
  }

  function boton(contenedor, texto, clase, alHacerClic) {
    const b = document.createElement("button");
    b.type = "button";
    b.className = "crud-boton " + clase;
    b.textContent = texto;
    b.addEventListener("click", alHacerClic);
    contenedor.appendChild(b);
  }

  function frecuencia(servicio) {
    const partes = [];
    if (servicio.intervaloKm) partes.push("cada " + servicio.intervaloKm + " km");
    if (servicio.intervaloMeses) partes.push("cada " + servicio.intervaloMeses + " meses");
    return partes.join(" o ") || "No periódico";
  }

  function validarServicio(datos) {
    if (!datos.codigo || datos.codigo.length > 20 || !/^[A-Za-z0-9\-_]+$/.test(datos.codigo)) {
      return "El código es obligatorio (máx. 20 caracteres, letras, números o guion).";
    }
    if (!datos.nombre || datos.nombre.length > 100 || /[<>`{}]/.test(datos.nombre)) {
      return "El nombre es obligatorio y no debe superar 100 caracteres.";
    }
    if (datos.descripcion && (datos.descripcion.length > 250 || /[<>`{}]/.test(datos.descripcion))) {
      return "La descripción no debe superar 250 caracteres ni contener símbolos inválidos.";
    }
    if (Number.isNaN(datos.precio) || datos.precio < 0 || datos.precio > 99999999.99) {
      return "El precio debe ser un monto válido entre B/. 0.00 y B/. 99,999,999.99.";
    }
    if (datos.intervaloKm !== null && (!Number.isInteger(datos.intervaloKm) || datos.intervaloKm <= 0)) {
      return "El intervalo en km debe ser un número entero mayor que 0.";
    }
    if (datos.intervaloMeses !== null && (!Number.isInteger(datos.intervaloMeses) || datos.intervaloMeses <= 0)) {
      return "El intervalo en meses debe ser un número entero mayor que 0.";
    }
    return null;
  }

  async function listar() {
    try {
      configurarColumnaAcciones();
      avisar("Cargando servicios...", false);

      const q = buscar.value.trim();
      const ruta = "/servicios" + (q ? "?q=" + encodeURIComponent(q) : "");
      const datos = await peticion(ruta);
      const lista = Array.isArray(datos) ? datos : [];

      cuerpo.replaceChildren(...lista.map(pintarFila));
      avisar(lista.length + " registro(s).", false);
    } catch (error) {
      avisar(mensajeDe(error), true);
    }
  }

  function pintarFila(servicio) {
    const fila = document.createElement("tr");
    const columnas = [
      servicio.codigo,
      servicio.nombre,
      "B/. " + Number(servicio.precio).toFixed(2),
      frecuencia(servicio)
    ];

    columnas.forEach(function (texto) {
      const td = document.createElement("td");
      td.textContent = texto;
      fila.appendChild(td);
    });

    if (tieneAlgunaAccion) {
      const acciones = document.createElement("td");
      if (puedeEditar) {
        boton(acciones, "Editar", "secundario", function () {
          abrir(servicio);
        });
      }
      if (puedeEliminar) {
        boton(acciones, "Desactivar", "peligro", function () {
          desactivar(servicio);
        });
      }
      fila.appendChild(acciones);
    }

    return fila;
  }

  function abrir(servicio) {
    formulario.reset();
    editando = servicio ? servicio.id : null;
    formulario.querySelector("h3").textContent = servicio ? "Editar servicio" : "Nuevo servicio";

    if (servicio) {
      Array.from(formulario.elements).forEach(function (control) {
        if (!control.name) return;
        control.value = servicio[control.name] ?? "";
      });
    }

    formulario.hidden = false;
    formulario.scrollIntoView({ behavior: "smooth", block: "nearest" });
  }

  async function guardar(evento) {
    evento.preventDefault();
    if (!formulario.reportValidity()) return;

    const campos = formulario.elements;
    const numeroONulo = function (control) {
      return control.value.trim() === "" ? null : Number(control.value);
    };

    const datos = {
      codigo: campos.codigo.value.trim().toUpperCase(),
      nombre: campos.nombre.value.trim(),
      descripcion: campos.descripcion.value.trim() || null,
      precio: Number(campos.precio.value),
      intervaloKm: numeroONulo(campos.intervaloKm),
      intervaloMeses: numeroONulo(campos.intervaloMeses)
    };

    const errorValidacion = validarServicio(datos);
    if (errorValidacion) {
      avisar(errorValidacion, true);
      return;
    }

    if (botonGuardar) botonGuardar.disabled = true;

    try {
      await peticion("/servicios" + (editando ? "/" + editando : ""), {
        method: editando ? "PUT" : "POST",
        body: JSON.stringify(datos)
      });
      formulario.hidden = true;
      mostrarToast("Servicio guardado correctamente.");
      await listar();
    } catch (error) {
      avisar(mensajeDe(error), true);
    } finally {
      if (botonGuardar) botonGuardar.disabled = false;
    }
  }

  async function desactivar(servicio) {
    if (!confirm("¿Desactivar el servicio " + servicio.nombre + "?")) return;

    try {
      await peticion("/servicios/" + servicio.id, { method: "DELETE" });
      mostrarToast("Servicio desactivado.");
      await listar();
    } catch (error) {
      avisar(mensajeDe(error), true);
    }
  }

  nuevo.hidden = !tienePermiso("servicios.crear");
  nuevo.addEventListener("click", function () {
    abrir(null);
  });

  formulario.addEventListener("submit", guardar);
  formulario.querySelector("[data-accion=cancelar]").addEventListener("click", function () {
    formulario.hidden = true;
  });

  buscar.addEventListener("input", function () {
    clearTimeout(espera);
    espera = setTimeout(listar, 300);
  });

  listar();
})();