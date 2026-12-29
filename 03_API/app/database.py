"""Conexión a MySQL y funciones de apoyo para insertar y actualizar."""

from collections.abc import Iterator

import pymysql
from pymysql.cursors import DictCursor

from .config import config


def obtener_conexion() -> Iterator[pymysql.connections.Connection]:
    """Abre una conexión por petición y la cierra al terminar.

    Si una ruta no hace commit (porque hubo un error), al cerrar la
    conexión MySQL deshace los cambios automáticamente.
    """
    conexion = pymysql.connect(
        host=config.db_host,
        port=config.db_port,
        user=config.db_user,
        password=config.db_password,
        database=config.db_name,
        charset="utf8mb4",
        cursorclass=DictCursor,
        autocommit=False,
    )
    try:
        yield conexion
    finally:
        conexion.close()


def consultar(db, sql: str, parametros: tuple | list = ()) -> list[dict]:
    with db.cursor() as cursor:
        cursor.execute(sql, parametros)
        return list(cursor.fetchall())


def consultar_uno(db, sql: str, parametros: tuple | list = ()) -> dict | None:
    filas = consultar(db, sql, parametros)
    return filas[0] if filas else None


def insertar(db, tabla: str, datos: dict) -> None:
    """INSERT con valores parametrizados (los nombres de columna vienen de los modelos)."""
    columnas = ", ".join(datos)
    marcas = ", ".join(["%s"] * len(datos))
    with db.cursor() as cursor:
        cursor.execute(f"INSERT INTO {tabla} ({columnas}) VALUES ({marcas})", list(datos.values()))


def actualizar(db, tabla: str, datos: dict, donde: dict) -> None:
    """UPDATE ... SET ... WHERE ... con valores parametrizados."""
    asignaciones = ", ".join(f"{columna} = %s" for columna in datos)
    condiciones = " AND ".join(f"{columna} = %s" for columna in donde)
    with db.cursor() as cursor:
        cursor.execute(
            f"UPDATE {tabla} SET {asignaciones} WHERE {condiciones}",
            list(datos.values()) + list(donde.values()),
        )


def eliminar(db, tabla: str, donde: dict) -> None:
    condiciones = " AND ".join(f"{columna} = %s" for columna in donde)
    with db.cursor() as cursor:
        cursor.execute(f"DELETE FROM {tabla} WHERE {condiciones}", list(donde.values()))
