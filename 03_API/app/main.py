"""API del SGC - Sistema de Gestión Comercial.

Ejecutar desde la carpeta 03_API (con el entorno virtual activado):
    uvicorn app.main:app --reload
Documentación y pruebas en el navegador:
    http://127.0.0.1:8000/docs
"""

import pymysql
from fastapi import Depends, FastAPI, Query

from .config import config
from .database import consultar_uno, obtener_conexion
from .errores import manejar_error_mysql
from .routers import articulos, cartola, proveedores
from .rut import calcular_dv, es_valido
from .schemas import Resumen, ValidacionRut

app = FastAPI(
    title="SGC - API de Gestión Comercial",
    version="0.1.0",
    description="Capa intermedia entre el ejecutable C# y MySQL: valida y aplica las reglas comerciales.",
)

app.add_exception_handler(pymysql.MySQLError, manejar_error_mysql)

app.include_router(proveedores.router)
app.include_router(cartola.router)
app.include_router(articulos.router)


@app.get("/salud", tags=["Sistema"], summary="Comprobar API y conexión a MySQL")
def salud(db=Depends(obtener_conexion)):
    version = consultar_uno(db, "SELECT VERSION() AS version")
    return {"estado": "ok", "base_datos": config.db_name, "mysql": version["version"]}


@app.get("/resumen", response_model=Resumen, tags=["Sistema"], summary="Totales para el panel de control")
def resumen(db=Depends(obtener_conexion)):
    fila = consultar_uno(db, """
        SELECT (SELECT COUNT(*) FROM proveedores) AS proveedores,
               (SELECT COUNT(DISTINCT inv_cod_art) FROM inventario) AS productos,
               (SELECT COUNT(*) FROM inventario WHERE inv_stock <= inv_stock_min) AS stock_critico
    """)
    return fila


@app.get("/rut/validar", response_model=ValidacionRut, tags=["Sistema"], summary="Validar un RUT")
def validar_rut(rut: int = Query(ge=1, le=99_999_999), dv: str = Query(min_length=1, max_length=1)):
    """Valida un RUT con Módulo 11. Útil para avisar en pantalla antes de guardar."""
    return ValidacionRut(rut=rut, dv=dv.upper(), valido=es_valido(rut, dv), dv_correcto=calcular_dv(rut))
