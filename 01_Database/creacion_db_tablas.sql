
-- CREACIÓN GESTION_COMERCIAL DB --

CREATE DATABASE IF NOT EXISTS gestion_comercial
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE gestion_comercial;


-- CREACIÓN TABLA PROVEEDORES --

CREATE TABLE IF NOT EXISTS `PROVEEDORES` (

    pro_num_rut     INT UNSIGNED NOT NULL,
    pro_dig_num     CHAR(1) NOT NULL,
    pro_raz_soc     VARCHAR(200) NOT NULL,
    pro_calle       VARCHAR(150),
    pro_num_calle   VARCHAR(20),
    pro_ciu         VARCHAR(100),
    pro_pai         VARCHAR(100),
    pro_cond_comp   VARCHAR(100),
    pro_nom_cont1   VARCHAR(150),
    pro_tel_cont1   VARCHAR(30),
    pro_mail_cont1  VARCHAR(254),
    pro_nom_cont2   VARCHAR(150),
    pro_tel_cont2   VARCHAR(30),
    pro_mail_cont2  VARCHAR(254),

    PRIMARY KEY (pro_num_rut)

) ENGINE = InnoDB;


-- CREACIÓN TABLA CARTOLA_PROVEEDOR --

USE gestion_comercial;

CREATE TABLE IF NOT EXISTS `CARTOLA PROVEEDOR` (

    cpr_num_rut     INT UNSIGNED NOT NULL,
    cpr_cod_art     VARCHAR(50) NOT NULL,
    cpr_val_com     DECIMAL(15,2) DEFAULT 0,
    cpr_val_vta     DECIMAL(15,2) DEFAULT 0,
    cpr_util        DECIMAL(15,4) DEFAULT 0,
    cpr_ped_max     INT UNSIGNED DEFAULT 0,

    PRIMARY KEY (
        cpr_num_rut,
        cpr_cod_art
    ),

    CONSTRAINT fk_cartola_proveedores

        FOREIGN KEY (cpr_num_rut)
        REFERENCES `PROVEEDORES` (
            pro_num_rut
            )
        ON UPDATE CASCADE
        ON DELETE RESTRICT

) ENGINE = InnoDB;


-- CREACIÓN TABLA INVENTARIO --

USE gestion_comercial;

CREATE TABLE IF NOT EXISTS `INVENTARIO` (

    cpr_num_rut     INT UNSIGNED NOT NULL,
    inv_cod_art     VARCHAR(50) NOT NULL,
    inv_des_lar     VARCHAR(255) NOT NULL,
    inv_des_cor     VARCHAR(100),
    inv_stock       INT UNSIGNED DEFAULT 0,
    inv_stock_min   INT UNSIGNED DEFAULT 0,
    inv_emb         VARCHAR(50),
    inv_val_vta     DECIMAL(15,2) DEFAULT 0,
    inv_val_com     DECIMAL(15,2) DEFAULT 0,

    PRIMARY KEY (
        cpr_num_rut,
        inv_cod_art
    ),

    CONSTRAINT fk_inventario_cartola

        FOREIGN KEY (
            cpr_num_rut,
            inv_cod_art
        )

        REFERENCES `CARTOLA PROVEEDOR` (
            cpr_num_rut,
            cpr_cod_art
        )

        ON UPDATE CASCADE
        ON DELETE RESTRICT

) ENGINE = InnoDB;