-- ============================================================================
-- AutoTaller Pro - Bloque 1: Seguridad, Auditoría y Notificaciones
-- Orden de ejecución: #1 (antes de los Bloques 2, 3 y 4)
-- Fuente: Modelo de datos · Sección 4.1 + 4.3 (notificaciones)
-- ============================================================================

USE autotaller_pro;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;   -- temporal mientras se crean las tablas

-- ---------------------------------------------------------------------------
-- 1. ROLES
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS roles (
    id              INT             NOT NULL AUTO_INCREMENT,
    nombre          VARCHAR(30)     NOT NULL,
    descripcion     VARCHAR(150)    NULL,
    activo          TINYINT(1)      NOT NULL DEFAULT 1,
    creado_en       DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en  DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    version         INT             NOT NULL DEFAULT 1,

    PRIMARY KEY (id),
    CONSTRAINT uq_roles_nombre UNIQUE (nombre),
    CONSTRAINT ck_roles_activo CHECK (activo IN (0,1)),
    CONSTRAINT ck_roles_version CHECK (version >= 1)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 2. PERMISOS
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS permisos (
    id              INT             NOT NULL AUTO_INCREMENT,
    codigo          VARCHAR(60)     NOT NULL,
    modulo          VARCHAR(30)     NOT NULL,
    accion          VARCHAR(30)     NOT NULL,
    descripcion     VARCHAR(150)    NULL,
    creado_en       DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    CONSTRAINT uq_permisos_codigo UNIQUE (codigo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 3. ROL_PERMISO (única tabla con ON DELETE CASCADE)
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS rol_permiso (
    rol_id          INT             NOT NULL,
    permiso_id      INT             NOT NULL,
    creado_en       DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (rol_id, permiso_id),
    CONSTRAINT fk_rol_permiso_rol
        FOREIGN KEY (rol_id) REFERENCES roles(id)
        ON UPDATE RESTRICT ON DELETE CASCADE,
    CONSTRAINT fk_rol_permiso_permiso
        FOREIGN KEY (permiso_id) REFERENCES permisos(id)
        ON UPDATE RESTRICT ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 4. USUARIOS
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS usuarios (
    id                  INT             NOT NULL AUTO_INCREMENT,
    rol_id              INT             NOT NULL,
    nombre_usuario      VARCHAR(40)     NOT NULL,
    nombre_completo     VARCHAR(100)    NOT NULL,
    correo              VARCHAR(120)    NOT NULL,
    clave_hash          VARCHAR(100)    NOT NULL,
    debe_cambiar_clave  TINYINT(1)      NOT NULL DEFAULT 1,
    intentos_fallidos   TINYINT         NOT NULL DEFAULT 0,
    bloqueado_hasta     DATETIME        NULL,
    ultimo_acceso       DATETIME        NULL,
    activo              TINYINT(1)      NOT NULL DEFAULT 1,
    creado_en           DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en      DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    version             INT             NOT NULL DEFAULT 1,

    PRIMARY KEY (id),
    CONSTRAINT uq_usuarios_nombre_usuario UNIQUE (nombre_usuario),
    CONSTRAINT uq_usuarios_correo UNIQUE (correo),
    CONSTRAINT ck_usuarios_activo CHECK (activo IN (0,1)),
    CONSTRAINT ck_usuarios_debe_cambiar CHECK (debe_cambiar_clave IN (0,1)),
    CONSTRAINT ck_usuarios_version CHECK (version >= 1),
    CONSTRAINT ck_usuarios_intentos CHECK (intentos_fallidos BETWEEN 0 AND 20),
    CONSTRAINT fk_usuarios_rol
        FOREIGN KEY (rol_id) REFERENCES roles(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 5. BITACORA (inmutable – solo inserción)
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS bitacora (
    id              BIGINT          NOT NULL AUTO_INCREMENT,
    usuario_id      INT             NULL,
    usuario_nombre  VARCHAR(40)     NULL,
    fecha           DATETIME(3)     NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
    accion          VARCHAR(20)     NOT NULL,
    entidad         VARCHAR(40)     NULL,
    entidad_id      VARCHAR(40)     NULL,
    metodo_http     VARCHAR(7)      NULL,
    ruta            VARCHAR(200)    NULL,
    codigo_http     SMALLINT        NULL,
    ip              VARCHAR(45)     NULL,
    trace_id        VARCHAR(40)     NULL,
    detalle         JSON            NULL,

    PRIMARY KEY (id),
    INDEX idx_bitacora_fecha (fecha),
    INDEX idx_bitacora_usuario (usuario_id, fecha),
    INDEX idx_bitacora_entidad (entidad, entidad_id),
    CONSTRAINT fk_bitacora_usuario
        FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 6. NOTIFICACIONES
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS notificaciones (
    id                  INT             NOT NULL AUTO_INCREMENT,
    tipo                VARCHAR(25)     NOT NULL,
    severidad           VARCHAR(8)      NOT NULL DEFAULT 'INFO',
    titulo              VARCHAR(100)    NOT NULL,
    mensaje             VARCHAR(300)    NOT NULL,
    destino_usuario_id  INT             NULL,
    destino_rol_id      INT             NULL,
    entidad             VARCHAR(40)     NULL,
    entidad_id          INT             NULL,
    clave_unica         VARCHAR(100)    NOT NULL,
    leida               TINYINT(1)      NOT NULL DEFAULT 0,
    leida_en            DATETIME        NULL,
    -- Columna generada (única notificación pendiente por clave)
    clave_pendiente     VARCHAR(100)    AS (IF(leida = 0, clave_unica, NULL)) STORED,
    creado_en           DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    CONSTRAINT uq_notif_pendiente UNIQUE (clave_pendiente),
    CONSTRAINT ck_notif_severidad CHECK (severidad IN ('INFO','AVISO','CRITICA')),
    CONSTRAINT ck_notif_leida CHECK (leida IN (0,1)),
    CONSTRAINT ck_notif_destino CHECK (destino_usuario_id IS NOT NULL OR destino_rol_id IS NOT NULL),
    CONSTRAINT fk_notificaciones_usuario
        FOREIGN KEY (destino_usuario_id) REFERENCES usuarios(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    CONSTRAINT fk_notificaciones_rol
        FOREIGN KEY (destino_rol_id) REFERENCES roles(id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;