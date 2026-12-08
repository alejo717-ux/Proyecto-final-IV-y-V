// =========================================================
// AutoTaller Pro · barra.js (E1)
// Header, menú lateral colapsable, campana y notificaciones toast
// =========================================================

function mostrarToast(texto, esError = false) {
  const anterior = document.querySelector(".toast-feedback");
  if (anterior) anterior.remove();

  const toast = document.createElement("div");
  toast.className = esError ? "toast-feedback toast-error" : "toast-feedback";
  toast.setAttribute("role", esError ? "alert" : "status");

  const spanTexto = document.createElement("span");
  spanTexto.textContent = (esError ? "✕ " : "✓ ") + texto;

  const botonCerrar = document.createElement("button");
  botonCerrar.type = "button";
  botonCerrar.setAttribute("aria-label", "Cerrar");
  botonCerrar.textContent = "×";
  botonCerrar.addEventListener("click", function () {
    toast.remove();
  });

  toast.appendChild(spanTexto);
  toast.appendChild(botonCerrar);
  document.body.appendChild(toast);

  setTimeout(function () {
    if (toast.parentNode) toast.remove();
  }, 5000);
}

function mostrarError(texto) {
  mostrarToast(texto, true);
}

function dibujarBarra(paginaActiva) {
  const sesion = exigirSesion();
  if (!sesion) return;

  const nombreUsuario = document.getElementById("nombre-usuario");
  const rolUsuario = document.getElementById("rol-usuario");
  const iniciales = document.getElementById("iniciales-usuario");

  if (nombreUsuario) nombreUsuario.textContent = sesion.nombre || sesion.usuario;
  if (rolUsuario) rolUsuario.textContent = (sesion.rol || "").toLowerCase();
  if (iniciales) {
    const partes = (sesion.nombre || sesion.usuario || "U").trim().split(/\s+/);
    const letra1 = partes[0] ? partes[0][0] : "U";
    const letra2 = partes[1] ? partes[1][0] : "";
    iniciales.textContent = (letra1 + letra2).toUpperCase();
  }

  document.querySelectorAll(".menu-lateral button[data-pagina]").forEach(function (boton) {
    if (boton.getAttribute("data-pagina") === paginaActiva) {
      boton.classList.add("activo");
    } else {
      boton.classList.remove("activo");
    }
  });

  const botonSalir = document.getElementById("boton-cerrar-sesion");
  if (botonSalir) {
    botonSalir.addEventListener("click", function () {
      cerrarSesion();
    });
  }

  const botonColapsar = document.getElementById("boton-colapsar");
  if (botonColapsar) {
    if (sessionStorage.getItem("sidebarColapsado") === "1") {
      document.body.classList.add("cuerpo-colapsado");
      botonColapsar.textContent = "›";
    }

    botonColapsar.addEventListener("click", function () {
      document.body.classList.toggle("cuerpo-colapsado");
      const colapsado = document.body.classList.contains("cuerpo-colapsado");
      botonColapsar.textContent = colapsado ? "›" : "‹";
      sessionStorage.setItem("sidebarColapsado", colapsado ? "1" : "0");
    });
  }

  const botonCampana = document.getElementById("boton-campana");
  const panelCampana = document.getElementById("panel-campana");
  if (botonCampana && panelCampana) {
    botonCampana.addEventListener("click", function (evento) {
      evento.stopPropagation();
      panelCampana.classList.toggle("abierto");
    });

    document.addEventListener("click", function () {
      panelCampana.classList.remove("abierto");
    });
  }

  if (sessionStorage.getItem("mostrarBienvenida") === "1") {
    sessionStorage.removeItem("mostrarBienvenida");
    const nombre = sesion.nombre || sesion.usuario || "usuario";
    const rol = (sesion.rol || "").toLowerCase();
    mostrarToast("Bienvenido " + nombre + ". Rol: " + rol + ".");
  }
}