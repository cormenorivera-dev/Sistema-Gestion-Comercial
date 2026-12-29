"""Convierte los errores de MySQL en respuestas claras para el ejecutable C#."""

import pymysql
from fastapi import Request
from fastapi.responses import JSONResponse

# código de error MySQL -> (código HTTP, mensaje)
ERRORES_MYSQL = {
    1062: (409, "El registro ya existe."),
    1451: (409, "No se puede eliminar: tiene registros relacionados."),
    1452: (409, "No existe el registro relacionado (proveedor o artículo de la cartola)."),
    3819: (422, "Un valor no cumple las reglas de la base de datos."),
    4025: (422, "Un valor no cumple las reglas de la base de datos."),
    1045: (503, "Usuario o contraseña de MySQL incorrectos. Revisa el archivo .env."),
    1049: (503, "La base de datos indicada en .env no existe."),
    2003: (503, "No se pudo conectar con MySQL. Revisa que el servicio esté iniciado."),
}


async def manejar_error_mysql(request: Request, error: pymysql.MySQLError) -> JSONResponse:
    codigo = error.args[0] if error.args else 0

    # SIGNAL SQLSTATE '45000' de los triggers: se devuelve su mensaje tal cual
    if codigo == 1644:
        return JSONResponse(status_code=422, content={"detail": error.args[1]})

    estado, mensaje = ERRORES_MYSQL.get(codigo, (500, "Error en la base de datos."))
    return JSONResponse(status_code=estado, content={"detail": mensaje, "codigo_mysql": codigo})
