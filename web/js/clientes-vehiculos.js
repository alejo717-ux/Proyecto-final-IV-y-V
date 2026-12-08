// =========================================================
// AutoTaller Pro · clientes-vehiculos.js  (E2)
// CRUD de clientes y vehículos usando js/nucleo/
// =========================================================
(function () {
  if (!obtenerSesion()) return; // dibujarBarra() redirige al login

  let clientes = [];

  function celda(fila, texto) {
    const td = document.createElement("td");
    td.textContent = texto ?? ""; // textContent: nunca se interpreta como HTML
    fila.appendChild(td);
    return td;
  }

  function boton(contenedor, texto, clase, alHacerClic) {
    const b = document.createElement("button");
    b.type = "button";
    b.className = "crud-boton " + clase;
    b.textContent = texto;
    b.addEventListener("click", alHacerClic);
    contenedor.appendChild(b);
  }

  function mensajeDe(error) {
    // fetch lanza TypeError cuando no hay respuesta (API apagada o CORS)
    return error instanceof TypeError ? "No se pudo conectar con la API." : error.message;
  }

  // Arma el CRUD de una sección a partir de su configuración
  function crearCrud(config) {
    const seccion = document.getElementById("seccion-" + config.recurso);
    const formulario = seccion.querySelector(".crud-form");
    const cuerpo = seccion.querySelector("tbody");
    const estado = seccion.querySelector(".crud-estado");
    const buscar = seccion.querySelector("[data-rol=buscar]");
    const nuevo = seccion.querySelector("[data-accion=nuevo]");
    let editando = null;
    let espera = null;

    function avisar(texto, esError) {
      estado.textContent = texto;
      estado.classList.toggle("error", Boolean(esError));
    }

    async function listar() {
      try {
        const parametros = new URLSearchParams();
        if (buscar.value.trim()) parametros.set("q", buscar.value.trim());
        if (config.parametros) config.parametros(parametros, seccion);

        const lista = await peticion("/" + config.recurso + "?" + parametros);
        cuerpo.replaceChildren(...lista.map(pintarFila));
        avisar(lista.length + " registro(s).");
        return lista;
      } catch (error) {
        avisar(mensajeDe(error), true);
        return [];
      }
    }

    function pintarFila(item) {
      const fila = document.createElement("tr");
      config.columnas(item).forEach(function (texto) { celda(fila, texto); });
      if (config.resaltar && config.resaltar(item)) fila.classList.add("proximo");

      const acciones = celda(fila, "");
      if (tienePermiso(config.recurso + ".editar")) {
        boton(acciones, "Editar", "secundario", function () { abrir(item); });
      }
      if (tienePermiso(config.recurso + ".eliminar")) {
        boton(acciones, "Desactivar", "peligro", function () { desactivar(item); });
      }
      return fila;
    }

    function abrir(item) {
      formulario.reset();
      editando = item ? item.id : null;
      formulario.querySelector("h3").textContent = (item ? "Editar " : "Nuevo ") + config.singular;

      if (item) {
        Array.from(formulario.elements).forEach(function (control) {
          if (!control.name) return;
          const valor = item[control.name] ?? "";
          control.value = control.type === "date" ? String(valor).slice(0, 10) : valor;
        });
      }
      if (config.alAbrir) config.alAbrir(formulario, item);

      formulario.hidden = false;
      formulario.scrollIntoView({ behavior: "smooth", block: "nearest" });
    }

    async function guardar(evento) {
      evento.preventDefault(); // el navegador ya validó required, min y max

      const datos = {};
      new FormData(formulario).forEach(function (valor, nombre) {
        const control = formulario.elements[nombre];
        const texto = String(valor).trim();
        const numerico = control.type === "number" || nombre === "clienteId";
        datos[nombre] = texto === "" ? null : numerico ? Number(texto) : texto;
      });

      try {
        await peticion("/" + config.recurso + (editando ? "/" + editando : ""), {
          method: editando ? "PUT" : "POST",
          body: JSON.stringify(datos)
        });
        formulario.hidden = true;
        mostrarToast("Registro guardado.");
        await config.alCambiar();
      } catch (error) {
        avisar(mensajeDe(error), true);
      }
    }

    async function desactivar(item) {
      if (!confirm("¿Desactivar " + config.nombreDe(item) + "?")) return;
      try {
        await peticion("/" + config.recurso + "/" + item.id, { method: "DELETE" });
        mostrarToast("Registro desactivado.");
        await config.alCambiar();
      } catch (error) {
        avisar(mensajeDe(error), true);
      }
    }

    nuevo.hidden = !tienePermiso(config.recurso + ".crear");
    nuevo.addEventListener("click", function () { abrir(null); });
    formulario.addEventListener("submit", guardar);
    formulario.querySelector("[data-accion=cancelar]").addEventListener("click", function () {
      formulario.hidden = true;
    });
    buscar.addEventListener("input", function () {
      clearTimeout(espera);
      espera = setTimeout(listar, 300);
    });

    return { listar: listar, seccion: seccion };
  }

  function nombreCompleto(c) {
    return [c.nombre, c.apellido].filter(Boolean).join(" ");
  }

  // El <select> de dueños necesita TODOS los clientes, sin el filtro de búsqueda
  async function cargarDuenos() {
    try {
      clientes = await peticion("/clientes");
    } catch {
      clientes = [];
    }
    const lista = document.querySelector("#seccion-vehiculos select[name=clienteId]");
    lista.replaceChildren(...clientes.map(function (c) {
      return new Option(nombreCompleto(c) + " (" + c.numeroDocumento + ")", c.id);
    }));
  }

  let idsProximos = new Set();

  async function listarVehiculos() {
    try {
      const lista = await peticion("/vehiculos?proximos=true");
      idsProximos = new Set(lista.map(function (v) { return v.id; }));
    } catch {
      idsProximos = new Set();
    }
    await vehiculos.listar();
  }

  const crudClientes = crearCrud({
    recurso: "clientes",
    singular: "cliente",
    columnas: function (c) {
      return [c.tipoDocumento + " " + c.numeroDocumento, nombreCompleto(c), c.telefono, c.correo];
    },
    nombreDe: function (c) { return "al cliente " + nombreCompleto(c); },
    alCambiar: async function () {
      await crudClientes.listar();
      await cargarDuenos();
      await listarVehiculos();
    }
  });

  const vehiculos = crearCrud({
    recurso: "vehiculos",
    singular: "vehículo",
    columnas: function (v) {
      const fecha = v.proxMantFecha
        ? String(v.proxMantFecha).slice(0, 10).split("-").reverse().join("/")
        : "";
      const km = v.proxMantKm ? v.proxMantKm + " km" : "";
      return [v.placa, v.clienteNombre, v.marca + " " + v.modelo + " " + v.anio, v.kmActual,
              [fecha, km].filter(Boolean).join(" · ")];
    },
    parametros: function (parametros, seccion) {
      if (seccion.querySelector("[data-rol=proximos]").checked) parametros.set("proximos", "true");
    },
    resaltar: function (v) { return idsProximos.has(v.id); },
    // La API responde 422 si el kilometraje baja; el campo lo impide desde antes
    alAbrir: function (formulario, v) { formulario.elements.kmActual.min = v ? v.kmActual : 0; },
    nombreDe: function (v) { return "el vehículo " + v.placa; },
    alCambiar: listarVehiculos
  });

  vehiculos.seccion.querySelector("[data-rol=proximos]").addEventListener("change", listarVehiculos);

  crudClientes.listar();
  cargarDuenos();
  listarVehiculos();
})();
