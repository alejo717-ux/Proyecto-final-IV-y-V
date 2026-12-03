-- =====================================================================
-- 04_esquema_ordenes.sql   |   Dueño: E4
-- Tablas: ordenes_trabajo, detalle_orden
-- Procedimiento: sp_cambiar_estado_orden (maquina de estados + entrega)
-- Motor: MariaDB / InnoDB / utf8mb4_unicode_ci
-- Ejecutar DESPUES de: 01 (usuarios), 02 (vehiculos, servicios) y
--                      03 (repuestos, de E3). Sin repuestos no crea detalle_orden.
-- =====================================================================

-- ---------------------------------------------------------------------
-- ordenes_trabajo
-- El numero visible es 'OT-' + id con ceros (se arma en C#, no se guarda).
-- Sin columna 'activo': una orden no se desactiva, se CANCELA.
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ordenes_trabajo (
    id                  INT          NOT NULL AUTO_INCREMENT,
    vehiculo_id         INT          NOT NULL,
    mecanico_id         INT          NULL,
    recibido_por        INT          NOT NULL,
    estado              VARCHAR(25)  NOT NULL DEFAULT 'RECIBIDA',
    prioridad           VARCHAR(10)  NOT NULL DEFAULT 'NORMAL',
    km_ingreso          INT          NOT NULL,
    problema_reportado  VARCHAR(500) NOT NULL,
    diagnostico         VARCHAR(500) NULL,
    fecha_ingreso       DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_promesa       DATETIME     NULL,
    fecha_entrega       DATETIME     NULL,
    creado_en           DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en      DATETIME     NULL     ON UPDATE CURRENT_TIMESTAMP,
    version             INT          NOT NULL DEFAULT 1,
    CONSTRAINT pk_ordenes_trabajo PRIMARY KEY (id),
    CONSTRAINT ck_ordenes_estado CHECK (estado IN
        ('RECIBIDA', 'EN_DIAGNOSTICO', 'EN_REPARACION', 'LISTA', 'ENTREGADA', 'CANCELADA')),
    CONSTRAINT ck_ordenes_prioridad CHECK (prioridad IN ('BAJA', 'NORMAL', 'ALTA', 'URGENTE')),
    CONSTRAINT ck_ordenes_km_ingreso CHECK (km_ingreso >= 0),
    CONSTRAINT ck_ordenes_fecha_promesa CHECK (fecha_promesa IS NULL OR fecha_promesa >= fecha_ingreso),
    CONSTRAINT ck_ordenes_fecha_entrega CHECK (fecha_entrega IS NULL OR fecha_entrega >= fecha_ingreso),
    CONSTRAINT ck_ordenes_entregada_con_fecha CHECK (estado <> 'ENTREGADA' OR fecha_entrega IS NOT NULL),
    CONSTRAINT fk_ordenes_vehiculos FOREIGN KEY (vehiculo_id)
        REFERENCES vehiculos (id) ON DELETE RESTRICT,
    CONSTRAINT fk_ordenes_mecanico FOREIGN KEY (mecanico_id)
        REFERENCES usuarios (id) ON DELETE RESTRICT,
    CONSTRAINT fk_ordenes_recibido_por FOREIGN KEY (recibido_por)
        REFERENCES usuarios (id) ON DELETE RESTRICT,
    INDEX idx_ordenes_vehiculo (vehiculo_id),
    INDEX idx_ordenes_mecanico (mecanico_id),
    INDEX idx_ordenes_estado_promesa (estado, fecha_promesa)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- detalle_orden
-- Cada linea es un SERVICIO o un REPUESTO (nunca ambos).
-- descripcion y precio_unitario son COPIA del catalogo al agregar la linea,
-- asi un cambio de precio posterior no altera ordenes ya creadas.
-- Sin columna 'activo'.
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS detalle_orden (
    id               INT           NOT NULL AUTO_INCREMENT,
    orden_id         INT           NOT NULL,
    tipo_item        VARCHAR(10)   NOT NULL,
    servicio_id      INT           NULL,
    repuesto_id      INT           NULL,
    descripcion      VARCHAR(150)  NOT NULL,
    cantidad         INT           NOT NULL DEFAULT 1,
    precio_unitario  DECIMAL(10,2) NOT NULL,
    subtotal         DECIMAL(12,2) AS (ROUND(cantidad * precio_unitario, 2)) STORED,
    creado_en        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en   DATETIME      NULL     ON UPDATE CURRENT_TIMESTAMP,
    version          INT           NOT NULL DEFAULT 1,
    CONSTRAINT pk_detalle_orden PRIMARY KEY (id),
    CONSTRAINT ck_detalle_tipo_item CHECK (tipo_item IN ('SERVICIO', 'REPUESTO')),
    CONSTRAINT ck_detalle_xor_item CHECK (
        (tipo_item = 'SERVICIO' AND servicio_id IS NOT NULL AND repuesto_id IS NULL) OR
        (tipo_item = 'REPUESTO' AND repuesto_id IS NOT NULL AND servicio_id IS NULL)),
    CONSTRAINT ck_detalle_cantidad CHECK (cantidad > 0),
    CONSTRAINT ck_detalle_precio CHECK (precio_unitario >= 0),
    CONSTRAINT fk_detalle_orden FOREIGN KEY (orden_id)
        REFERENCES ordenes_trabajo (id) ON DELETE RESTRICT,
    CONSTRAINT fk_detalle_servicios FOREIGN KEY (servicio_id)
        REFERENCES servicios (id) ON DELETE RESTRICT,
    CONSTRAINT fk_detalle_repuestos FOREIGN KEY (repuesto_id)
        REFERENCES repuestos (id) ON DELETE RESTRICT,
    INDEX idx_detalle_orden (orden_id),
    INDEX idx_detalle_servicio (servicio_id),
    INDEX idx_detalle_repuesto (repuesto_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- sp_cambiar_estado_orden
-- Unica via para cambiar el estado de una orden (una sola transaccion).
--
-- Saltos validos:
--   RECIBIDA       -> EN_DIAGNOSTICO | CANCELADA
--   EN_DIAGNOSTICO -> EN_REPARACION  | CANCELADA
--   EN_REPARACION  -> LISTA
--   LISTA          -> ENTREGADA      | EN_REPARACION (regreso)
--   ENTREGADA y CANCELADA son finales.
-- Cualquier otro salto => error con mensaje que empieza con '409:'.
-- Orden inexistente    => mensaje que empieza con '404:'.
--
-- Al pasar a ENTREGADA:
--   1. verifica stock de cada repuesto (si falta alguno => '409:' y no se guarda nada)
--   2. descuenta el stock
--   3. guarda fecha_entrega
--   4. sube km_actual del vehiculo (nunca lo baja)
--   5. calcula proximo_mant_km y proximo_mant_fecha con el MENOR intervalo
--      de los servicios de la orden (si ninguno tiene intervalo, no los toca)
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_cambiar_estado_orden;

DELIMITER $$
CREATE PROCEDURE sp_cambiar_estado_orden(
    IN p_orden_id     INT,
    IN p_nuevo_estado VARCHAR(25)
)
BEGIN
    DECLARE v_estado        VARCHAR(25) DEFAULT NULL;
    DECLARE v_vehiculo_id   INT         DEFAULT NULL;
    DECLARE v_km_ingreso    INT         DEFAULT NULL;
    DECLARE v_km_vehiculo   INT         DEFAULT NULL;
    DECLARE v_km_nuevo      INT         DEFAULT NULL;
    DECLARE v_faltantes     INT         DEFAULT 0;
    DECLARE v_intervalo_km  INT         DEFAULT NULL;
    DECLARE v_intervalo_mes SMALLINT    DEFAULT NULL;
    DECLARE v_valido        TINYINT(1)  DEFAULT 0;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    -- Bloquea la orden para que nadie mas la cambie a la vez
    SELECT estado, vehiculo_id, km_ingreso
      INTO v_estado, v_vehiculo_id, v_km_ingreso
      FROM ordenes_trabajo
     WHERE id = p_orden_id
       FOR UPDATE;

    IF v_estado IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '404: La orden de trabajo no existe.';
    END IF;

    SET v_valido =
           (v_estado = 'RECIBIDA'       AND p_nuevo_estado IN ('EN_DIAGNOSTICO', 'CANCELADA'))
        OR (v_estado = 'EN_DIAGNOSTICO' AND p_nuevo_estado IN ('EN_REPARACION', 'CANCELADA'))
        OR (v_estado = 'EN_REPARACION'  AND p_nuevo_estado = 'LISTA')
        OR (v_estado = 'LISTA'          AND p_nuevo_estado IN ('ENTREGADA', 'EN_REPARACION'));

    IF v_valido = 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = '409: Cambio de estado no permitido para esta orden.';
    END IF;

    IF p_nuevo_estado = 'ENTREGADA' THEN
        -- 1. Stock suficiente para todos los repuestos (bloquea esas filas)
        SELECT COUNT(*) INTO v_faltantes
          FROM repuestos r
          JOIN (SELECT repuesto_id, SUM(cantidad) AS pedido
                  FROM detalle_orden
                 WHERE orden_id = p_orden_id AND tipo_item = 'REPUESTO'
                 GROUP BY repuesto_id) d ON d.repuesto_id = r.id
         WHERE r.stock < d.pedido
           FOR UPDATE;

        IF v_faltantes > 0 THEN
            SIGNAL SQLSTATE '45000'
                SET MESSAGE_TEXT = '409: Stock insuficiente para entregar la orden.';
        END IF;

        -- 2. Descuenta stock
        UPDATE repuestos r
          JOIN (SELECT repuesto_id, SUM(cantidad) AS pedido
                  FROM detalle_orden
                 WHERE orden_id = p_orden_id AND tipo_item = 'REPUESTO'
                 GROUP BY repuesto_id) d ON d.repuesto_id = r.id
           SET r.stock = r.stock - d.pedido;

        -- 4 y 5. Kilometraje y proximo mantenimiento del vehiculo
        SELECT km_actual INTO v_km_vehiculo
          FROM vehiculos WHERE id = v_vehiculo_id FOR UPDATE;
        SET v_km_nuevo = GREATEST(v_km_vehiculo, v_km_ingreso);

        SELECT MIN(s.intervalo_km), MIN(s.intervalo_meses)
          INTO v_intervalo_km, v_intervalo_mes
          FROM detalle_orden d
          JOIN servicios s ON s.id = d.servicio_id
         WHERE d.orden_id = p_orden_id AND d.tipo_item = 'SERVICIO';

        UPDATE vehiculos
           SET km_actual          = v_km_nuevo,
               proximo_mant_km    = IF(v_intervalo_km  IS NULL, proximo_mant_km,
                                       v_km_nuevo + v_intervalo_km),
               proximo_mant_fecha = IF(v_intervalo_mes IS NULL, proximo_mant_fecha,
                                       DATE_ADD(CURDATE(), INTERVAL v_intervalo_mes MONTH)),
               version            = version + 1
         WHERE id = v_vehiculo_id;
    END IF;

    -- 3. Cambia el estado (y guarda fecha_entrega si se entrega)
    UPDATE ordenes_trabajo
       SET estado        = p_nuevo_estado,
           fecha_entrega = IF(p_nuevo_estado = 'ENTREGADA', NOW(), fecha_entrega),
           version       = version + 1
     WHERE id = p_orden_id;

    COMMIT;

    SELECT id, estado, fecha_entrega, version
      FROM ordenes_trabajo
     WHERE id = p_orden_id;
END$$
DELIMITER ;
