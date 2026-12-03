-- PRUEBAS VALIDACIÓN DE RUT PROVEEDOR --

START TRANSACTION;

INSERT INTO `proveedores` (
    pro_num_rut,
    pro_dig_num,
    pro_raz_soc
)
VALUES (
    12345670,
    'k',
    'PROVEEDOR DE PRUEBA'
);

SELECT
    pro_num_rut,
    pro_dig_num,
    pro_raz_soc

FROM `proveedores`

WHERE pro_num_rut = 12345670;

ROLLBACK;

-- PRUEBA FUNCIONAMIENTO TRES TABLAS CREADAS --

USE gestion_comercial;

START TRANSACTION;

-- 1. Crear proveedor

INSERT INTO `proveedores` (
    pro_num_rut,
    pro_dig_num,
    pro_raz_soc
)
VALUES (
    12345678,
    '5',
    'PROVEEDOR DE PRUEBA'
);


-- 2. Crear articulo en cartola proveedor

INSERT INTO `CARTOLA PROVEEDOR` (
    cpr_num_rut,
    cpr_cod_art,
    cpr_val_com,
    cpr_val_vta,
    cpr_ped_max
)
VALUES (
    12345678,
    'ART001',
    1000,
    1500,
    100
);


-- 3. Crear articulo en inventario

INSERT INTO `INVENTARIO` (
    cpr_num_rut,
    inv_cod_art,
    inv_des_lar,
    inv_des_cor,
    inv_stock,
    inv_stock_min,
    inv_emb,
    inv_val_vta,
    inv_val_com
)
VALUES (
    12345678,
    'ART001',
    'ARTICULO DE PRUEBA',
    'ART. PRUEBA',
    50,
    10,
    'UNIDAD',
    1500,
    1000
);


-- 4. Consultar las tres tablas relacionadas

SELECT
    p.pro_num_rut,
    p.pro_dig_num,
    p.pro_raz_soc,
    c.cpr_cod_art,
    i.inv_des_lar,
    i.inv_stock,
    i.inv_stock_min,
    c.cpr_val_com,
    c.cpr_val_vta

FROM `proveedores` p

INNER JOIN `CARTOLA PROVEEDOR` c
    ON p.pro_num_rut = c.cpr_num_rut

INNER JOIN `INVENTARIO` i
    ON c.cpr_num_rut = i.cpr_num_rut
    AND c.cpr_cod_art = i.inv_cod_art;


-- 5. Revertir datos de prueba

ROLLBACK;