-- ============================================================================
-- AutoTaller Pro LITE-2 · 02_clientes_servicios.sql (dueño: E2)
-- Tablas: clientes, vehiculos, servicios
-- Semilla: clientes, vehículos (varios con mantenimiento próximo) y servicios
-- Sin columna version.
-- ============================================================================

USE autotaller;
SET NAMES utf8mb4;

-- ---------------------------------------------------------------------------
-- 1. clientes
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS clientes (
    id                INT          NOT NULL AUTO_INCREMENT,
    tipo_documento    VARCHAR(10)  NOT NULL,
    numero_documento  VARCHAR(25)  NOT NULL,
    nombre            VARCHAR(80)  NOT NULL,
    apellido          VARCHAR(80)  NULL,
    telefono          VARCHAR(20)  NOT NULL,
    correo            VARCHAR(120) NULL,
    direccion         VARCHAR(200) NULL,
    activo            TINYINT(1)   NOT NULL DEFAULT 1,
    creado_en         DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_clientes_documento UNIQUE (tipo_documento, numero_documento),
    CONSTRAINT ck_clientes_tipo_documento CHECK (tipo_documento IN ('CEDULA', 'RUC', 'PASAPORTE')),
    CONSTRAINT ck_clientes_activo CHECK (activo IN (0, 1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 2. vehiculos
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS vehiculos (
    id                  INT         NOT NULL AUTO_INCREMENT,
    cliente_id          INT         NOT NULL,
    placa               VARCHAR(10) NOT NULL,
    marca               VARCHAR(40) NOT NULL,
    modelo              VARCHAR(40) NOT NULL,
    anio                SMALLINT    NOT NULL,
    color               VARCHAR(30) NULL,
    km_actual           INT         NOT NULL DEFAULT 0,
    prox_mant_fecha     DATE        NULL,
    prox_mant_km        INT         NULL,
    activo              TINYINT(1)  NOT NULL DEFAULT 1,
    creado_en           DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en      DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_vehiculos_placa UNIQUE (placa),
    CONSTRAINT ck_vehiculos_anio CHECK (anio BETWEEN 1950 AND 2100),
    CONSTRAINT ck_vehiculos_km_actual CHECK (km_actual >= 0),
    CONSTRAINT ck_vehiculos_prox_mant_km CHECK (prox_mant_km IS NULL OR prox_mant_km > 0),
    CONSTRAINT ck_vehiculos_activo CHECK (activo IN (0, 1)),
    INDEX idx_vehiculos_cliente (cliente_id),
    INDEX idx_vehiculos_prox_mant_fecha (prox_mant_fecha),
    CONSTRAINT fk_vehiculos_clientes
        FOREIGN KEY (cliente_id) REFERENCES clientes (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- 3. servicios
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS servicios (
    id               INT           NOT NULL AUTO_INCREMENT,
    codigo           VARCHAR(20)   NOT NULL,
    nombre           VARCHAR(100)  NOT NULL,
    descripcion      VARCHAR(250)  NULL,
    precio           DECIMAL(10,2) NOT NULL,
    intervalo_km     INT           NULL,
    intervalo_meses  SMALLINT      NULL,
    activo           TINYINT(1)    NOT NULL DEFAULT 1,
    creado_en        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_servicios_codigo UNIQUE (codigo),
    CONSTRAINT ck_servicios_precio CHECK (precio >= 0),
    CONSTRAINT ck_servicios_intervalo_km CHECK (intervalo_km IS NULL OR intervalo_km > 0),
    CONSTRAINT ck_servicios_intervalo_meses CHECK (intervalo_meses IS NULL OR intervalo_meses > 0),
    CONSTRAINT ck_servicios_activo CHECK (activo IN (0, 1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------------
-- Semilla
-- ---------------------------------------------------------------------------
INSERT INTO clientes (tipo_documento, numero_documento, nombre, apellido, telefono, correo, direccion) VALUES
('CEDULA',    '8-123-456',  'Carlos',  'Mendoza', '6001-1111', 'carlos.mendoza@correo.com', 'Chilibre, Panamá'),
('CEDULA',    '8-234-567',  'María',   'Rojas',   '6002-2222', 'maria.rojas@correo.com',    'Las Cumbres, Panamá'),
('CEDULA',    '4-345-678',  'Luis',    'Pérez',   '6003-3333', NULL,                        'David, Chiriquí'),
('RUC',       '155-678-90', 'Transportes del Istmo, S.A.', NULL, '6004-4444', 'flota@istmo.com', 'Zona Libre de Colón'),
('PASAPORTE', 'P1234567',   'John',    'Smith',   '6005-5555', 'john.smith@correo.com',     'Costa del Este, Panamá'),
('CEDULA',    '8-456-789',  'Ana',     'Vargas',  '6006-6666', 'ana.vargas@correo.com',     'Tocumen, Panamá'),
('CEDULA',    '9-567-890',  'Pedro',   'Castillo','6007-7777', NULL,                        'Santiago, Veraguas'),
('CEDULA',    '2-678-901',  'Laura',   'Gómez',   '6008-8888', 'laura.gomez@correo.com',    'Colón');

INSERT INTO vehiculos (cliente_id, placa, marca, modelo, anio, color, km_actual, prox_mant_fecha, prox_mant_km) VALUES
(1, 'AB-1234', 'Toyota',  'Corolla',  2018, 'Blanco', 84500, '2026-12-10', 85000),
(1, 'CD-5678', 'Honda',   'Civic',    2020, 'Negro',  45200, '2027-03-15', 50000),
(2, 'EF-9012', 'Kia',     'Rio',      2019, 'Rojo',   67800, NULL,         NULL),
(3, 'GH-3456', 'Hyundai', 'Tucson',   2021, 'Gris',   32100, '2026-12-12', 35000),
(4, 'IJ-7890', 'Nissan',  'Frontier', 2017, 'Plata', 152300, '2027-01-20', 152700),
(5, 'KL-1122', 'Mazda',   'CX-5',     2022, 'Azul',   18500, '2027-02-01', 25000),
(6, 'MN-3344', 'Suzuki',  'Swift',    2016, 'Blanco', 98000, NULL,         NULL),
(7, 'OP-5566', 'Ford',    'Ranger',   2019, 'Negro',  72000, '2026-12-20', 75000),
(8, 'QR-7788', 'Chevrolet','Spark',   2018, 'Rojo',   61000, NULL,         NULL),
(2, 'ST-9900', 'Toyota',  'Hilux',    2020, 'Gris',   54000, '2027-04-10', 60000);

INSERT INTO servicios (codigo, nombre, descripcion, precio, intervalo_km, intervalo_meses) VALUES
('SRV-001', 'Cambio de aceite y filtro',  'Aceite sintético y filtro de aceite',              35.00,  5000,  6),
('SRV-002', 'Alineación y balanceo',      'Alineación computarizada y balanceo de 4 llantas', 40.00, 10000, 12),
('SRV-003', 'Revisión de frenos',         'Inspección de pastillas, discos y líquido',        25.00, 10000, 12),
('SRV-004', 'Cambio de pastillas',        'Cambio de pastillas delanteras o traseras',        60.00, 30000, 24),
('SRV-005', 'Afinamiento completo',       'Bujías, filtros y limpieza de inyectores',        120.00, 20000, 12),
('SRV-006', 'Diagnóstico por escáner',    'Lectura de códigos de falla con escáner OBD2',     20.00,  NULL, NULL),
('SRV-007', 'Cambio de batería',          'Instalación de batería nueva (mano de obra)',      15.00,  NULL, NULL);