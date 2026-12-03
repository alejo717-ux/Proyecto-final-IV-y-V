-- ============================================================================
-- AutoTaller Pro LITE-2 · 01_base.sql (dueño: E1)
-- Tablas base de E1: roles, usuarios, bitacora
-- Incluye esquema, semilla inicial de E1 y privilegios de la cuenta API.
-- Sin columna 'version', sin triggers, vistas ni procedimientos almacenados.
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

-- ---------------------------------------------------------------------------
-- 1. roles
-- ---------------------------------------------------------------------------
CREATE TABLE roles (
    id              INT         NOT NULL AUTO_INCREMENT,
    codigo          VARCHAR(30) NOT NULL,
    nombre          VARCHAR(60) NOT NULL,
    activo          TINYINT(1)  NOT NULL DEFAULT 1,
    creado_en       DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en  DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_roles_codigo UNIQUE (codigo),
    CONSTRAINT ck_roles_activo CHECK (activo IN (0, 1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 2. usuarios
-- ---------------------------------------------------------------------------
CREATE TABLE usuarios (
    id               INT          NOT NULL AUTO_INCREMENT,
    rol_id           INT          NOT NULL,
    usuario_login    VARCHAR(40)  NOT NULL,
    nombre_completo  VARCHAR(100) NOT NULL,
    correo           VARCHAR(120) NOT NULL,
    clave_hash       VARCHAR(100) NOT NULL,
    ultimo_acceso    DATETIME     NULL,
    activo           TINYINT(1)   NOT NULL DEFAULT 1,
    creado_en        DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en   DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_usuarios_login  UNIQUE (usuario_login),
    CONSTRAINT uq_usuarios_correo UNIQUE (correo),
    CONSTRAINT ck_usuarios_login  CHECK (CHAR_LENGTH(usuario_login) >= 4),
    CONSTRAINT ck_usuarios_correo CHECK (correo LIKE '%_@_%._%'),
    CONSTRAINT ck_usuarios_activo CHECK (activo IN (0, 1)),
    INDEX idx_usuarios_rol (rol_id),
    CONSTRAINT fk_usuarios_roles
        FOREIGN KEY (rol_id) REFERENCES roles (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 3. bitacora (auditoría: registro de eventos y operaciones)
-- ---------------------------------------------------------------------------
CREATE TABLE bitacora (
    id             BIGINT       NOT NULL AUTO_INCREMENT,
    usuario_id     INT          NULL,
    usuario_login  VARCHAR(40)  NULL,
    fecha          DATETIME(3)  NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
    accion         VARCHAR(20)  NOT NULL,
    entidad        VARCHAR(40)  NULL,
    entidad_id     VARCHAR(40)  NULL,
    ruta           VARCHAR(200) NULL,
    codigo_http    SMALLINT     NULL,
    ip             VARCHAR(45)  NULL,
    detalle        TEXT         NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_bitacora_accion CHECK (accion IN (
        'LOGIN_OK', 'LOGIN_FALLIDO', 'CREAR', 'ACTUALIZAR',
        'ELIMINAR', 'CAMBIO_ESTADO', 'EXPORTAR', 'ERROR'
    )),
    CONSTRAINT ck_bitacora_codigo CHECK (codigo_http IS NULL OR codigo_http BETWEEN 100 AND 599),
    INDEX idx_bitacora_fecha   (fecha),
    INDEX idx_bitacora_usuario (usuario_id, fecha),
    INDEX idx_bitacora_entidad (entidad, entidad_id),
    CONSTRAINT fk_bitacora_usuarios
        FOREIGN KEY (usuario_id) REFERENCES usuarios (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- Semilla base de roles y usuarios (clave temporal de prueba: Cambiar#2026)
-- ---------------------------------------------------------------------------
INSERT INTO roles (codigo, nombre) VALUES
    ('ADMINISTRADOR', 'Administrador'),
    ('RECEPCIONISTA', 'Recepcionista'),
    ('MECANICO', 'Mecánico'),
    ('ALMACEN', 'Almacén');

INSERT INTO usuarios (rol_id, usuario_login, nombre_completo, correo, clave_hash, activo)
VALUES
    ((SELECT id FROM roles WHERE codigo = 'ADMINISTRADOR'), 'admin', 'Administrador del Sistema', 'admin@autotaller.local',
     '$2b$11$txagfXtmRbAgvt918cs3p.RPnzDqzDpBc6uCdlDbH7FdpTrZKGwpW', 1),
    ((SELECT id FROM roles WHERE codigo = 'RECEPCIONISTA'), 'recepcion', 'Recepción Taller', 'recepcion@autotaller.local',
     '$2b$11$Py3Hv.1/MSJ.5mtkmCQhyOyD.Ej08gJTYRHr0RifAhr61WwAEf1Aq', 1),
    ((SELECT id FROM roles WHERE codigo = 'MECANICO'), 'mecanico', 'Mecánico de Prueba', 'mecanico@autotaller.local',
     '$2b$11$I1skQO4DvJ8oEIMBmdyPz.Kc1rh9HDcxj8u5/t.f8XrtbnMzueFte', 1),
    ((SELECT id FROM roles WHERE codigo = 'ALMACEN'), 'almacen', 'Encargado de Almacén', 'almacen@autotaller.local',
     '$2b$11$RxwVGWV2z3GdEK6lfzj4o.Gkg7YpgfM8SDsWDEhV6B0emd3ywsijq', 1),
    ((SELECT id FROM roles WHERE codigo = 'RECEPCIONISTA'), 'inactivo', 'Usuario Inactivo', 'inactivo@autotaller.local',
     '$2b$11$UwU7sdNUSyg8qwMx9U9T8eejXsvNpOtqmo.0CT19iHOwVpSnFyAN6', 0);

-- ---------------------------------------------------------------------------
-- Privilegios DML sobre la base para la cuenta de la API (sin DDL)
-- ---------------------------------------------------------------------------
GRANT SELECT, INSERT, UPDATE, DELETE ON autotaller.* TO 'autotaller_api'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON autotaller.* TO 'autotaller_api'@'127.0.0.1';
GRANT SELECT ON autotaller.* TO 'autotaller_lectura'@'localhost';
GRANT SELECT ON autotaller.* TO 'autotaller_lectura'@'127.0.0.1';
FLUSH PRIVILEGES;