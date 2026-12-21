-- =====================================================================
-- SistemaGestionComercial / Database
-- 03_triggers_rut.sql
-- Validación obligatoria del RUT al insertar y actualizar proveedores.
-- Ejecutar durante la instalación inicial, después de 02.
-- Es seguro volver a ejecutarlo: borra y recrea solo los triggers.
-- =====================================================================

USE gestion_comercial;

DROP TRIGGER IF EXISTS trg_proveedores_bi;
DROP TRIGGER IF EXISTS trg_proveedores_bu;

DELIMITER $$

-- Antes de INSERTAR: normaliza el DV a mayúscula y valida Módulo 11
CREATE TRIGGER trg_proveedores_bi
BEFORE INSERT ON proveedores
FOR EACH ROW
BEGIN
    DECLARE v_msg VARCHAR(128);

    SET NEW.pro_dig_num = UPPER(TRIM(NEW.pro_dig_num));

    IF fn_validar_rut(NEW.pro_num_rut, NEW.pro_dig_num) = 0 THEN
        SET v_msg = CONCAT('RUT inválido: ', IFNULL(NEW.pro_num_rut, 'NULL'),
                           '-', IFNULL(NEW.pro_dig_num, 'NULL'));
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = v_msg;
    END IF;
END$$

-- Antes de ACTUALIZAR: misma validación sobre los valores nuevos
CREATE TRIGGER trg_proveedores_bu
BEFORE UPDATE ON proveedores
FOR EACH ROW
BEGIN
    DECLARE v_msg VARCHAR(128);

    SET NEW.pro_dig_num = UPPER(TRIM(NEW.pro_dig_num));

    IF fn_validar_rut(NEW.pro_num_rut, NEW.pro_dig_num) = 0 THEN
        SET v_msg = CONCAT('RUT inválido: ', IFNULL(NEW.pro_num_rut, 'NULL'),
                           '-', IFNULL(NEW.pro_dig_num, 'NULL'));
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = v_msg;
    END IF;
END$$

DELIMITER ;
