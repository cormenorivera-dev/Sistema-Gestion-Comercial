USE gestion_comercial;

SELECT
    'PROVEEDORES' AS TABLA,
    COUNT(*) AS TOTAL_REGISTROS
FROM `proveedores`

UNION ALL

SELECT
    'CARTOLA PROVEEDOR',
    COUNT(*)
FROM `cartola proveedor`

UNION ALL

SELECT
    'INVENTARIO',
    COUNT(*)
FROM `inventario`;