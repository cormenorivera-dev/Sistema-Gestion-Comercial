-- =====================================================================
-- SistemaGestionComercial / Database
-- 04_validacion_rut.sql
-- Comprobación de la ecuación matemática (Módulo 11).
-- Ejecutar cuando sea necesario. Solo lectura: no modifica datos.
-- Resultado esperado: todas las filas con resultado = 'PASA'.
-- =====================================================================

USE gestion_comercial;

-- 1) Cálculo del dígito verificador contra valores conocidos
SELECT
    casos.rut,
    casos.dv_esperado,
    fn_calcular_dv_rut(casos.rut)                          AS dv_calculado,
    IF(fn_calcular_dv_rut(casos.rut) = casos.dv_esperado,
       'PASA', 'FALLA')                                    AS resultado,
    casos.nota
FROM (
              SELECT 76000000 AS rut, '0' AS dv_esperado, 'Resto 11 -> 0 (Demo A)' AS nota
    UNION ALL SELECT 76000001,        '9',                'Demo B'
    UNION ALL SELECT 76000002,        '7',                'Demo C'
    UNION ALL SELECT 76000006,        'K',                'Resto 10 -> K'
    UNION ALL SELECT 11111111,        '1',                'Dígitos repetidos'
    UNION ALL SELECT 12345678,        '5',                'Serie completa 2..7'
    UNION ALL SELECT 1,               '9',                'RUT mínimo'
) AS casos;

-- 2) Validación completa (RUT + DV)
SELECT
    casos.rut,
    casos.dv,
    casos.valido_esperado,
    fn_validar_rut(casos.rut, casos.dv)                    AS valido_calculado,
    IF(fn_validar_rut(casos.rut, casos.dv) = casos.valido_esperado,
       'PASA', 'FALLA')                                    AS resultado,
    casos.nota
FROM (
              SELECT 76000006 AS rut, 'K' AS dv, 1 AS valido_esperado, 'K mayúscula' AS nota
    UNION ALL SELECT 76000006,        'k',       1,                    'k minúscula'
    UNION ALL SELECT 76000000,        '0',       1,                    'DV 0'
    UNION ALL SELECT 76000003,        '9',       0,                    'DV incorrecto (correcto: 5)'
    UNION ALL SELECT 76000006,        '0',       0,                    'Debía ser K'
    UNION ALL SELECT 0,               '0',       0,                    'RUT fuera de rango'
    UNION ALL SELECT 100000000,       '0',       0,                    'RUT sobre 99.999.999'
) AS casos;
