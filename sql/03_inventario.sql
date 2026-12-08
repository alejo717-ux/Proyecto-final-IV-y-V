-- ============================================================================
-- AutoTaller Pro LITE-2 · 03_inventario.sql (dueño: E3)
-- Tablas: repuestos, alertas
-- Semilla: 12 repuestos (varios con stock bajo)
-- La tabla alertas empieza vacía (la llena MotorAlertas)
-- Sin columna version.
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

-- ---------------------------------------------------------------------------
-- 1. repuestos
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS repuestos (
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
-- 2. alertas
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS alertas (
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

-- ---------------------------------------------------------------------------
-- Semilla repuestos (stock bajo: REP-003, REP-005, REP-007, REP-011)
-- ---------------------------------------------------------------------------
INSERT INTO repuestos (codigo, nombre, descripcion, costo, margen_pct, stock, stock_minimo) VALUES
('REP-001', 'Filtro de aceite',             'Filtro de aceite universal para motores 1.6 a 2.0',  4.50, 40.00, 25,  5),
('REP-002', 'Aceite sintético 5W-30',       'Galón de aceite sintético 5W-30',                   18.00, 30.00, 12,  6),
('REP-003', 'Filtro de aire',               'Filtro de aire de motor para sedán compacto',        7.25, 35.00,  3,  5),
('REP-004', 'Pastillas de freno delanteras','Juego de 4 pastillas cerámicas',                    22.00, 35.00,  8,  4),
('REP-005', 'Disco de freno',               'Disco de freno ventilado delantero',                38.00, 30.00,  2,  2),
('REP-006', 'Bujía de iridio',              'Bujía de iridio de larga duración',                  6.80, 45.00, 40, 10),
('REP-007', 'Batería 12V 60Ah',             'Batería libre de mantenimiento',                    85.00, 25.00,  1,  3),
('REP-008', 'Líquido de frenos DOT 4',      'Botella de 500 ml',                                  5.50, 40.00, 15,  5),
('REP-009', 'Correa de distribución',       'Kit de correa de distribución con tensor',          65.00, 30.00,  4,  2),
('REP-010', 'Refrigerante',                 'Galón de refrigerante listo para usar',              9.90, 35.00, 10,  4),
('REP-011', 'Escobillas limpiaparabrisas',  'Par de escobillas de 20 y 22 pulgadas',              8.00, 50.00,  0,  4),
('REP-012', 'Filtro de combustible',        'Filtro de combustible para motores a gasolina',     11.40, 35.00,  9,  3);