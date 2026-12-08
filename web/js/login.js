// =========================================================
// AutoTaller Pro · login.js  (E1)
// Usa LoginRequestDto / LoginResponseDto reales
// =========================================================

const formulario = document.getElementById("formulario-login");
const campoUsuario = document.getElementById("usuario");
const campoClave = document.getElementById("clave");
const botonEntrar = document.getElementById("boton-entrar");
const mensaje = document.getElementById("mensaje-login");

function mostrarMensaje(tipo, texto) {
  mensaje.className = "mensaje visible mensaje-" + tipo;
  mensaje.textContent = texto;
}

function limpiarMensaje() {
  mensaje.className = "mensaje";
  mensaje.textContent = "";
}

formulario.addEventListener("submit", async function (evento) {
  evento.preventDefault();
  limpiarMensaje();

  const usuarioLogin = campoUsuario.value.trim();
  const clave = campoClave.value;

  if (usuarioLogin === "" || clave === "") {
    mostrarMensaje("error", "Debes completar usuario y contraseña.");
    return;
  }

  botonEntrar.disabled = true;
  botonEntrar.textContent = "Verificando...";

  try {
    const respuesta = await fetch(API_BASE + "/auth/login", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        usuarioLogin: usuarioLogin,
        clave: clave
      })
    });

    if (!respuesta.ok) {
      if (respuesta.status === 401) {
        mostrarMensaje("error", "Credenciales incorrectas. Revisa el usuario y la contraseña.");
      } else if (respuesta.status === 422) {
        mostrarMensaje("error", "Debes ingresar el usuario y la contraseña.");
      } else {
        mostrarMensaje("error", "No se pudo iniciar sesión. Código: " + respuesta.status);
      }
      return;
    }

    const datos = await respuesta.json();

    guardarSesion(datos); // ahora acepta la respuesta cruda del backend
    sessionStorage.setItem("mostrarBienvenida", "1");

    mostrarMensaje("exito", "Bienvenido, " + datos.usuario.nombreCompleto + ". Redirigiendo...");

    setTimeout(function () {
    window.location.href = "equipo.html";
    }, 900);

    // Estructura real: { token, expiraEn, usuario: { ... } }
    guardarSesion({
      token: datos.token,
      expiraEn: datos.expiraEn,
      usuario: datos.usuario.usuarioLogin,
      nombre: datos.usuario.nombreCompleto,
      rol: datos.usuario.rolCodigo,
      permisos: datos.usuario.permisos || []
    });

    sessionStorage.setItem("mostrarBienvenida", "1");

    mostrarMensaje("exito", "Bienvenido, " + datos.usuario.nombreCompleto + ". Redirigiendo...");

    setTimeout(function () {
      window.location.href = "equipo.html";
    }, 900);

  } catch (error) {
    console.error(error);
    mostrarMensaje("error", "No se pudo conectar con el servidor. Verifica que la API esté encendida.");
  } finally {
    botonEntrar.disabled = false;
    botonEntrar.textContent = "Iniciar sesión";
  }
});