-- =====================================================================
-- SistemaGestionComercial / Database
-- 05_pruebas_iniciales.sql
-- Pruebas de funcionamiento e integración de las tres tablas.
-- Ejecutar cuando sea necesario.
-- Todo corre dentro de una transacción con ROLLBACK al final:
-- NO deja datos guardados. Al terminar borra sus procedimientos.
-- Resultado esperado: todas las filas con resultado = 'PASA'.
-- Nota: usa los RUT demo 76000000-0, 76000001-9, 76000002-7 y
-- 76000006-K. Si ya existen en tu base, las pruebas de inserción fallarán.
-- =====================================================================

USE gestion_comercial;

DROP PROCEDURE IF EXISTS sp_test_registrar;
DROP PROCEDURE IF EXISTS sp_pruebas_iniciales;

DELIMITER $$

-- Auxiliar: registra una prueba y compara esperado vs obtenido
CREATE PROCEDURE sp_test_registrar(
    IN p_prueba   VARCHAR(120),
    IN p_esperado VARCHAR(40),
    IN p_obtenido VARCHAR(40)
)
BEGIN
    INSERT INTO tmp_resultados (prueba, esperado, obtenido, resultado)
    VALUES (p_prueba, p_esperado, IFNULL(p_obtenido, 'NULL'),
            IF(p_esperado = IFNULL(p_obtenido, 'NULL'), 'PASA', 'FALLA'));
END$$

CREATE PROCEDURE sp_pruebas_iniciales()
BEGIN
    DECLARE v_err   TINYINT DEFAULT 0;
    DECLARE v_texto VARCHAR(40);

    -- Tabla de resultados en MEMORY: no se ve afectada por el ROLLBACK
    DROP TEMPORARY TABLE IF EXISTS tmp_resultados;
    CREATE TEMPORARY TABLE tmp_resultados (
        n         INT AUTO_INCREMENT PRIMARY KEY,
        prueba    VARCHAR(120),
        esperado  VARCHAR(40),
        obtenido  VARCHAR(40),
        resultado VARCHAR(10)
    ) ENGINE = MEMORY;

    START TRANSACTION;

    -- 1. Insertar 3 proveedores demo válidos -----------------------------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO proveedores (pro_num_rut, pro_dig_num, pro_raz_soc, pro_ciu, pro_pai, pro_cond_comp)
        VALUES (76000000, '0', 'Distribuidora Demo A', 'Chillán', 'Chile', 'Crédito 30 días'),
               (76000001, '9', 'Distribuidora Demo B', 'Chillán', 'Chile', 'Contado'),
               (76000002, '7', 'Distribuidora Demo C', 'San Carlos', 'Chile', 'Crédito 60 días');
        CALL sp_test_registrar('01 Insertar 3 proveedores demo válidos', 'OK', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    -- 2. RUT con K (escrito en minúscula: el trigger lo normaliza) -------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO proveedores (pro_num_rut, pro_dig_num, pro_raz_soc)
        VALUES (76000006, 'k', 'Proveedor Prueba K');
        CALL sp_test_registrar('02 Aceptar RUT con K (76000006-k)', 'OK', IF(v_err = 0, 'OK', 'ERROR'));

        SET v_texto = (SELECT pro_dig_num FROM proveedores WHERE pro_num_rut = 76000006);
        CALL sp_test_registrar('03 DV guardado en mayúscula', 'K', v_texto);
    END;

    -- 3. Rechazo de RUT inválido -----------------------------------------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO proveedores (pro_num_rut, pro_dig_num, pro_raz_soc)
        VALUES (76000003, '9', 'Proveedor RUT Malo');
        CALL sp_test_registrar('04 Rechazar INSERT con DV incorrecto', 'ERROR', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    -- 4. Rechazo de actualización inválida -------------------------------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        UPDATE proveedores SET pro_dig_num = '5' WHERE pro_num_rut = 76000000;
        CALL sp_test_registrar('05 Rechazar UPDATE a DV incorrecto', 'ERROR', IF(v_err = 0, 'OK', 'ERROR'));

        SET v_texto = (SELECT pro_dig_num FROM proveedores WHERE pro_num_rut = 76000000);
        CALL sp_test_registrar('06 DV original se mantiene', '0', v_texto);
    END;

    -- 5. Cartola: mismo artículo para los 3 proveedores -------------------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO cartola_proveedor (cpr_num_rut, cpr_cod_art, cpr_val_com, cpr_val_vta, cpr_util, cpr_ped_max)
        VALUES (76000000, 'MANI001', 1800, 2500, 700, 300),
               (76000001, 'MANI001', 1650, 2500, 850, 200),
               (76000002, 'MANI001', 1950, 2500, 550, 150);
        CALL sp_test_registrar('07 Insertar cartola MANI001 x3 proveedores', 'OK', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO cartola_proveedor (cpr_num_rut, cpr_cod_art, cpr_val_com)
        VALUES (99999999, 'MANI001', 1000);
        CALL sp_test_registrar('08 Rechazar cartola de proveedor inexistente', 'ERROR', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    -- 6. Inventario relacionado (stock total 400) -------------------------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO inventario (cpr_num_rut, inv_cod_art, inv_des_lar, inv_des_cor,
                                inv_stock, inv_stock_min, inv_emb, inv_val_vta, inv_val_com)
        VALUES (76000000, 'MANI001', 'Maní tostado sin sal 1 kg', 'Maní 1 kg', 150, 50, 'Bolsa 1 kg', 2500, 1800),
               (76000001, 'MANI001', 'Maní tostado sin sal 1 kg', 'Maní 1 kg', 150, 50, 'Bolsa 1 kg', 2500, 1650),
               (76000002, 'MANI001', 'Maní tostado sin sal 1 kg', 'Maní 1 kg', 100, 50, 'Bolsa 1 kg', 2500, 1950);
        CALL sp_test_registrar('09 Insertar inventario relacionado', 'OK', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    -- 7. Rechazo de artículos sin relación --------------------------------
    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        INSERT INTO inventario (cpr_num_rut, inv_cod_art, inv_des_cor, inv_stock)
        VALUES (76000000, 'NOEXISTE', 'Sin cartola', 10);
        CALL sp_test_registrar('10 Rechazar inventario sin cartola', 'ERROR', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        UPDATE inventario SET inv_stock = -5
        WHERE cpr_num_rut = 76000000 AND inv_cod_art = 'MANI001';
        CALL sp_test_registrar('11 Rechazar stock negativo', 'ERROR', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    BEGIN
        DECLARE CONTINUE HANDLER FOR SQLEXCEPTION SET v_err = 1;
        SET v_err = 0;
        DELETE FROM proveedores WHERE pro_num_rut = 76000000;
        CALL sp_test_registrar('12 Rechazar borrar proveedor con artículos', 'ERROR', IF(v_err = 0, 'OK', 'ERROR'));
    END;

    -- 8. Integración de las tres tablas (resultado comercial esperado) ----
    SET v_texto = (SELECT COUNT(DISTINCT p.pro_num_rut)
                   FROM proveedores p
                   JOIN cartola_proveedor c ON c.cpr_num_rut = p.pro_num_rut
                   JOIN inventario i ON i.cpr_num_rut = c.cpr_num_rut AND i.inv_cod_art = c.cpr_cod_art
                   WHERE p.pro_num_rut IN (76000000, 76000001, 76000002));
    CALL sp_test_registrar('13 Proveedores integrados', '3', v_texto);

    SET v_texto = (SELECT COUNT(DISTINCT cpr_cod_art) FROM cartola_proveedor
                   WHERE cpr_num_rut IN (76000000, 76000001, 76000002));
    CALL sp_test_registrar('14 Códigos de producto distintos', '1', v_texto);

    SET v_texto = (SELECT SUM(inv_stock) FROM inventario
                   WHERE cpr_num_rut IN (76000000, 76000001, 76000002));
    CALL sp_test_registrar('15 Stock total demo', '400', v_texto);

    SET v_texto = (SELECT CONCAT(CAST(c.cpr_val_com AS UNSIGNED), ' ', p.pro_raz_soc)
                   FROM cartola_proveedor c
                   JOIN proveedores p ON p.pro_num_rut = c.cpr_num_rut
                   WHERE c.cpr_cod_art = 'MANI001'
                   ORDER BY c.cpr_val_com ASC
                   LIMIT 1);
    CALL sp_test_registrar('16 Menor precio de compra', '1650 Distribuidora Demo B', v_texto);

    SET v_texto = (SELECT CAST(MAX(cpr_val_com) - MIN(cpr_val_com) AS UNSIGNED)
                   FROM cartola_proveedor
                   WHERE cpr_cod_art = 'MANI001'
                     AND cpr_num_rut IN (76000000, 76000001, 76000002));
    CALL sp_test_registrar('17 Diferencia más caro - más barato', '300', v_texto);

    -- Vista de la comparación de precios (igual al resultado esperado)
    SELECT p.pro_raz_soc AS proveedor, c.cpr_cod_art AS codigo,
           i.inv_des_cor AS producto, c.cpr_val_com AS valor_compra, i.inv_stock AS stock
    FROM proveedores p
    JOIN cartola_proveedor c ON c.cpr_num_rut = p.pro_num_rut
    JOIN inventario i ON i.cpr_num_rut = c.cpr_num_rut AND i.inv_cod_art = c.cpr_cod_art
    WHERE c.cpr_cod_art = 'MANI001'
    ORDER BY c.cpr_val_com;

    -- Deshacer todo: la base queda igual que antes de las pruebas
    ROLLBACK;

    SELECT n, prueba, esperado, obtenido, resultado FROM tmp_resultados ORDER BY n;
    SELECT CONCAT(SUM(resultado = 'PASA'), ' de ', COUNT(*), ' pruebas pasaron') AS resumen
    FROM tmp_resultados;

    DROP TEMPORARY TABLE IF EXISTS tmp_resultados;
END$$

DELIMITER ;

CALL sp_pruebas_iniciales();

DROP PROCEDURE IF EXISTS sp_pruebas_iniciales;
DROP PROCEDURE IF EXISTS sp_test_registrar;
