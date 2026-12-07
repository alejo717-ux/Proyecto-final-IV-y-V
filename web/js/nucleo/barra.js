// =========================================================
// AutoTaller Pro · barra.js  (E1)
// Header + sidebar colapsable + campana + toast
// =========================================================

function mostrarToast(texto) {
  // Evitar duplicados
  const anterior = document.querySelector(".toast-feedback");
  if (anterior) anterior.remove();

  const toast = document.createElement("div");
  toast.className = "toast-feedback";
  toast.innerHTML =
    "<span>✓ " + texto + "</span>" +
    "<button type='button' aria-label='Cerrar'>×</button>";

  document.body.appendChild(toast);

  toast.querySelector("button").addEventListener("click", function () {
    toast.remove();
  });

  setTimeout(function () {
    if (toast.parentNode) toast.remove();
  }, 4500);
}

function dibujarBarra(paginaActiva) {
  const sesion = exigirSesion();
  if (!sesion) return;

  // Nombre, rol e iniciales
  const nombreUsuario = document.getElementById("nombre-usuario");
  const rolUsuario = document.getElementById("rol-usuario");
  const iniciales = document.getElementById("iniciales-usuario");

  if (nombreUsuario) nombreUsuario.textContent = sesion.nombre || sesion.usuario;
  if (rolUsuario) rolUsuario.textContent = (sesion.rol || "").toLowerCase();
  if (iniciales) {
    const partes = (sesion.nombre || sesion.usuario || "U").split(" ");
    iniciales.textContent = (partes[0][0] + (partes[1] ? partes[1][0] : "")).toUpperCase();
  }

  // Marcar página activa
  document.querySelectorAll(".menu-lateral button[data-pagina]").forEach(function (boton) {
    if (boton.getAttribute("data-pagina") === paginaActiva) {
      boton.classList.add("activo");
    } else {
      boton.classList.remove("activo");
    }
  });

  // Cerrar sesión
  const botonSalir = document.getElementById("boton-cerrar-sesion");
  if (botonSalir) {
    botonSalir.addEventListener("click", function () {
      cerrarSesion();
    });
  }

  // Colapsar / expandir sidebar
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

  // Campana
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

    // Botones "Atender"
    panelCampana.querySelectorAll(".boton-atender-campana").forEach(function (boton) {
      boton.addEventListener("click", function (evento) {
        evento.stopPropagation();
        const item = boton.closest(".item-campana");
        if (item) item.remove();

        // Actualizar contadores
        const restantes = panelCampana.querySelectorAll(".item-campana").length;
        const badge = document.getElementById("badge-campana");
        const badgePend = document.getElementById("badge-pendientes");
        if (badge) badge.textContent = restantes;
        if (badgePend) badgePend.textContent = restantes + " pendientes";
        if (restantes === 0 && badge) badge.style.display = "none";

        mostrarToast("Alerta marcada como atendida.");
      });
    });
  }

  // Toast de bienvenida (solo una vez después del login)
  if (sessionStorage.getItem("mostrarBienvenida") === "1") {
    sessionStorage.removeItem("mostrarBienvenida");
    const nombre = sesion.nombre || sesion.usuario || "usuario";
    const rol = (sesion.rol || "").toLowerCase();
    mostrarToast("Bienvenido " + nombre + ". Rol: " + rol + ".");
  }
}