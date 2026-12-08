// =========================================================
// AutoTaller Pro · servicios.js  (E2)
// Pinta #seccion-servicios de catalogo.html
// =========================================================
(function () {
  if (!obtenerSesion()) return; // dibujarBarra() redirige al login

  const seccion = document.getElementById("seccion-servicios");
  const formulario = seccion.querySelector(".crud-form");
  const cuerpo = seccion.querySelector("tbody");
  const estado = seccion.querySelector(".crud-estado");
  const buscar = seccion.querySelector("[data-rol=buscar]");
  const nuevo = seccion.querySelector("[data-accion=nuevo]");
  let editando = null; // null = creando
  let espera = null;

  function avisar(texto, esError) {
    estado.textContent = texto;
    estado.classList.toggle("error", Boolean(esError));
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

  function frecuencia(s) {
    return [
      s.intervaloKm ? "cada " + s.intervaloKm + " km" : "",
      s.intervaloMeses ? "cada " + s.intervaloMeses + " meses" : ""
    ].filter(Boolean).join(" o ") || "No periódico";
  }

  async function listar() {
    try {
      const q = buscar.value.trim();
      const lista = await peticion("/servicios" + (q ? "?q=" + encodeURIComponent(q) : ""));
      cuerpo.replaceChildren(...lista.map(pintarFila));
      avisar(lista.length + " registro(s).");
    } catch (error) {
      avisar(mensajeDe(error), true);
    }
  }

  function pintarFila(s) {
    const fila = document.createElement("tr");
    [s.codigo, s.nombre, "B/. " + Number(s.precio).toFixed(2), frecuencia(s), ""].forEach(function (texto) {
      const td = document.createElement("td");
      td.textContent = texto; // nunca innerHTML con datos del usuario
      fila.appendChild(td);
    });

    const acciones = fila.lastChild;
    if (tienePermiso("servicios.editar")) {
      boton(acciones, "Editar", "secundario", function () { abrir(s); });
    }
    if (tienePermiso("servicios.eliminar")) {
      boton(acciones, "Desactivar", "peligro", function () { desactivar(s); });
    }
    return fila;
  }

  function abrir(s) {
    formulario.reset();
    editando = s ? s.id : null;
    formulario.querySelector("h3").textContent = s ? "Editar servicio" : "Nuevo servicio";
    if (s) {
      Array.from(formulario.elements).forEach(function (control) {
        if (control.name) control.value = s[control.name] ?? "";
      });
    }
    formulario.hidden = false;
  }

  async function guardar(evento) {
    evento.preventDefault();

    const campos = formulario.elements;
    const numeroONulo = function (control) { return control.value === "" ? null : Number(control.value); };
    const datos = {
      codigo: campos.codigo.value.trim(),
      nombre: campos.nombre.value.trim(),
      descripcion: campos.descripcion.value.trim() || null,
      precio: Number(campos.precio.value),
      intervaloKm: numeroONulo(campos.intervaloKm),
      intervaloMeses: numeroONulo(campos.intervaloMeses)
    };

    try {
      await peticion("/servicios" + (editando ? "/" + editando : ""), {
        method: editando ? "PUT" : "POST",
        body: JSON.stringify(datos)
      });
      formulario.hidden = true;
      mostrarToast("Servicio guardado.");
      await listar();
    } catch (error) {
      avisar(mensajeDe(error), true);
    }
  }

  async function desactivar(s) {
    if (!confirm("¿Desactivar el servicio " + s.nombre + "?")) return;
    try {
      await peticion("/servicios/" + s.id, { method: "DELETE" });
      mostrarToast("Servicio desactivado.");
      await listar();
    } catch (error) {
      avisar(mensajeDe(error), true);
    }
  }

  nuevo.hidden = !tienePermiso("servicios.crear");
  nuevo.addEventListener("click", function () { abrir(null); });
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
