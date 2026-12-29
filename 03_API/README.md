# 03_API — API Python (FastAPI)

Capa intermedia entre el ejecutable C# (`02_Desktop`) y MySQL (`gestion_comercial`).
Valida los datos y aplica las reglas comerciales antes de guardar.

## Estructura

| Archivo | Para qué sirve |
|---|---|
| `requirements.txt` | Librerías que necesita la API |
| `.env.example` | Plantilla de conexión a MySQL (copiar como `.env`) |
| `app/main.py` | Punto de entrada: arma la API y las rutas de sistema |
| `app/config.py` | Lee `.env` |
| `app/database.py` | Conexión a MySQL y funciones de consulta |
| `app/rut.py` | Módulo 11 (igual que `fn_calcular_dv_rut` en MySQL) |
| `app/schemas.py` | Campos y reglas de cada tabla (mismos nombres que MySQL) |
| `app/errores.py` | Traduce errores de MySQL a mensajes claros |
| `app/routers/` | Rutas de proveedores, cartola y artículos |
| `pruebas_api.py` | Pruebas de funcionamiento (esperado: 17 de 17) |

## Rutas

| Método | Ruta | Acción |
|---|---|---|
| GET | `/salud` | Comprueba API y conexión a MySQL |
| GET | `/resumen` | Totales para el panel de control |
| GET | `/rut/validar?rut=&dv=` | Valida un RUT |
| GET / POST | `/proveedores` | Listar (`?buscar=`) / crear |
| GET / PUT / DELETE | `/proveedores/{rut}` | Ver / modificar / eliminar |
| GET / POST | `/cartola` | Listar (`?rut=&codigo=`) / agregar |
| GET / PUT / DELETE | `/cartola/{rut}/{codigo}` | Ver / modificar / quitar |
| GET / POST | `/articulos` | Listar (`?rut=&buscar=&critico=`) / crear |
| GET / PUT / DELETE | `/articulos/{rut}/{codigo}` | Ver / modificar / eliminar |

PUT reemplaza todos los campos modificables: se envía el registro completo.

## Ejecutar (desde la carpeta 03_API)

```cmd
.venv\Scripts\activate
uvicorn app.main:app --reload
```

Documentación interactiva: http://127.0.0.1:8000/docs
