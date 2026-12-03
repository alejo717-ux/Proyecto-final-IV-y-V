-- =====================================================================
-- 08_datos_ordenes.sql   |   Dueño: E4
-- Datos de prueba: ordenes_trabajo, detalle_orden
-- Ejecutar DESPUES de: 04_esquema_ordenes.sql, 06_datos_clientes_servicios.sql
--                      y los datos de E3 (repuestos) y E1 (usuarios).
-- Usa el primer usuario existente como recibido_por y mecanico.
-- (hoy = 2026-12-01: umbral de atraso = fecha_promesa vencida)
-- =====================================================================
SET @usr = (SELECT MIN(id) FROM usuarios);

-- ---------------------------------------------------------------------
-- ordenes_trabajo (ids 1 a 5, una por estado util para probar)
-- ---------------------------------------------------------------------
INSERT INTO ordenes_trabajo
    (vehiculo_id, mecanico_id, recibido_por, estado, prioridad, km_ingreso,
     problema_reportado, diagnostico, fecha_ingreso, fecha_promesa, fecha_entrega) VALUES
(1, NULL, @usr, 'RECIBIDA',       'NORMAL',  84500, 'Cambio de aceite y ruido al frenar',        NULL,                              '2026-12-01 08:30:00', '2026-12-03 17:00:00', NULL),
(2, @usr, @usr, 'EN_DIAGNOSTICO', 'BAJA',    45200, 'Vibracion en el volante a alta velocidad',  NULL,                              '2026-11-30 09:00:00', '2026-12-04 17:00:00', NULL),
(4, @usr, @usr, 'EN_REPARACION',  'ALTA',    32100, 'Frenos chillan y pedal blando',             'Pastillas delanteras gastadas',   '2026-11-24 10:15:00', '2026-11-28 17:00:00', NULL),  -- ATRASADA (promesa vencida)
(5, @usr, @usr, 'LISTA',          'NORMAL',  152300,'Mantenimiento general de flota',            'Aceite y alineacion necesarios',  '2026-11-27 07:45:00', '2026-12-02 17:00:00', NULL),
(1, @usr, @usr, 'ENTREGADA',      'URGENTE', 83900, 'No enciende por la manana',                 'Bateria agotada',                 '2026-11-10 08:00:00', '2026-11-10 17:00:00', '2026-11-10 16:20:00');

-- ---------------------------------------------------------------------
-- detalle_orden: servicios (descripcion y precio copiados del catalogo)
-- ---------------------------------------------------------------------
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 1, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-001';
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 1, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-003';
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 2, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-006';
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 3, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-004';
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 4, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-001';
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 4, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-002';
INSERT INTO detalle_orden (orden_id, tipo_item, servicio_id, descripcion, cantidad, precio_unitario)
SELECT 5, 'SERVICIO', s.id, s.nombre, 1, s.precio FROM servicios s WHERE s.codigo = 'SRV-007';

-- ---------------------------------------------------------------------
-- detalle_orden: repuestos (toma los primeros repuestos que haya cargado E3;
-- si todavia no hay, estos INSERT no agregan nada y no fallan)
-- precio_unitario = costo + margen (mismo calculo de CalcularPrecioVenta)
-- ---------------------------------------------------------------------
INSERT INTO detalle_orden (orden_id, tipo_item, repuesto_id, descripcion, cantidad, precio_unitario)
SELECT 3, 'REPUESTO', r.id, r.nombre, 1, ROUND(r.costo * (1 + r.margen_pct / 100), 2)
  FROM repuestos r ORDER BY r.id LIMIT 1;
INSERT INTO detalle_orden (orden_id, tipo_item, repuesto_id, descripcion, cantidad, precio_unitario)
SELECT 4, 'REPUESTO', r.id, r.nombre, 2, ROUND(r.costo * (1 + r.margen_pct / 100), 2)
  FROM repuestos r ORDER BY r.id LIMIT 1 OFFSET 1;
INSERT INTO detalle_orden (orden_id, tipo_item, repuesto_id, descripcion, cantidad, precio_unitario)
SELECT 5, 'REPUESTO', r.id, r.nombre, 1, ROUND(r.costo * (1 + r.margen_pct / 100), 2)
  FROM repuestos r ORDER BY r.id LIMIT 1 OFFSET 2;
