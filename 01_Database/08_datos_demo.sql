-- =====================================================================
-- SistemaGestionComercial / Database
-- 09_datos_demo.sql
-- Carga datos de demostración para presentar el SGC con información.
-- Ejecutar cuando sea necesario. Se puede repetir: primero borra y luego
-- vuelve a cargar SOLO estos 3 proveedores demo (no toca otros datos).
--
-- Usa RUT distintos a los de las pruebas (76000000/1/2), porque
-- pruebas_api.py y 05_pruebas_iniciales.sql borran o revierten esos.
--
-- Resultado en el panel del jefe: 3 proveedores, 3 productos, 1 stock crítico.
-- =====================================================================

USE gestion_comercial;

START TRANSACTION;

-- 1) Limpiar los datos demo anteriores (orden: hijos -> padre)
DELETE FROM inventario        WHERE cpr_num_rut IN (77100100, 77200200, 77300300);
DELETE FROM cartola_proveedor WHERE cpr_num_rut IN (77100100, 77200200, 77300300);
DELETE FROM proveedores       WHERE pro_num_rut IN (77100100, 77200200, 77300300);

-- 2) Proveedores (el trigger valida cada RUT)
INSERT INTO proveedores
    (pro_num_rut, pro_dig_num, pro_raz_soc, pro_calle, pro_num_calle, pro_ciu, pro_pai, pro_cond_comp,
     pro_nom_cont1, pro_tel_cont1, pro_mail_cont1)
VALUES
    (77100100, '9', 'Distribuidora Demo Norte', 'Av. Libertad',  '120', 'Chillán',    'Chile', 'Crédito 30 días',
     'Contacto Norte',  '+56912345601', 'ventas@demonorte.cl'),
    (77200200, '9', 'Distribuidora Demo Centro', 'Calle Arauco', '455', 'San Carlos', 'Chile', 'Contado',
     'Contacto Centro', '+56912345602', 'ventas@democentro.cl'),
    (77300300, '9', 'Distribuidora Demo Sur', 'Av. O''Higgins',  '980', 'Bulnes',     'Chile', 'Crédito 60 días',
     'Contacto Sur',    '+56912345603', 'ventas@demosur.cl');

-- 3) Cartola: qué entrega cada proveedor y a qué precio
INSERT INTO cartola_proveedor (cpr_num_rut, cpr_cod_art, cpr_val_com, cpr_val_vta, cpr_util, cpr_ped_max)
VALUES
    (77100100, 'MANI001', 1800, 2500,  700, 300),
    (77200200, 'MANI001', 1650, 2500,  850, 200),
    (77300300, 'MANI001', 1950, 2500,  550, 150),
    (77100100, 'ALME001', 4500, 6000, 1500, 100),
    (77200200, 'NUEZ001', 5200, 6900, 1700,  80);

-- 4) Artículos (inventario): NUEZ001 queda bajo el mínimo = stock crítico
INSERT INTO inventario
    (cpr_num_rut, inv_cod_art, inv_des_lar, inv_des_cor, inv_stock, inv_stock_min, inv_emb, inv_val_vta, inv_val_com)
VALUES
    (77100100, 'MANI001', 'Maní tostado sin sal 1 kg',  'Maní 1 kg',     150, 50, 'Bolsa 1 kg', 2500, 1800),
    (77200200, 'MANI001', 'Maní tostado sin sal 1 kg',  'Maní 1 kg',     150, 50, 'Bolsa 1 kg', 2500, 1650),
    (77300300, 'MANI001', 'Maní tostado sin sal 1 kg',  'Maní 1 kg',     100, 50, 'Bolsa 1 kg', 2500, 1950),
    (77100100, 'ALME001', 'Almendra entera natural 1 kg', 'Almendra 1 kg', 60, 20, 'Bolsa 1 kg', 6000, 4500),
    (77200200, 'NUEZ001', 'Nuez mariposa extra light 1 kg', 'Nuez 1 kg',  12, 20, 'Bolsa 1 kg', 6900, 5200);

COMMIT;

-- 5) Comprobación
SELECT p.pro_raz_soc AS proveedor, i.inv_cod_art AS codigo, i.inv_des_cor AS producto,
       i.inv_stock AS stock, i.inv_stock_min AS minimo,
       IF(i.inv_stock <= i.inv_stock_min, 'CRÍTICO', '') AS alerta
FROM inventario i
JOIN proveedores p ON p.pro_num_rut = i.cpr_num_rut
WHERE i.cpr_num_rut IN (77100100, 77200200, 77300300)
ORDER BY i.inv_cod_art, p.pro_raz_soc;
