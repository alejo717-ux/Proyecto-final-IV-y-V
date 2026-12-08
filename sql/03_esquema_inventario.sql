-- ============================================================================
-- AutoTaller Pro LITE-2 · 03_esquema_inventario.sql (dueño: E3)
-- Tablas: repuestos, alertas
-- Sin columna version. Estilo alineado con 01_base.sql y 02_esquema_clientes_servicios.sql.
-- Ejecutar DESPUÉS de 02_esquema_clientes_servicios.sql.
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

-- ---------------------------------------------------------------------------
-- 1. repuestos (inventario)
--    El precio de venta NO se guarda: lo calcula Repuesto.CalcularPrecioVenta()
--    en C# como costo × (1 + margen_pct / 100).
-- ---------------------------------------------------------------------------
CREATE TABLE repuestos (
    id              INT           NOT NULL AUTO_INCREMENT,
    codigo          VARCHAR(30)   NOT NULL,
    nombre          VARCHAR(100)  NOT NULL,
    descripcion     VARCHAR(250)  NULL,
    costo           DECIMAL(10,2) NOT NULL,
    margen_pct      DECIMAL(5,2)  NOT NULL DEFAULT 30.00,
    stock           INT           NOT NULL DEFAULT 0,
    stock_minimo    INT           NOT NULL DEFAULT 5,
    activo          TINYINT(1)    NOT NULL DEFAULT 1,
    creado_en       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_repuestos_codigo       UNIQUE (codigo),
    CONSTRAINT ck_repuestos_costo        CHECK (costo >= 0),
    CONSTRAINT ck_repuestos_margen       CHECK (margen_pct BETWEEN 0 AND 500),
    CONSTRAINT ck_repuestos_stock        CHECK (stock >= 0),
    CONSTRAINT ck_repuestos_stock_minimo CHECK (stock_minimo >= 0),
    CONSTRAINT ck_repuestos_activo       CHECK (activo IN (0, 1)),
    INDEX idx_repuestos_nombre (nombre)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 2. alertas (las genera MotorAlertas; no tiene claves foráneas)
--    clave_unica identifica de qué trata la alerta, p. ej. 'STOCK_BAJO:repuesto:12'.
--    clave_pendiente vale clave_unica mientras la alerta NO está leída y NULL
--    cuando ya se leyó. Con UNIQUE sobre ella no puede haber dos alertas
--    pendientes iguales; cuando se marca leída, la misma alerta puede volver
--    a crearse si el problema sigue.
-- ---------------------------------------------------------------------------
CREATE TABLE alertas (
    id               INT          NOT NULL AUTO_INCREMENT,
    tipo             VARCHAR(25)  NOT NULL,
    mensaje          VARCHAR(300) NOT NULL,
    clave_unica      VARCHAR(100) NOT NULL,
    leida            TINYINT(1)   NOT NULL DEFAULT 0,
    clave_pendiente  VARCHAR(100) AS (IF(leida = 0, clave_unica, NULL)) STORED,
    creado_en        DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_alertas_clave_pendiente UNIQUE (clave_pendiente),
    CONSTRAINT ck_alertas_tipo  CHECK (tipo IN ('STOCK_BAJO', 'MANTENIMIENTO_PROXIMO')),
    CONSTRAINT ck_alertas_leida CHECK (leida IN (0, 1)),
    INDEX idx_alertas_leida (leida, creado_en)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
