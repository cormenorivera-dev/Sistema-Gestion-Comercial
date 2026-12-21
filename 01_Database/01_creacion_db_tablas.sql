-- =====================================================================
-- SistemaGestionComercial / Database
-- 01_creacion_db_tablas.sql
-- Creación de la base de datos y las tres tablas.
-- Ejecutar durante la instalación inicial.
-- Requiere MySQL 8.0.16 o superior (recomendado: 9.7 LTS) por los CHECK.
-- Es seguro volver a ejecutarlo: no borra nada (usa IF NOT EXISTS).
-- Para cambiar una tabla ya creada, usa un script de modificación (ALTER).
-- =====================================================================

CREATE DATABASE IF NOT EXISTS gestion_comercial
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE gestion_comercial;

-- ---------------------------------------------------------------------
-- PROVEEDORES: maestro con los datos de los proveedores
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS proveedores (
    pro_num_rut     INT UNSIGNED    NOT NULL COMMENT 'RUT sin dígito verificador ni puntos',
    pro_dig_num     CHAR(1)         NOT NULL COMMENT 'Dígito verificador: 0-9 o K',
    pro_raz_soc     VARCHAR(100)    NOT NULL COMMENT 'Razón social',
    pro_calle       VARCHAR(100)    NULL,
    pro_num_calle   VARCHAR(10)     NULL,
    pro_ciu         VARCHAR(60)     NULL     COMMENT 'Comuna / ciudad',
    pro_pai         VARCHAR(40)     NOT NULL DEFAULT 'Chile',
    pro_cond_comp   VARCHAR(30)     NULL     COMMENT 'Condición de compra (Contado, Crédito 30 días...)',
    pro_nom_cont1   VARCHAR(80)     NULL,
    pro_tel_cont1   VARCHAR(15)     NULL,
    pro_mail_cont1  VARCHAR(100)    NULL,
    pro_nom_cont2   VARCHAR(80)     NULL,
    pro_tel_cont2   VARCHAR(15)     NULL,
    pro_mail_cont2  VARCHAR(100)    NULL,
    CONSTRAINT pk_proveedores PRIMARY KEY (pro_num_rut),
    CONSTRAINT ck_pro_rango_rut CHECK (pro_num_rut BETWEEN 1 AND 99999999),
    CONSTRAINT ck_pro_dig_num   CHECK (pro_dig_num IN ('0','1','2','3','4','5','6','7','8','9','K'))
) ENGINE = InnoDB COMMENT = 'Maestro de proveedores';

-- ---------------------------------------------------------------------
-- CARTOLA PROVEEDOR: artículos que entrega cada proveedor
-- Relación PROVEEDORES 1 ── N CARTOLA PROVEEDOR
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS cartola_proveedor (
    cpr_num_rut     INT UNSIGNED    NOT NULL COMMENT 'RUT del proveedor (FK)',
    cpr_cod_art     VARCHAR(20)     NOT NULL COMMENT 'Código del artículo',
    cpr_val_com     DECIMAL(12,2)   NULL     COMMENT 'Valor de compra',
    cpr_val_vta     DECIMAL(12,2)   NULL     COMMENT 'Valor de venta',
    cpr_util        DECIMAL(12,2)   NULL     COMMENT 'Utilidad',
    cpr_ped_max     INT UNSIGNED    NULL     COMMENT 'Pedido máximo',
    CONSTRAINT pk_cartola_proveedor PRIMARY KEY (cpr_num_rut, cpr_cod_art),
    CONSTRAINT fk_cpr_proveedor FOREIGN KEY (cpr_num_rut)
        REFERENCES proveedores (pro_num_rut)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT ck_cpr_val_com CHECK (cpr_val_com IS NULL OR cpr_val_com >= 0),
    CONSTRAINT ck_cpr_val_vta CHECK (cpr_val_vta IS NULL OR cpr_val_vta >= 0)
) ENGINE = InnoDB COMMENT = 'Artículos por proveedor';

-- ---------------------------------------------------------------------
-- INVENTARIO: maestro de productos
-- Relación CARTOLA PROVEEDOR 1 ── 1 INVENTARIO (cpr_num_rut + inv_cod_art)
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS inventario (
    cpr_num_rut     INT UNSIGNED    NOT NULL COMMENT 'RUT del proveedor (FK compuesta)',
    inv_cod_art     VARCHAR(20)     NOT NULL COMMENT 'Código del artículo (FK compuesta)',
    inv_des_lar     VARCHAR(150)    NULL     COMMENT 'Descripción larga',
    inv_des_cor     VARCHAR(40)     NULL     COMMENT 'Descripción corta',
    inv_stock       INT             NOT NULL DEFAULT 0,
    inv_stock_min   INT             NOT NULL DEFAULT 0,
    inv_emb         VARCHAR(30)     NULL     COMMENT 'Embalaje (Bolsa 1 kg, Caja 12 un...)',
    inv_val_vta     DECIMAL(12,2)   NULL     COMMENT 'Valor de venta',
    inv_val_com     DECIMAL(12,2)   NULL     COMMENT 'Valor de compra',
    CONSTRAINT pk_inventario PRIMARY KEY (cpr_num_rut, inv_cod_art),
    CONSTRAINT fk_inv_cartola FOREIGN KEY (cpr_num_rut, inv_cod_art)
        REFERENCES cartola_proveedor (cpr_num_rut, cpr_cod_art)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT ck_inv_stock     CHECK (inv_stock >= 0),
    CONSTRAINT ck_inv_stock_min CHECK (inv_stock_min >= 0),
    CONSTRAINT ck_inv_val_vta   CHECK (inv_val_vta IS NULL OR inv_val_vta >= 0),
    CONSTRAINT ck_inv_val_com   CHECK (inv_val_com IS NULL OR inv_val_com >= 0)
) ENGINE = InnoDB COMMENT = 'Maestro de productos';
