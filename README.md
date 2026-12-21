# Sistema de Gestión Comercial (SGC)

Aplicación de escritorio para Windows (C# / WinForms) con API en Python (FastAPI) y base de datos MySQL.

## Estructura

| Carpeta | Contenido | Etapa |
|---|---|---|
| `01_Database` | Scripts SQL numerados | 01 |
| `02_Desktop` | Proyecto Visual Studio (C# / WinForms) | 02 |
| `03_API` | API Python (FastAPI) | 03 |
| `04_Documentacion` | Diagrama EER (`.mwb` y `.png`) y documentos | 01 en adelante |
| `05_Respaldos` | Respaldos de la base de datos (no se suben a GitHub) | — |
| `06_Distribucion` | Ejecutable e instalador (no se suben a GitHub) | 08 |

## Jerarquía de desarrollo

1. **MySQL**: fuente oficial de datos y reglas de integridad.
2. **Python (API)**: validación y reglas comerciales.
3. **C# (ejecutable)**: visualización, ingreso y modificación de datos autorizados.
