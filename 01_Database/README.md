# 01_Database — gestion_comercial

Scripts MySQL del Sistema de Gestión Comercial (SGC).
Requiere MySQL 8.0.16 o superior (recomendado: 9.7 LTS).

## Instalación inicial (ejecutar en este orden)

| Script | Qué hace |
|---|---|
| `01_creacion_db_tablas.sql` | Crea la base `gestion_comercial` y las tablas `proveedores`, `cartola_proveedor` e `inventario` |
| `02_funciones_rut.sql` | Crea `fn_calcular_dv_rut` y `fn_validar_rut` (Módulo 11) |
| `03_triggers_rut.sql` | Crea los triggers que validan el RUT al insertar y actualizar |

## Control (ejecutar cuando sea necesario; no dejan cambios)

| Script | Qué hace | Resultado esperado |
|---|---|---|
| `04_validacion_rut.sql` | Comprueba la ecuación Módulo 11 | Todo `PASA` |
| `05_pruebas_iniciales.sql` | Pruebas de funcionamiento e integración (con ROLLBACK) | `17 de 17 pruebas pasaron` |
| `06_auditoria_basededatos.sql` | Control estructural: tablas, 29 campos, PK, FK, CHECK, funciones, triggers | Coincide con el diseño |
| `07_control_registros.sql` | Control de registros e integridad de datos | 0 filas en los controles 2 a 5 |

## Modelo

```
PROVEEDORES (pro_num_rut PK)
   1 ── N
CARTOLA_PROVEEDOR (cpr_num_rut + cpr_cod_art PK; cpr_num_rut FK)
   1 ── 1
INVENTARIO (cpr_num_rut + inv_cod_art PK y FK compuesta)
```

## Tipos de script

- **Creación**: CREATE TABLE, CREATE FUNCTION, CREATE TRIGGER.
- **Modificación**: ALTER TABLE y migraciones (`08_...`, `09_...` en adelante).
- **Auditoría**: SELECT, SHOW, DESCRIBE; se pueden repetir sin modificar datos.
- **Pruebas**: START TRANSACTION y ROLLBACK.

## Diagrama

El diagrama EER está en `04_Documentacion/gestion_comercial_v1.mwb` y `gestion_comercial_v1.png`.
