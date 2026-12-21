-- =====================================================================
-- SistemaGestionComercial / Database
-- 07_control_registros.sql
-- Control de registros almacenados (integridad de los datos).
-- Ejecutar cuando sea necesario. Solo lectura: no modifica datos.
-- En los controles 2 a 5, lo esperado es 0 filas con problemas.
-- =====================================================================

USE gestion_comercial;

-- 1) Cantidad de registros por tabla
SELECT 'proveedores' AS tabla, COUNT(*) AS registros FROM proveedores
UNION ALL SELECT 'cartola_proveedor', COUNT(*) FROM cartola_proveedor
UNION ALL SELECT 'inventario', COUNT(*) FROM inventario;

-- 2) Proveedores con RUT inválido (esperado: 0 filas)
SELECT pro_num_rut, pro_dig_num, pro_raz_soc,
       fn_calcular_dv_rut(pro_num_rut) AS dv_correcto
FROM proveedores
WHERE fn_validar_rut(pro_num_rut, pro_dig_num) = 0;

-- 3) Cartola sin proveedor (esperado: 0 filas)
SELECT c.*
FROM cartola_proveedor c
LEFT JOIN proveedores p ON p.pro_num_rut = c.cpr_num_rut
WHERE p.pro_num_rut IS NULL;

-- 4) Inventario sin cartola (esperado: 0 filas)
SELECT i.*
FROM inventario i
LEFT JOIN cartola_proveedor c
       ON c.cpr_num_rut = i.cpr_num_rut AND c.cpr_cod_art = i.inv_cod_art
WHERE c.cpr_num_rut IS NULL;

-- 5) Artículos con venta menor que compra (revisar precios)
SELECT c.cpr_num_rut, p.pro_raz_soc, c.cpr_cod_art, c.cpr_val_com, c.cpr_val_vta
FROM cartola_proveedor c
JOIN proveedores p ON p.pro_num_rut = c.cpr_num_rut
WHERE c.cpr_val_vta < c.cpr_val_com;

-- 6) Artículos de cartola que aún no están en inventario (informativo)
SELECT c.cpr_num_rut, p.pro_raz_soc, c.cpr_cod_art
FROM cartola_proveedor c
JOIN proveedores p ON p.pro_num_rut = c.cpr_num_rut
LEFT JOIN inventario i ON i.cpr_num_rut = c.cpr_num_rut AND i.inv_cod_art = c.cpr_cod_art
WHERE i.inv_cod_art IS NULL;

-- 7) Stock crítico: stock igual o bajo el mínimo
SELECT i.inv_cod_art, i.inv_des_cor, p.pro_raz_soc, i.inv_stock, i.inv_stock_min
FROM inventario i
JOIN proveedores p ON p.pro_num_rut = i.cpr_num_rut
WHERE i.inv_stock <= i.inv_stock_min
ORDER BY i.inv_stock;

-- 8) Comparación de precios de compra por artículo
SELECT c.cpr_cod_art                       AS codigo,
       COUNT(*)                            AS proveedores,
       MIN(c.cpr_val_com)                  AS menor_compra,
       MAX(c.cpr_val_com)                  AS mayor_compra,
       MAX(c.cpr_val_com) - MIN(c.cpr_val_com) AS diferencia
FROM cartola_proveedor c
GROUP BY c.cpr_cod_art
ORDER BY c.cpr_cod_art;
