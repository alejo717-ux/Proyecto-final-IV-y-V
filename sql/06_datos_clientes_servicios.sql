-- ============================================================================
-- AutoTaller Pro LITE-2 · 06_datos_clientes_servicios.sql (dueño: E2)
-- Datos de prueba: clientes, vehiculos, servicios
-- Ejecutar DESPUÉS de 02_clientes_servicios.sql
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

-- clientes
INSERT INTO clientes (tipo_documento, numero_documento, nombre, apellido, telefono, correo, direccion) VALUES
('CEDULA',    '8-123-456',  'Carlos',  'Mendoza', '6001-1111', 'carlos.mendoza@correo.com', 'Chilibre, Panamá'),
('CEDULA',    '8-234-567',  'María',   'Rojas',   '6002-2222', 'maria.rojas@correo.com',    'Las Cumbres, Panamá'),
('CEDULA',    '4-345-678',  'Luis',    'Pérez',   '6003-3333', NULL,                        'David, Chiriquí'),
('RUC',       '155-678-90', 'Transportes del Istmo, S.A.', NULL, '6004-4444', 'flota@istmo.com', 'Zona Libre de Colón'),
('PASAPORTE', 'P1234567',   'John',    'Smith',   '6005-5555', 'john.smith@correo.com',     'Costa del Este, Panamá');

-- vehiculos
INSERT INTO vehiculos (cliente_id, placa, marca, modelo, anio, color, km_actual, proximo_mant_fecha, proximo_mant_km) VALUES
(1, 'AB-1234', 'Toyota',  'Corolla',  2018, 'Blanco', 84500, '2026-12-10', 85000),
(1, 'CD-5678', 'Honda',   'Civic',    2020, 'Negro',  45200, '2027-03-15', 50000),
(2, 'EF-9012', 'Kia',     'Rio',      2019, 'Rojo',   67800, NULL,         NULL),
(3, 'GH-3456', 'Hyundai', 'Tucson',   2021, 'Gris',   32100, '2026-12-12', 35000),
(4, 'IJ-7890', 'Nissan',  'Frontier', 2017, 'Plata', 152300, '2027-01-20', 152700);

-- servicios
INSERT INTO servicios (codigo, nombre, descripcion, precio, intervalo_km, intervalo_meses) VALUES
('SRV-001', 'Cambio de aceite y filtro',  'Aceite sintético y filtro de aceite',              35.00,  5000,  6),
('SRV-002', 'Alineación y balanceo',      'Alineación computarizada y balanceo de 4 llantas', 40.00, 10000, 12),
('SRV-003', 'Revisión de frenos',         'Inspección de pastillas, discos y líquido',        25.00, 10000, 12),
('SRV-004', 'Cambio de pastillas',        'Cambio de pastillas delanteras o traseras',        60.00, 30000, 24),
('SRV-005', 'Afinamiento completo',       'Bujías, filtros y limpieza de inyectores',        120.00, 20000, 12),
('SRV-006', 'Diagnóstico por escáner',    'Lectura de códigos de falla con escáner OBD2',     20.00,  NULL, NULL),
('SRV-007', 'Cambio de batería',          'Instalación de batería nueva (mano de obra)',      15.00,  NULL, NULL);

-- Datos adicionales para completar la semilla del plan (8 clientes, 10 vehículos).
-- Sin mantenimiento próximo, para no llenar la campana de alertas.
INSERT INTO clientes (tipo_documento, numero_documento, nombre, apellido, telefono, correo, direccion) VALUES
('CEDULA', '8-456-789',  'Ana',   'González', '6006-6666', 'ana.gonzalez@correo.com', 'San Miguelito, Panamá'),
('CEDULA', '9-567-890',  'Pedro', 'Castillo', '6007-7777', NULL,                      'Santiago, Veraguas'),
('CEDULA', '6-678-901',  'Sofía', 'Herrera',  '6008-8888', 'sofia.herrera@correo.com','Chitré, Herrera');

INSERT INTO vehiculos (cliente_id, placa, marca, modelo, anio, color, km_actual, proximo_mant_fecha, proximo_mant_km) VALUES
((SELECT id FROM clientes WHERE numero_documento = '8-456-789'), 'KL-1122', 'Mazda',      '3',        2022, 'Azul',   21000, '2027-05-10', 25000),
((SELECT id FROM clientes WHERE numero_documento = '8-456-789'), 'MN-3344', 'Toyota',     'Hilux',    2019, 'Blanco', 98000, NULL, NULL),
((SELECT id FROM clientes WHERE numero_documento = '9-567-890'), 'OP-5566', 'Suzuki',     'Swift',    2021, 'Rojo',   38000, '2027-04-02', 45000),
((SELECT id FROM clientes WHERE numero_documento = '9-567-890'), 'QR-7788', 'Ford',       'Ranger',   2018, 'Gris',  120500, NULL, NULL),
((SELECT id FROM clientes WHERE numero_documento = '6-678-901'), 'ST-9900', 'Mitsubishi', 'Outlander',2020, 'Negro',  56000, '2027-06-18', 60000);
