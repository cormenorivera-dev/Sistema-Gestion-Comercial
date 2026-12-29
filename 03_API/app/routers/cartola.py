"""Rutas de CARTOLA PROVEEDORES: /cartola"""

from fastapi import APIRouter, Depends, HTTPException, Response, status

from ..database import actualizar, consultar, consultar_uno, eliminar, insertar, obtener_conexion
from ..schemas import Cartola, CartolaCrear, CartolaDatos

router = APIRouter(prefix="/cartola", tags=["Cartola proveedores"])

SELECT_BASE = """
    SELECT c.cpr_num_rut, c.cpr_cod_art, c.cpr_val_com, c.cpr_val_vta,
           c.cpr_util, c.cpr_ped_max, p.pro_raz_soc
    FROM cartola_proveedor c
    JOIN proveedores p ON p.pro_num_rut = c.cpr_num_rut
"""


def _buscar(db, rut: int, codigo: str) -> dict:
    fila = consultar_uno(db, SELECT_BASE + " WHERE c.cpr_num_rut = %s AND c.cpr_cod_art = %s", (rut, codigo.upper()))
    if fila is None:
        raise HTTPException(status.HTTP_404_NOT_FOUND, f"El proveedor {rut} no tiene el artículo {codigo.upper()} en su cartola.")
    return fila


@router.get("", response_model=list[Cartola], summary="Listar cartola")
def listar(rut: int | None = None, codigo: str | None = None, db=Depends(obtener_conexion)):
    """Lista los artículos por proveedor. Filtra por `rut` y/o por `codigo` de artículo."""
    condiciones, parametros = [], []
    if rut is not None:
        condiciones.append("c.cpr_num_rut = %s")
        parametros.append(rut)
    if codigo:
        condiciones.append("c.cpr_cod_art = %s")
        parametros.append(codigo.strip().upper())
    sql = SELECT_BASE
    if condiciones:
        sql += " WHERE " + " AND ".join(condiciones)
    sql += " ORDER BY p.pro_raz_soc, c.cpr_cod_art"
    return consultar(db, sql, parametros)


@router.get("/{rut}/{codigo}", response_model=Cartola, summary="Ver un artículo de la cartola")
def obtener(rut: int, codigo: str, db=Depends(obtener_conexion)):
    return _buscar(db, rut, codigo)


@router.post("", response_model=Cartola, status_code=status.HTTP_201_CREATED, summary="Agregar artículo a la cartola")
def crear(datos: CartolaCrear, db=Depends(obtener_conexion)):
    """Agrega un artículo a la cartola de un proveedor existente."""
    if not consultar_uno(db, "SELECT 1 FROM proveedores WHERE pro_num_rut = %s", (datos.cpr_num_rut,)):
        raise HTTPException(status.HTTP_404_NOT_FOUND, f"No existe el proveedor con RUT {datos.cpr_num_rut}.")
    if consultar_uno(db, "SELECT 1 FROM cartola_proveedor WHERE cpr_num_rut = %s AND cpr_cod_art = %s",
                     (datos.cpr_num_rut, datos.cpr_cod_art)):
        raise HTTPException(status.HTTP_409_CONFLICT, f"El artículo {datos.cpr_cod_art} ya está en la cartola de este proveedor.")
    insertar(db, "cartola_proveedor", datos.model_dump())
    db.commit()
    return _buscar(db, datos.cpr_num_rut, datos.cpr_cod_art)


@router.put("/{rut}/{codigo}", response_model=Cartola, summary="Modificar artículo de la cartola")
def modificar(rut: int, codigo: str, datos: CartolaDatos, db=Depends(obtener_conexion)):
    _buscar(db, rut, codigo)
    actualizar(db, "cartola_proveedor", datos.model_dump(), {"cpr_num_rut": rut, "cpr_cod_art": codigo.upper()})
    db.commit()
    return _buscar(db, rut, codigo)


@router.delete("/{rut}/{codigo}", status_code=status.HTTP_204_NO_CONTENT, summary="Quitar artículo de la cartola")
def borrar(rut: int, codigo: str, db=Depends(obtener_conexion)):
    """Quita el artículo. MySQL lo impide si el artículo está en inventario."""
    _buscar(db, rut, codigo)
    eliminar(db, "cartola_proveedor", {"cpr_num_rut": rut, "cpr_cod_art": codigo.upper()})
    db.commit()
    return Response(status_code=status.HTTP_204_NO_CONTENT)
