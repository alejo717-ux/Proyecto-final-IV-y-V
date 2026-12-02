-- =====================================================================
-- 06_datos_clientes_servicios.sql   |   Dueño: E2
-- Datos de prueba: clientes, vehiculos, servicios
-- Ejecutar DESPUES de 02_esquema_clientes_servicios.sql
-- =====================================================================
-- ---------------------------------------------------------------------
-- clientes (ids 1 a 5)
-- ---------------------------------------------------------------------
INSERT INTO clientes (tipo_documento, numero_documento, nombre, apellido, telefono, correo, direccion) VALUES
('CEDULA',    '8-123-456',  'Carlos',  'Mendoza', '6001-1111', 'carlos.mendoza@correo.com', 'Chilibre, Panamá'),
('CEDULA',    '8-234-567',  'María',   'Rojas',   '6002-2222', 'maria.rojas@correo.com',    'Las Cumbres, Panamá'),
('CEDULA',    '4-345-678',  'Luis',    'Pérez',   '6003-3333', NULL,                        'David, Chiriquí'),
('RUC',       '155-678-90', 'Transportes del Istmo, S.A.', NULL, '6004-4444', 'flota@istmo.com', 'Zona Libre de Colón'),
('PASAPORTE', 'P1234567',   'John',    'Smith',   '6005-5555', 'john.smith@correo.com',     'Costa del Este, Panamá');

-- ---------------------------------------------------------------------
-- vehiculos (los de los clientes 1 a 4; el 5 queda sin vehiculo a proposito)
-- Algunos con proximo mantenimiento cercano para probar la alerta
-- (hoy = 2026-12-01: umbral 15 dias o 500 km)
-- ---------------------------------------------------------------------
INSERT INTO vehiculos (cliente_id, placa, marca, modelo, anio, color, km_actual, proximo_mant_fecha, proximo_mant_km) VALUES
(1, 'AB-1234', 'Toyota',  'Corolla', 2018, 'Blanco', 84500, '2026-12-10', 85000),  -- proximo por fecha y km
(1, 'CD-5678', 'Honda',   'Civic',   2020, 'Negro',  45200, '2027-03-15', 50000),  -- normal
(2, 'EF-9012', 'Kia',     'Rio',     2019, 'Rojo',   67800, NULL,         NULL),   -- sin mantenimiento programado
(3, 'GH-3456', 'Hyundai', 'Tucson',  2021, 'Gris',   32100, '2026-12-12', 35000),  -- proximo por fecha
(4, 'IJ-7890', 'Nissan',  'Frontier',2017, 'Plata',  152300,'2027-01-20', 152700); -- proximo por km (faltan 400)

-- ---------------------------------------------------------------------
-- servicios (catalogo del taller)
-- intervalo_km / intervalo_meses se usan para calcular el proximo mantenimiento
-- ---------------------------------------------------------------------
INSERT INTO servicios (codigo, nombre, descripcion, precio, intervalo_km, intervalo_meses) VALUES
('SRV-001', 'Cambio de aceite y filtro',  'Aceite sintetico y filtro de aceite',            35.00,  5000,  6),
('SRV-002', 'Alineacion y balanceo',      'Alineacion computarizada y balanceo de 4 llantas',40.00, 10000, 12),
('SRV-003', 'Revision de frenos',         'Inspeccion de pastillas, discos y liquido',      25.00, 10000, 12),
('SRV-004', 'Cambio de pastillas',        'Cambio de pastillas delanteras o traseras',      60.00, 30000, 24),
('SRV-005', 'Afinamiento completo',       'Bujias, filtros y limpieza de inyectores',      120.00, 20000, 12),
('SRV-006', 'Diagnostico por escaner',    'Lectura de codigos de falla con escaner OBD2',   20.00, NULL,  NULL),
('SRV-007', 'Cambio de bateria',          'Instalacion de bateria nueva (mano de obra)',    15.00, NULL,  NULL);
