"""Rutas de PROVEEDORES: /proveedores"""

from fastapi import APIRouter, Depends, HTTPException, Response, status

from ..database import actualizar, consultar, consultar_uno, eliminar, insertar, obtener_conexion
from ..schemas import Proveedor, ProveedorCrear, ProveedorDatos

router = APIRouter(prefix="/proveedores", tags=["Proveedores"])

COLUMNAS = (
    "pro_num_rut, pro_dig_num, pro_raz_soc, pro_calle, pro_num_calle, pro_ciu, pro_pai, "
    "pro_cond_comp, pro_nom_cont1, pro_tel_cont1, pro_mail_cont1, "
    "pro_nom_cont2, pro_tel_cont2, pro_mail_cont2"
)


def _buscar(db, rut: int) -> dict:
    proveedor = consultar_uno(db, f"SELECT {COLUMNAS} FROM proveedores WHERE pro_num_rut = %s", (rut,))
    if proveedor is None:
        raise HTTPException(status.HTTP_404_NOT_FOUND, f"No existe el proveedor con RUT {rut}.")
    return proveedor


@router.get("", response_model=list[Proveedor], summary="Listar proveedores")
def listar(buscar: str | None = None, db=Depends(obtener_conexion)):
    """Lista los proveedores. `buscar` filtra por razón social o RUT."""
    sql = f"SELECT {COLUMNAS} FROM proveedores"
    parametros: list = []
    if buscar:
        sql += " WHERE pro_raz_soc LIKE %s OR CAST(pro_num_rut AS CHAR) LIKE %s"
        parametros = [f"%{buscar.strip()}%"] * 2
    sql += " ORDER BY pro_raz_soc"
    return consultar(db, sql, parametros)


@router.get("/{rut}", response_model=Proveedor, summary="Ver un proveedor")
def obtener(rut: int, db=Depends(obtener_conexion)):
    return _buscar(db, rut)


@router.post("", response_model=Proveedor, status_code=status.HTTP_201_CREATED, summary="Crear proveedor")
def crear(datos: ProveedorCrear, db=Depends(obtener_conexion)):
    """Crea un proveedor. El RUT se valida aquí (Módulo 11) y otra vez en MySQL."""
    if consultar_uno(db, "SELECT 1 FROM proveedores WHERE pro_num_rut = %s", (datos.pro_num_rut,)):
        raise HTTPException(status.HTTP_409_CONFLICT, f"Ya existe un proveedor con RUT {datos.pro_num_rut}.")
    insertar(db, "proveedores", datos.model_dump())
    db.commit()
    return _buscar(db, datos.pro_num_rut)


@router.put("/{rut}", response_model=Proveedor, summary="Modificar proveedor")
def modificar(rut: int, datos: ProveedorDatos, db=Depends(obtener_conexion)):
    """Modifica los datos de un proveedor. El RUT no se cambia."""
    _buscar(db, rut)
    actualizar(db, "proveedores", datos.model_dump(), {"pro_num_rut": rut})
    db.commit()
    return _buscar(db, rut)


@router.delete("/{rut}", status_code=status.HTTP_204_NO_CONTENT, summary="Eliminar proveedor")
def borrar(rut: int, db=Depends(obtener_conexion)):
    """Elimina un proveedor. MySQL lo impide si tiene artículos en su cartola."""
    _buscar(db, rut)
    eliminar(db, "proveedores", {"pro_num_rut": rut})
    db.commit()
    return Response(status_code=status.HTTP_204_NO_CONTENT)
