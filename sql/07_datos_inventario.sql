-- ============================================================================
-- AutoTaller Pro LITE-2 · 07_datos_inventario.sql (dueño: E3)
-- Datos de prueba: 12 repuestos (4 con stock bajo para demostrar las alertas)
-- Ejecutar DESPUÉS de 03_esquema_inventario.sql
-- La tabla alertas empieza vacía: la llena MotorAlertas al consultar GET /api/alertas.
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

INSERT INTO repuestos (codigo, nombre, descripcion, costo, margen_pct, stock, stock_minimo) VALUES
('REP-001', 'Filtro de aceite',          'Filtro de aceite universal para motores 1.6 a 2.0',     4.50, 40.00, 25,  5),
('REP-002', 'Aceite sintético 5W-30',    'Galón de aceite sintético 5W-30',                       18.00, 30.00, 12,  6),
('REP-003', 'Filtro de aire',            'Filtro de aire de motor para sedán compacto',            7.25, 35.00,  3,  5),
('REP-004', 'Pastillas de freno delanteras', 'Juego de 4 pastillas cerámicas',                   22.00, 35.00,  8,  4),
('REP-005', 'Disco de freno',            'Disco de freno ventilado delantero',                    38.00, 30.00,  2,  2),
('REP-006', 'Bujía de iridio',           'Bujía de iridio de larga duración',                      6.80, 45.00, 40, 10),
('REP-007', 'Batería 12V 60Ah',          'Batería libre de mantenimiento',                        85.00, 25.00,  1,  3),
('REP-008', 'Líquido de frenos DOT 4',   'Botella de 500 ml',                                      5.50, 40.00, 15,  5),
('REP-009', 'Correa de distribución',    'Kit de correa de distribución con tensor',              65.00, 30.00,  4,  2),
('REP-010', 'Refrigerante',              'Galón de refrigerante listo para usar',                  9.90, 35.00, 10,  4),
('REP-011', 'Escobillas limpiaparabrisas', 'Par de escobillas de 20 y 22 pulgadas',               8.00, 50.00,  0,  4),
('REP-012', 'Filtro de combustible',     'Filtro de combustible para motores a gasolina',          11.40, 35.00,  9,  3);

-- Stock bajo (stock <= stock_minimo): REP-003, REP-005, REP-007 y REP-011.
