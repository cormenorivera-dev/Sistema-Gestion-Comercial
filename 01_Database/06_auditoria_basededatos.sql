-- =====================================================================
-- SistemaGestionComercial / Database
-- 06_auditoria_basededatos.sql
-- Control estructural de la base de datos.
-- Ejecutar cuando sea necesario. Solo lectura: no modifica datos.
-- =====================================================================

USE gestion_comercial;

-- 1) Versión del servidor y base activa
SELECT VERSION() AS version_mysql, DATABASE() AS base_activa;

-- 2) Tablas: deben ser 3, todas InnoDB
SELECT TABLE_NAME AS tabla, ENGINE AS motor, TABLE_COLLATION AS collation, TABLE_COMMENT AS descripcion
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE() AND TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- 3) Campos por tabla (esperado: proveedores 14, cartola_proveedor 6, inventario 9 = 29)
SELECT TABLE_NAME AS tabla, COUNT(*) AS campos
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
GROUP BY TABLE_NAME
UNION ALL
SELECT 'TOTAL (esperado 29)', COUNT(*)
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME IN ('proveedores', 'cartola_proveedor', 'inventario');

-- 4) Detalle de campos
SELECT TABLE_NAME AS tabla, ORDINAL_POSITION AS pos, COLUMN_NAME AS campo,
       COLUMN_TYPE AS tipo, IS_NULLABLE AS acepta_null, COLUMN_DEFAULT AS por_defecto,
       COLUMN_KEY AS clave
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
ORDER BY TABLE_NAME, ORDINAL_POSITION;

-- 5) Claves primarias
SELECT TABLE_NAME AS tabla,
       GROUP_CONCAT(COLUMN_NAME ORDER BY ORDINAL_POSITION) AS clave_primaria
FROM information_schema.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'PRIMARY'
GROUP BY TABLE_NAME;

-- 6) Claves foráneas (esperado: fk_cpr_proveedor y fk_inv_cartola)
SELECT k.CONSTRAINT_NAME AS fk, k.TABLE_NAME AS tabla,
       GROUP_CONCAT(k.COLUMN_NAME ORDER BY k.ORDINAL_POSITION) AS columnas,
       k.REFERENCED_TABLE_NAME AS referencia,
       GROUP_CONCAT(k.REFERENCED_COLUMN_NAME ORDER BY k.ORDINAL_POSITION) AS columnas_ref,
       r.UPDATE_RULE AS al_actualizar, r.DELETE_RULE AS al_borrar
FROM information_schema.KEY_COLUMN_USAGE k
JOIN information_schema.REFERENTIAL_CONSTRAINTS r
  ON r.CONSTRAINT_SCHEMA = k.TABLE_SCHEMA AND r.CONSTRAINT_NAME = k.CONSTRAINT_NAME
WHERE k.TABLE_SCHEMA = DATABASE() AND k.REFERENCED_TABLE_NAME IS NOT NULL
GROUP BY k.CONSTRAINT_NAME, k.TABLE_NAME, k.REFERENCED_TABLE_NAME, r.UPDATE_RULE, r.DELETE_RULE;

-- 7) Restricciones CHECK
SELECT tc.TABLE_NAME AS tabla, cc.CONSTRAINT_NAME AS restriccion, cc.CHECK_CLAUSE AS condicion
FROM information_schema.CHECK_CONSTRAINTS cc
JOIN information_schema.TABLE_CONSTRAINTS tc
  ON tc.CONSTRAINT_SCHEMA = cc.CONSTRAINT_SCHEMA AND tc.CONSTRAINT_NAME = cc.CONSTRAINT_NAME
WHERE cc.CONSTRAINT_SCHEMA = DATABASE()
ORDER BY tc.TABLE_NAME, cc.CONSTRAINT_NAME;

-- 8) Funciones (esperado: fn_calcular_dv_rut y fn_validar_rut)
SELECT ROUTINE_NAME AS rutina, ROUTINE_TYPE AS tipo, DTD_IDENTIFIER AS retorna,
       IS_DETERMINISTIC AS deterministica, CREATED AS creada
FROM information_schema.ROUTINES
WHERE ROUTINE_SCHEMA = DATABASE()
ORDER BY ROUTINE_NAME;

-- 9) Triggers (esperado: trg_proveedores_bi y trg_proveedores_bu)
SELECT TRIGGER_NAME AS trigger_nombre, ACTION_TIMING AS momento,
       EVENT_MANIPULATION AS evento, EVENT_OBJECT_TABLE AS tabla
FROM information_schema.TRIGGERS
WHERE TRIGGER_SCHEMA = DATABASE()
ORDER BY TRIGGER_NAME;
