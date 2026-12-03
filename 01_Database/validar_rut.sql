USE gestion_comercial;

-- COMPROBAR ECUACION MATEMATICA

SELECT
    fn_calcular_dv_rut(12345678) AS DV_NUMERICO,
    fn_calcular_dv_rut(12345670) AS DV_LETRA_K,
    fn_calcular_dv_rut(76000000) AS DV_CERO;


-- COMPROBAR VALIDACION DEL RUT

SELECT
    fn_validar_rut(12345678, '5') AS RUT_VALIDO,
    fn_validar_rut(12345678, '9') AS RUT_INVALIDO,
    fn_validar_rut(12345670, 'K') AS RUT_K,
    fn_validar_rut(12345670, 'k') AS RUT_K_MINUSCULA,
    fn_validar_rut(76000000, '0') AS RUT_DV_CERO,
    fn_validar_rut(0, '0') AS RUT_CERO,
    fn_validar_rut(NULL, '5') AS RUT_NULO;


-- COMPROBAR TRIGGERS EXISTENTES

SELECT
    TRIGGER_NAME AS NOMBRE,
    EVENT_MANIPULATION AS EVENTO,
    EVENT_OBJECT_TABLE AS TABLA,
    ACTION_TIMING AS MOMENTO

FROM information_schema.TRIGGERS

WHERE TRIGGER_SCHEMA = 'gestion_comercial'

ORDER BY TRIGGER_NAME;