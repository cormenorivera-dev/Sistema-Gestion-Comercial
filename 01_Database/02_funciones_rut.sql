-- =====================================================================
-- SistemaGestionComercial / Database
-- 02_funciones_rut.sql
-- Funciones matemáticas del RUT (Módulo 11).
-- Ejecutar durante la instalación inicial, después de 01.
-- Es seguro volver a ejecutarlo: borra y recrea solo las funciones.
-- =====================================================================

USE gestion_comercial;

DROP FUNCTION IF EXISTS fn_calcular_dv_rut;
DROP FUNCTION IF EXISTS fn_validar_rut;

DELIMITER $$

-- ---------------------------------------------------------------------
-- fn_calcular_dv_rut(rut) -> '0'..'9' o 'K'
-- Módulo 11: se multiplican los dígitos de derecha a izquierda por la
-- serie 2,3,4,5,6,7,2,3...; se suma; DV = 11 - (suma MOD 11).
-- Si el resultado es 11 -> '0'; si es 10 -> 'K'.
-- Ejemplo: 76000000 -> 0*2+0*3+0*4+0*5+0*6+0*7+6*2+7*3 = 33
--          33 MOD 11 = 0 -> 11 - 0 = 11 -> DV '0'
-- ---------------------------------------------------------------------
CREATE FUNCTION fn_calcular_dv_rut(p_rut INT UNSIGNED)
RETURNS CHAR(1)
DETERMINISTIC
NO SQL
BEGIN
    DECLARE v_rut    INT UNSIGNED;
    DECLARE v_suma   INT DEFAULT 0;
    DECLARE v_factor INT DEFAULT 2;
    DECLARE v_resto  INT;

    IF p_rut IS NULL THEN
        RETURN NULL;
    END IF;

    SET v_rut = p_rut;

    WHILE v_rut > 0 DO
        SET v_suma   = v_suma + (v_rut MOD 10) * v_factor;
        SET v_rut    = v_rut DIV 10;
        SET v_factor = IF(v_factor = 7, 2, v_factor + 1);
    END WHILE;

    SET v_resto = 11 - (v_suma MOD 11);

    RETURN CASE v_resto
        WHEN 11 THEN '0'
        WHEN 10 THEN 'K'
        ELSE CAST(v_resto AS CHAR(1))
    END;
END$$

-- ---------------------------------------------------------------------
-- fn_validar_rut(rut, dv) -> 1 válido / 0 inválido
-- Acepta el DV en mayúscula o minúscula y con espacios.
-- ---------------------------------------------------------------------
CREATE FUNCTION fn_validar_rut(p_rut INT UNSIGNED, p_dv CHAR(1))
RETURNS TINYINT(1)
DETERMINISTIC
NO SQL
BEGIN
    IF p_rut IS NULL OR p_dv IS NULL THEN
        RETURN 0;
    END IF;

    IF p_rut < 1 OR p_rut > 99999999 THEN
        RETURN 0;
    END IF;

    RETURN IF(UPPER(TRIM(p_dv)) = fn_calcular_dv_rut(p_rut), 1, 0);
END$$

DELIMITER ;
