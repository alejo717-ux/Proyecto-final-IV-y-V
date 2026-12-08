-- ============================================================================
-- AutoTaller Pro LITE-2 · 04_ordenes.sql (dueño: E4)
-- Tablas: ordenes_trabajo, detalle_orden
-- 5 estados: RECIBIDA, EN_REPARACION, LISTA, ENTREGADA, CANCELADA
-- Sin columna version, sin prioridad, sin stored procedures.
-- Stock se descuenta en C# al entregar (OrdenBD / OrdenServicio).
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

-- ---------------------------------------------------------------------------
-- 1. ordenes_trabajo
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ordenes_trabajo (
    id                  INT          NOT NULL AUTO_INCREMENT,
    vehiculo_id         INT          NOT NULL,
    mecanico_id         INT          NULL,
    estado              VARCHAR(25)  NOT NULL DEFAULT 'RECIBIDA',
    km_ingreso          INT          NOT NULL,
    problema            VARCHAR(500) NOT NULL,
    fecha_ingreso       DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_entrega       DATETIME     NULL,
    activo              TINYINT(1)   NOT NULL DEFAULT 1,
    creado_en           DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT ck_ordenes_estado CHECK (estado IN (
        'RECIBIDA', 'EN_REPARACION', 'LISTA', 'ENTREGADA', 'CANCELADA')),
    CONSTRAINT ck_ordenes_km_ingreso CHECK (km_ingreso >= 0),
    CONSTRAINT ck_ordenes_activo CHECK (activo IN (0, 1)),
    INDEX idx_ordenes_vehiculo (vehiculo_id),
    INDEX idx_ordenes_mecanico (mecanico_id),
    INDEX idx_ordenes_estado   (estado),
    CONSTRAINT fk_ordenes_vehiculos
        FOREIGN KEY (vehiculo_id) REFERENCES vehiculos (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    CONSTRAINT fk_ordenes_mecanico
        FOREIGN KEY (mecanico_id) REFERENCES usuarios (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 2. detalle_orden
--    Solo uno de servicio_id / repuesto_id puede tener valor.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS detalle_orden (
    id               INT           NOT NULL AUTO_INCREMENT,
    orden_id         INT           NOT NULL,
    servicio_id      INT           NULL,
    repuesto_id      INT           NULL,
    descripcion      VARCHAR(150)  NOT NULL,
    cantidad         INT           NOT NULL DEFAULT 1,
    precio_unitario  DECIMAL(10,2) NOT NULL,
    creado_en        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT ck_detalle_xor_item CHECK (
        (servicio_id IS NOT NULL AND repuesto_id IS NULL) OR
        (servicio_id IS NULL AND repuesto_id IS NOT NULL)
    ),
    CONSTRAINT ck_detalle_cantidad CHECK (cantidad > 0),
    CONSTRAINT ck_detalle_precio CHECK (precio_unitario >= 0),
    INDEX idx_detalle_orden (orden_id),
    CONSTRAINT fk_detalle_orden
        FOREIGN KEY (orden_id) REFERENCES ordenes_trabajo (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    CONSTRAINT fk_detalle_servicios
        FOREIGN KEY (servicio_id) REFERENCES servicios (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    CONSTRAINT fk_detalle_repuestos
        FOREIGN KEY (repuesto_id) REFERENCES repuestos (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- Semilla (8 órdenes en distintos estados)
-- ---------------------------------------------------------------------------
SET @usr = (SELECT MIN(id) FROM usuarios WHERE activo = 1);

INSERT INTO ordenes_trabajo
    (vehiculo_id, mecanico_id, estado, km_ingreso, problema, fecha_ingreso, fecha_entrega, activo)
VALUES
(1, NULL,  'RECIBIDA',       84500, 'Cambio de aceite y ruido al frenar',        '2026-12-01 08:30:00', NULL,                  1),
(2, @usr,  'EN_REPARACION',  45200, 'Vibración en el volante a alta velocidad', '2026-11-30 09:00:00', NULL,                  1),
(4, @usr,  'EN_REPARACION',  32100, 'Frenos chillan y pedal blando',            '2026-11-24 10:15:00', NULL,                  1),
(5, @usr,  'LISTA',          152300,'Mantenimiento general de flota',           '2026-11-27 07:45:00', NULL,                  1),
(1, @usr,  'ENTREGADA',      83900, 'No enciende por la mañana',                '2026-11-10 08:00:00', '2026-11-10 16:20:00', 1),
(3, NULL,  'RECIBIDA',       67800, 'Revisión general y cambio de filtros',     '2026-12-02 10:00:00', NULL,                  1),
(6, @usr,  'LISTA',          18500, 'Alineación y balanceo',                    '2026-11-28 14:00:00', NULL,                  1),
(7, NULL,  'CANCELADA',      72000, 'Cliente desistió del servicio',            '2026-11-20 11:00:00', NULL,                  0);

-- Detalles (servicios)
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 1, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-001';
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 1, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-003';
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 2, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-006';
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 3, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-004';
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 4, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-001';
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 4, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-002';
INSERT INTO detalle_orden (orden_id, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 5, s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-007';

-- Detalles (repuestos)
INSERT INTO detalle_orden (orden_id, repuesto_id, descripcion, cantidad, precio_unitario)
SELECT 3, r.id, r.nombre, 1, ROUND(r.costo * (1 + r.margen_pct / 100), 2)
  FROM repuestos r ORDER BY r.id LIMIT 1;
INSERT INTO detalle_orden (orden_id, repuesto_id, descripcion, cantidad, precio_unitario)
SELECT 4, r.id, r.nombre, 2, ROUND(r.costo * (1 + r.margen_pct / 100), 2)
  FROM repuestos r ORDER BY r.id LIMIT 1 OFFSET 1;
INSERT INTO detalle_orden (orden_id, repuesto_id, descripcion, cantidad, precio_unitario)
SELECT 5, r.id, r.nombre, 1, ROUND(r.costo * (1 + r.margen_pct / 100), 2)
  FROM repuestos r ORDER BY r.id LIMIT 1 OFFSET 2;