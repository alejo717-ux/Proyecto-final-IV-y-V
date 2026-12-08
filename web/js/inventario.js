// ============================================================================
// AutoTaller Pro · inventario.js (E3)
// Arranque de la página: inicio de sesión y control de acceso.
// Sin sesión válida no se muestra nada del inventario (y la API respondería 401).
// ============================================================================
import { peticion, feedback, obtenerSesion, guardarSesion, cerrarSesion } from "./inventario-comun.js";
import { iniciarRepuestos } from "./repuestos.js";
import { iniciarAlertas, detenerAlertas, puedeVerAlertas } from "./alertas.js";

const $ = (id) => document.getElementById(id);

function mostrarSegunSesion() {
    const sesion = obtenerSesion();
    const conSesion = sesion !== null;

    $("seccion-login").hidden = conSesion;
    $("app").hidden = !conSesion;
    $("barra-sesion").hidden = !conSesion;

    if (!conSesion) {
        detenerAlertas();
        $("login-usuario").focus();
        return;
    }

    const u = sesion.usuario;
    $("usuario-actual").textContent = `${u.nombreCompleto} · ${u.rolNombre}`;

    iniciarRepuestos();

    const verAlertas = puedeVerAlertas();
    $("seccion-alertas").hidden = !verAlertas;
    $("btn-campana").hidden = !verAlertas;
    if (verAlertas) iniciarAlertas();
}

async function iniciarSesion(evento) {
    evento.preventDefault();
    const formulario = evento.target;
    const estado = $("estado-login");
    const boton = $("btn-ingresar");

    const usuarioLogin = $("login-usuario").value.trim();
    const clave = $("login-clave").value;

    if (!usuarioLogin || !clave) {
        feedback(estado, "Escribe tu usuario y tu contraseña.", "error");
        (usuarioLogin ? $("login-clave") : $("login-usuario")).focus();
        return;
    }

    boton.disabled = true;
    feedback(estado, "Verificando credenciales...", "info");

    try {
        // La API valida usuario y contraseña (BCrypt) y devuelve el token JWT
        const respuesta = await peticion("/auth/login", {
            method: "POST",
            body: { usuarioLogin, clave }
        });

        if (!respuesta?.token) throw new Error("La API no devolvió una sesión válida.");

        guardarSesion(respuesta);
        formulario.reset();
        feedback(estado, "");
        mostrarSegunSesion();
    } catch (error) {
        console.error("Error al iniciar sesión:", error);
        const mensaje = error.status === 401
            ? "Usuario o contraseña incorrectos."
            : error.message;
        feedback(estado, mensaje, "error");
        $("login-clave").value = "";
        $("login-clave").focus();
    } finally {
        boton.disabled = false;
    }
}

function salir() {
    cerrarSesion();
    mostrarSegunSesion();
    feedback($("estado-login"), "Sesión cerrada.", "info");
}

$("form-login").addEventListener("submit", iniciarSesion);
$("btn-cerrar-sesion").addEventListener("click", salir);

window.addEventListener("taller:sesion-expirada", () => {
    const dialogo = $("dialogo-repuesto");
    if (dialogo.open) dialogo.close();
    mostrarSegunSesion();
    feedback($("estado-login"), "Tu sesión expiró. Inicia sesión de nuevo.", "error");
});

mostrarSegunSesion();
