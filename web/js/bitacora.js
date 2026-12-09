// =========================================================
// AutoTaller Pro · bitacora.js (E1)
// Carga y muestra #seccion-bitacora desde GET /api/bitacora
// con etiquetas legibles para el usuario
// =========================================================

// El orden importa: gana la primera coincidencia.
// "autonoma" significa que la frase ya se entiende sola, sin añadir el objeto.
// LOGIN, LOGOUT, CREATE, UPDATE, DELETE, POST y PUT son valores técnicos
// que la API puede guardar tal cual en la bitácora.
const ACCIONES_BITACORA = [
  { claves: ["LOGIN", "INICIO_SESION", "INICIAR_SESION"], texto: "Inició sesión", tono: "informativo", autonoma: true },
  { claves: ["LOGOUT", "CERRAR_SESION"], texto: "Cerró sesión", tono: "informativo", autonoma: true },
  { claves: ["LEIDA"], texto: "Marcó una alerta como leída", tono: "informativo", autonoma: true },
  { claves: ["DESCARG", "REPORTE"], texto: "Descargó un reporte", tono: "informativo", autonoma: true },
  { claves: ["ENTREG"], texto: "Entregó", tono: "exito" },
  { claves: ["CANCEL"], texto: "Canceló", tono: "peligro" },
  { claves: ["ESTADO"], texto: "Cambió el estado de", tono: "aviso" },
  { claves: ["ELIMIN", "DELETE", "DESACTIV", "BAJA"], texto: "Desactivó", tono: "peligro" },
  { claves: ["ACTUALIZ", "EDIT", "UPDATE", "MODIFIC", "PUT"], texto: "Actualizó", tono: "aviso" },
  { claves: ["CREAR", "CREO", "CREATE", "REGISTR", "NUEVO", "POST"], texto: "Creó", tono: "exito" }
];

const ENTIDADES_BITACORA = [
  { claves: ["VEHICUL"], nombre: "un vehículo" },
  { claves: ["CLIENTE"], nombre: "un cliente" },
  { claves: ["SERVICIO"], nombre: "un servicio" },
  { claves: ["REPUESTO", "INVENTARIO"], nombre: "un repuesto" },
  { claves: ["ORDEN"], nombre: "una orden de trabajo" },
  { claves: ["ALERTA"], nombre: "una alerta" },
  { claves: ["USUARIO"], nombre: "un usuario" }
];

function normalizarTexto(valor) {
  return String(valor || "")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .toUpperCase();
}

function escaparHtml(valor) {
  return String(valor ?? "").replace(/[&<>"']/g, function (caracter) {
    return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[caracter];
  });
}

function describirRegistro(registro) {
  const accionNormalizada = normalizarTexto(registro.accion);
  const entidadNormalizada = normalizarTexto(registro.entidad);
  const conjunto = accionNormalizada + " " + entidadNormalizada;

  const accion = ACCIONES_BITACORA.find(function (a) {
    return a.claves.some(function (clave) { return accionNormalizada.includes(clave); });
  });
  const entidad = ENTIDADES_BITACORA.find(function (e) {
    return e.claves.some(function (clave) { return conjunto.includes(clave); });
  });

  let frase;
  if (accion && accion.autonoma) {
    frase = accion.texto;
  } else if (accion && entidad) {
    frase = accion.texto + " " + entidad.nombre;
  } else if (accion) {
    frase = accion.texto + (registro.entidad ? " · " + registro.entidad : "");
  } else {
    // Sin coincidencia: se muestra el texto original, limpio
    frase = String(registro.accion || "Actividad registrada").replace(/_/g, " ").toLowerCase();
    frase = frase.charAt(0).toUpperCase() + frase.slice(1);
  }

  return { frase: frase, tono: accion ? accion.tono : "neutro" };
}

function fechaLegible(valor) {
  if (!valor) return "";
  const fecha = new Date(valor);
  if (Number.isNaN(fecha.getTime())) return "";

  const hoy = new Date();
  const ayer = new Date();
  ayer.setDate(hoy.getDate() - 1);
  const hora = fecha.toLocaleTimeString("es-PA", { hour: "2-digit", minute: "2-digit" });

  if (fecha.toDateString() === hoy.toDateString()) return "Hoy, " + hora;
  if (fecha.toDateString() === ayer.toDateString()) return "Ayer, " + hora;
  return fecha.toLocaleDateString("es-PA", { day: "2-digit", month: "short" }) + ", " + hora;
}

async function cargarBitacora() {
  const lista = document.getElementById("lista-bitacora");
  if (!lista) return;

  if (!tienePermiso("bitacora.ver")) {
    lista.innerHTML = "<p style='padding:18px;color:#777;font-size:13px;'>No tienes permiso para ver la bitácora.</p>";
    return;
  }

  try {
    const datos = await peticion("/bitacora?top=15");
    if (!Array.isArray(datos) || datos.length === 0) {
      lista.innerHTML = "<p style='padding:18px;color:#777;font-size:13px;'>No hay movimientos registrados.</p>";
      return;
    }

    lista.innerHTML = datos.map(function (registro) {
      const usuario = registro.usuarioLogin || "Sistema";
      const iniciales = escaparHtml(usuario.substring(0, 2).toUpperCase());
      const descripcion = describirRegistro(registro);

      return (
        '<div class="item-bitacora">' +
          '<span class="avatar-mini">' + iniciales + "</span>" +
          "<div>" +
            "<b>" + escaparHtml(usuario) + "</b>" +
            '<p><span class="etiqueta-bitacora tono-' + descripcion.tono + '">' + escaparHtml(descripcion.frase) + "</span></p>" +
          "</div>" +
          "<small>" + escaparHtml(fechaLegible(registro.fecha)) + "</small>" +
        "</div>"
      );
    }).join("");
  } catch (error) {
    lista.innerHTML = "<p style='padding:18px;color:#d62828;font-size:13px;'>" + escaparHtml(error.message) + "</p>";
  }
}

document.addEventListener("DOMContentLoaded", cargarBitacora);