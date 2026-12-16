// =========================================================
// AutoTaller Pro · login.js (E1)
// Autenticación contra POST /api/auth/login con validación previa
// =========================================================

const formularioLogin = document.getElementById("formulario-login");
const campoUsuario = document.getElementById("usuario");
const campoClave = document.getElementById("clave");
const botonEntrar = document.getElementById("boton-entrar");
const mensajeLogin = document.getElementById("mensaje-login");

function feedbackLogin(tipo, texto) {
  if (!mensajeLogin) return;
  mensajeLogin.className = "mensaje visible mensaje-" + tipo;
  mensajeLogin.textContent = texto;
}

function limpiarFeedbackLogin() {
  if (!mensajeLogin) return;
  mensajeLogin.className = "mensaje";
  mensajeLogin.textContent = "";
}

function validarCredenciales(usuario, clave) {
  if (!usuario) {
    return { valido: false, mensaje: "Debes ingresar tu usuario o correo.", campo: campoUsuario };
  }
  if (/[<>'"`;\\]/.test(usuario)) {
    return { valido: false, mensaje: "El usuario contiene caracteres no permitidos.", campo: campoUsuario };
  }
  if (!clave) {
    return { valido: false, mensaje: "Debes ingresar tu contraseña.", campo: campoClave };
  }
  if (clave.length < 4) {
    return { valido: false, mensaje: "La contraseña es demasiado corta.", campo: campoClave };
  }
  return { valido: true };
}

async function iniciarSesion(evento) {
  evento.preventDefault();
  limpiarFeedbackLogin();

  const usuarioLogin = campoUsuario.value.trim();
  const clave = campoClave.value;

  const validacion = validarCredenciales(usuarioLogin, clave);
  if (!validacion.valido) {
    feedbackLogin("error", validacion.mensaje);
    validacion.campo?.focus();
    return;
  }

  botonEntrar.disabled = true;
  botonEntrar.textContent = "Verificando...";
  feedbackLogin("info", "Verificando credenciales...");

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
        feedbackLogin("error", "Credenciales incorrectas. Revisa el usuario y la contraseña.");
      } else if (respuesta.status === 422 || respuesta.status === 400) {
        feedbackLogin("error", "Datos inválidos. Verifica el usuario y la contraseña.");
      } else {
        feedbackLogin("error", "No se pudo iniciar sesión (código " + respuesta.status + ").");
      }
      return;
    }

    const datos = await respuesta.json();
    if (!datos || !datos.token) {
      feedbackLogin("error", "La respuesta del servidor no contiene un token válido.");
      return;
    }

    guardarSesion(datos);
    sessionStorage.setItem("mostrarBienvenida", "1");

    const nombre = datos.usuario && datos.usuario.nombreCompleto
      ? datos.usuario.nombreCompleto
      : usuarioLogin;

    feedbackLogin("exito", "Bienvenido, " + nombre + ". Redirigiendo...");

    setTimeout(function () {
      window.location.href = "equipo.html";
    }, 800);
  } catch (error) {
    console.error("Error en login:", error);
    feedbackLogin("error", "No se pudo conectar con el servidor. Verifica que la API esté encendida.");
  } finally {
    botonEntrar.disabled = false;
    botonEntrar.textContent = "Iniciar sesión";
  }
}

formularioLogin.addEventListener("submit", iniciarSesion);