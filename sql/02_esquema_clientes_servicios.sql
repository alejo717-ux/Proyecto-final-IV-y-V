-- =====================================================================
-- 02_esquema_clientes_servicios.sql   |   Dueño: E2
-- Tablas: clientes, vehiculos, servicios
-- Motor: MariaDB / InnoDB / utf8mb4_unicode_ci
-- =====================================================================  
-- clientes
-- ---------------------------------------------------------------------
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
    actualizado_en    DATETIME     NULL     ON UPDATE CURRENT_TIMESTAMP,
    version           INT          NOT NULL DEFAULT 1,
    CONSTRAINT pk_clientes PRIMARY KEY (id),
    CONSTRAINT uq_clientes_documento UNIQUE (tipo_documento, numero_documento),
    CONSTRAINT ck_clientes_tipo_documento CHECK (tipo_documento IN ('CEDULA', 'RUC', 'PASAPORTE'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- vehiculos
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS vehiculos (
    id                  INT         NOT NULL AUTO_INCREMENT,
    cliente_id          INT         NOT NULL,
    placa               VARCHAR(10) NOT NULL,
    marca               VARCHAR(40) NOT NULL,
    modelo              VARCHAR(40) NOT NULL,
    anio                SMALLINT    NOT NULL,
    color               VARCHAR(30) NULL,
    km_actual           INT         NOT NULL DEFAULT 0,
    proximo_mant_fecha  DATE        NULL,
    proximo_mant_km     INT         NULL,
    activo              TINYINT(1)  NOT NULL DEFAULT 1,
    creado_en           DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en      DATETIME    NULL     ON UPDATE CURRENT_TIMESTAMP,
    version             INT         NOT NULL DEFAULT 1,
    CONSTRAINT pk_vehiculos PRIMARY KEY (id),
    CONSTRAINT uq_vehiculos_placa UNIQUE (placa),
    CONSTRAINT ck_vehiculos_anio CHECK (anio BETWEEN 1950 AND 2100),
    CONSTRAINT ck_vehiculos_km_actual CHECK (km_actual >= 0),
    CONSTRAINT ck_vehiculos_proximo_mant_km CHECK (proximo_mant_km IS NULL OR proximo_mant_km > 0),
    CONSTRAINT fk_vehiculos_clientes FOREIGN KEY (cliente_id)
        REFERENCES clientes (id) ON DELETE RESTRICT,
    INDEX idx_vehiculos_cliente (cliente_id),
    INDEX idx_vehiculos_proximo_mant_fecha (proximo_mant_fecha)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- servicios
-- ---------------------------------------------------------------------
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
    actualizado_en   DATETIME      NULL     ON UPDATE CURRENT_TIMESTAMP,
    version          INT           NOT NULL DEFAULT 1,
    CONSTRAINT pk_servicios PRIMARY KEY (id),
    CONSTRAINT uq_servicios_codigo UNIQUE (codigo),
    CONSTRAINT ck_servicios_precio CHECK (precio >= 0),
    CONSTRAINT ck_servicios_intervalo_km CHECK (intervalo_km IS NULL OR intervalo_km > 0),
    CONSTRAINT ck_servicios_intervalo_meses CHECK (intervalo_meses IS NULL OR intervalo_meses > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
