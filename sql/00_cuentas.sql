-- ============================================================================
-- AutoTaller Pro LITE-2 · 00_cuentas.example.sql (PLANTILLA · dueño: E1)
-- Crea la base de datos y las cuentas técnicas para MariaDB.
--
-- USO: copiar este archivo a 00_cuentas.local.sql (ignorado por Git),
--      reemplazar las contraseñas de ejemplo y ejecutarlo con una cuenta
--      administradora (por ejemplo root) antes de cargar 01_base.sql.
-- NUNCA subir a Git archivos con contraseñas reales.
-- ============================================================================

CREATE DATABASE IF NOT EXISTS autotaller
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

CREATE USER IF NOT EXISTS 'autotaller_api'@'localhost' IDENTIFIED BY 'CAMBIAR_CLAVE_API';
CREATE USER IF NOT EXISTS 'autotaller_api'@'127.0.0.1' IDENTIFIED BY 'CAMBIAR_CLAVE_API';

CREATE USER IF NOT EXISTS 'autotaller_lectura'@'localhost' IDENTIFIED BY 'CAMBIAR_CLAVE_LECTURA';
CREATE USER IF NOT EXISTS 'autotaller_lectura'@'127.0.0.1' IDENTIFIED BY 'CAMBIAR_CLAVE_LECTURA';

-- Comprobación:
-- SELECT user, host FROM mysql.user WHERE user LIKE 'autotaller%';