-- ============================================================================
-- AutoTaller Pro (TallerDB) - Etapa 0: Base de Datos y Cuentas Técnicas
-- Motor: MariaDB 10.6+ / 11.x (InnoDB, utf8mb4_unicode_ci)
-- Responsable: Coordinador del Grupo (Bloque 1 - Núcleo y Seguridad)
-- ============================================================================

CREATE DATABASE IF NOT EXISTS autotaller_pro
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

-- Usuario para la aplicación C# WinForms (CRUD operativo, sin DDL)
CREATE USER IF NOT EXISTS 'autotaller_app'@'localhost' IDENTIFIED BY 'CambiarClaveApp_2026!';
GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE ON autotaller_pro.* TO 'autotaller_app'@'localhost';

-- Usuario de solo lectura para reportes/consultas
CREATE USER IF NOT EXISTS 'autotaller_ro'@'localhost' IDENTIFIED BY 'CambiarClaveRO_2026!';
GRANT SELECT ON autotaller_pro.* TO 'autotaller_ro'@'localhost';

FLUSH PRIVILEGES;