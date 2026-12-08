// =========================================================
// AutoTaller Pro · clientes-vehiculos.js (E2)
// CRUD de clientes y vehículos con validaciones estrictas
// =========================================================

(function () {
  if (!obtenerSesion()) return;

  let clientes = [];
  let idsProximos = new Set();

  const regexCorreo = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
  const regexTelefono = /^[0-9+\-\s()]{7,20}$/;
  const regexDocumento = /^[A-Za-z0-9\-]{4,25}$/;
  const regexPlaca = /^[A-Za-z0-9\-]{2,10}$/;
  const regexTextoLimpio = /^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9\s.,#\-()]{1,200}$/;

  function celda(fila, texto) {
    const td = document.createElement("td");
    td.textContent = texto ?? "";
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
    return error instanceof TypeError ? "No se pudo conectar con la API." : error.message;
  }

  function notificarError(texto) {
    if (typeof mostrarError === "function") {
      mostrarError(texto);
    } else if (typeof mostrarToast === "function") {
      mostrarToast(texto, true);
    }
  }

  function aplicarRestriccionesTeclado(formulario) {
    Array.from(formulario.elements).forEach(function (control) {
      if (control.type === "number") {
        control.addEventListener("keydown", function (e) {
          const permitidas = ["Backspace", "Delete", "Tab", "Escape", "Enter", "ArrowLeft", "ArrowRight", "Home", "End"];
          if (permitidas.includes(e.key) || e.ctrlKey || e.metaKey) return;
          if (!/^[0-9]$/.test(e.key)) {
            e.preventDefault();
          }
        });
      }

      if (control.name === "telefono") {
        control.addEventListener("keydown", function (e) {
          const permitidas = ["Backspace", "Delete", "Tab", "Escape", "Enter", "ArrowLeft", "ArrowRight", "Home", "End"];
          if (permitidas.includes(e.key) || e.ctrlKey || e.metaKey) return;
          if (!/^[0-9+\-\s()]$/.test(e.key)) {
            e.preventDefault();
          }
        });
      }

      if (control.name === "numeroDocumento") {
        control.addEventListener("keydown", function (e) {
          const permitidas = ["Backspace", "Delete", "Tab", "Escape", "Enter", "ArrowLeft", "ArrowRight", "Home", "End"];
          if (permitidas.includes(e.key) || e.ctrlKey || e.metaKey) return;
          if (!/^[A-Za-z0-9\-]$/.test(e.key)) {
            e.preventDefault();
          }
        });
      }
    });
  }

  function validarCliente(datos) {
    const tiposValidos = ["CEDULA", "RUC", "PASAPORTE"];
    const tipoDoc = String(datos.tipoDocumento || "").trim().toUpperCase();
    const numDoc = String(datos.numeroDocumento || "").trim();
    const nombre = String(datos.nombre || "").trim();
    const apellido = datos.apellido ? String(datos.apellido).trim() : "";
    const telefono = String(datos.telefono || "").trim();
    const correo = datos.correo ? String(datos.correo).trim() : "";
    const direccion = datos.direccion ? String(datos.direccion).trim() : "";

    if (!tiposValidos.includes(tipoDoc)) {
      return "Selecciona un tipo de documento válido (CEDULA, RUC o PASAPORTE).";
    }
    if (!numDoc || !regexDocumento.test(numDoc)) {
      return "El número de documento debe tener entre 4 y 25 caracteres válidos (letras, números o guion).";
    }
    if (tipoDoc === "CEDULA" && !/^[0-9\-]{5,20}$/.test(numDoc)) {
      return "Para CÉDULA ingresa solo dígitos y guiones (ej. 8-123-456 o 6-674-1245).";
    }
    if (!nombre || nombre.length > 80 || !regexTextoLimpio.test(nombre)) {
      return "El nombre es obligatorio y no debe exceder 80 caracteres ni contener símbolos inválidos.";
    }
    if (apellido && (apellido.length > 80 || !regexTextoLimpio.test(apellido))) {
      return "El apellido no debe exceder 80 caracteres ni contener símbolos inválidos.";
    }
    if (!telefono || !regexTelefono.test(telefono)) {
      const digitos = telefono.replace(/\D/g, "");
      if (digitos.length < 7) {
        return "El teléfono debe tener al menos 7 dígitos (con o sin guiones, ej. 6001-1111 o 3948995).";
      }
      return "El teléfono contiene caracteres inválidos. Usa solo números y guiones.";
    }
    const soloDigitosTel = telefono.replace(/\D/g, "");
    if (soloDigitosTel.length < 7 || soloDigitosTel.length > 15) {
      return "La cantidad de dígitos del teléfono debe estar entre 7 y 15.";
    }
    if (correo && (correo.length > 120 || !regexCorreo.test(correo))) {
      return "Ingresa un correo electrónico válido (ejemplo: usuario@dominio.com).";
    }
    if (direccion && (direccion.length > 200 || !regexTextoLimpio.test(direccion))) {
      return "La dirección no debe exceder 200 caracteres ni contener símbolos inválidos.";
    }

    return null;
  }

  function validarVehiculo(datos) {
    const anioMax = new Date().getFullYear() + 1;
    const placa = String(datos.placa || "").trim().toUpperCase();
    const marca = String(datos.marca || "").trim();
    const modelo = String(datos.modelo || "").trim();
    const color = datos.color ? String(datos.color).trim() : "";

    if (!datos.clienteId || Number(datos.clienteId) <= 0) {
      return "Debes seleccionar un cliente válido.";
    }
    if (!placa || !regexPlaca.test(placa)) {
      return "La placa es obligatoria y debe tener entre 2 y 10 caracteres alfanuméricos o guion.";
    }
    if (!marca || marca.length > 40 || !regexTextoLimpio.test(marca)) {
      return "La marca es obligatoria y no debe exceder 40 caracteres.";
    }
    if (!modelo || modelo.length > 40 || !regexTextoLimpio.test(modelo)) {
      return "El modelo es obligatoria y no debe exceder 40 caracteres.";
    }
    if (!Number.isInteger(datos.anio) || datos.anio < 1950 || datos.anio > anioMax) {
      return "El año debe ser un número entero entre 1950 y " + anioMax + ".";
    }
    if (color && (color.length > 30 || !regexTextoLimpio.test(color))) {
      return "El color no debe exceder 30 caracteres.";
    }
    if (!Number.isInteger(datos.kmActual) || datos.kmActual < 0) {
      return "El kilometraje actual debe ser un número entero igual o mayor que 0.";
    }
    if (datos.proxMantKm !== null && (!Number.isInteger(datos.proxMantKm) || datos.proxMantKm <= 0)) {
      return "El kilometraje del próximo mantenimiento debe ser un número entero mayor que 0.";
    }
    if (datos.proxMantKm !== null && datos.proxMantKm < datos.kmActual) {
      return "El kilometraje del próximo mantenimiento no puede ser menor que el kilometraje actual.";
    }

    return null;
  }

  function crearCrud(config) {
    const seccion = document.getElementById("seccion-" + config.recurso);
    const formulario = seccion.querySelector(".crud-form");
    const tabla = seccion.querySelector("table");
    const cuerpo = seccion.querySelector("tbody");
    const estado = seccion.querySelector(".crud-estado");
    const buscar = seccion.querySelector("[data-rol=buscar]");
    const nuevo = seccion.querySelector("[data-accion=nuevo]");
    const botonGuardar = formulario.querySelector("button[type=submit]");
    let editando = null;
    let espera = null;

    const puedeEditar = tienePermiso(config.recurso + ".editar");
    const puedeEliminar = tienePermiso(config.recurso + ".eliminar");
    const tieneAlgunaAccion = puedeEditar || puedeEliminar;

    aplicarRestriccionesTeclado(formulario);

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

    async function listar() {
      try {
        configurarColumnaAcciones();
        avisar("Cargando " + config.recurso + "...", false);

        const parametros = new URLSearchParams();
        if (buscar.value.trim()) parametros.set("q", buscar.value.trim());
        if (config.parametros) config.parametros(parametros, seccion);

        const consulta = parametros.toString();
        const lista = await peticion("/" + config.recurso + (consulta ? "?" + consulta : ""));
        const registros = Array.isArray(lista) ? lista : [];

        cuerpo.replaceChildren(...registros.map(pintarFila));
        avisar(registros.length + " registro(s).", false);
        return registros;
      } catch (error) {
        avisar(mensajeDe(error), true);
        return [];
      }
    }

    function pintarFila(item) {
      const fila = document.createElement("tr");
      config.columnas(item).forEach(function (texto) {
        celda(fila, texto);
      });

      if (config.resaltar && config.resaltar(item)) {
        fila.classList.add("proximo");
      }

      if (tieneAlgunaAccion) {
        const acciones = celda(fila, "");
        if (puedeEditar) {
          boton(acciones, "Editar", "secundario", function () {
            abrir(item);
          });
        }
        if (puedeEliminar) {
          boton(acciones, "Desactivar", "peligro", function () {
            desactivar(item);
          });
        }
      }

      return fila;
    }

    function abrir(item) {
      formulario.reset();
      editando = item ? item.id : null;
      formulario.querySelector("h3").textContent = (item ? "Editar " : "Nuevo ") + config.singular;

      if (config.alAbrir) config.alAbrir(formulario, item);

      if (item) {
        Array.from(formulario.elements).forEach(function (control) {
          if (!control.name) return;
          const valor = item[control.name] ?? "";
          control.value = control.type === "date" ? String(valor).slice(0, 10) : valor;
        });
      }

      formulario.hidden = false;
      formulario.scrollIntoView({ behavior: "smooth", block: "nearest" });
    }

    async function guardar(evento) {
      evento.preventDefault();
      if (!formulario.reportValidity()) return;

      const datos = {};
      new FormData(formulario).forEach(function (valor, nombre) {
        const control = formulario.elements[nombre];
        const texto = String(valor).trim();
        const esNumero = control.type === "number" || nombre === "clienteId";
        datos[nombre] = texto === "" ? null : esNumero ? Number(texto) : texto;
      });

      const errorValidacion = config.validar ? config.validar(datos) : null;
      if (errorValidacion) {
        avisar(errorValidacion, true);
        return;
      }

      if (botonGuardar) botonGuardar.disabled = true;

      try {
        await peticion("/" + config.recurso + (editando ? "/" + editando : ""), {
          method: editando ? "PUT" : "POST",
          body: JSON.stringify(datos)
        });
        formulario.hidden = true;
        mostrarToast("Registro guardado correctamente.");
        await config.alCambiar();
      } catch (error) {
        avisar(mensajeDe(error), true);
      } finally {
        if (botonGuardar) botonGuardar.disabled = false;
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

    return { listar: listar, seccion: seccion };
  }

  function nombreCompleto(c) {
    return [c.nombre, c.apellido].filter(Boolean).join(" ");
  }

  async function cargarDuenos() {
    try {
      const respuesta = await peticion("/clientes");
      clientes = Array.isArray(respuesta) ? respuesta : [];
    } catch {
      clientes = [];
    }

    const selectCliente = document.querySelector("#seccion-vehiculos select[name=clienteId]");
    if (selectCliente) {
      selectCliente.replaceChildren(...clientes.map(function (c) {
        return new Option(nombreCompleto(c) + " (" + c.numeroDocumento + ")", c.id);
      }));
    }
  }

  async function listarVehiculos() {
    try {
      const proximos = await peticion("/vehiculos?proximos=true");
      idsProximos = new Set(Array.isArray(proximos) ? proximos.map(function (v) { return v.id; }) : []);
    } catch {
      idsProximos = new Set();
    }
    await vehiculos.listar();
  }

  const crudClientes = crearCrud({
    recurso: "clientes",
    singular: "cliente",
    validar: validarCliente,
    columnas: function (c) {
      return [c.tipoDocumento + " " + c.numeroDocumento, nombreCompleto(c), c.telefono, c.correo];
    },
    nombreDe: function (c) {
      return "al cliente " + nombreCompleto(c);
    },
    alCambiar: async function () {
      await crudClientes.listar();
      await cargarDuenos();
      await listarVehiculos();
    }
  });

  const vehiculos = crearCrud({
    recurso: "vehiculos",
    singular: "vehículo",
    validar: validarVehiculo,
    columnas: function (v) {
      const fecha = v.proxMantFecha
        ? String(v.proxMantFecha).slice(0, 10).split("-").reverse().join("/")
        : "";
      const km = v.proxMantKm ? v.proxMantKm + " km" : "";
      return [
        v.placa,
        v.clienteNombre,
        v.marca + " " + v.modelo + " " + v.anio,
        v.kmActual,
        [fecha, km].filter(Boolean).join(" · ")
      ];
    },
    parametros: function (parametros, seccion) {
      if (seccion.querySelector("[data-rol=proximos]").checked) {
        parametros.set("proximos", "true");
      }
    },
    resaltar: function (v) {
      return idsProximos.has(v.id);
    },
    alAbrir: function (formulario, v) {
      formulario.elements.kmActual.min = v ? v.kmActual : 0;
    },
    nombreDe: function (v) {
      return "el vehículo " + v.placa;
    },
    alCambiar: listarVehiculos
  });

  vehiculos.seccion.querySelector("[data-rol=proximos]").addEventListener("change", listarVehiculos);

  crudClientes.listar();
  cargarDuenos();
  listarVehiculos();
})();