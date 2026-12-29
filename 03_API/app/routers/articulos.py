"""Rutas de ARTÍCULOS PROVEEDORES (tabla inventario): /articulos"""

from fastapi import APIRouter, Depends, HTTPException, Response, status

from ..database import actualizar, consultar, consultar_uno, eliminar, insertar, obtener_conexion
from ..schemas import Articulo, ArticuloCrear, ArticuloDatos

router = APIRouter(prefix="/articulos", tags=["Artículos proveedores"])

SELECT_BASE = """
    SELECT i.cpr_num_rut, i.inv_cod_art, i.inv_des_lar, i.inv_des_cor, i.inv_stock,
           i.inv_stock_min, i.inv_emb, i.inv_val_vta, i.inv_val_com, p.pro_raz_soc,
           (i.inv_stock <= i.inv_stock_min) AS stock_critico
    FROM inventario i
    JOIN proveedores p ON p.pro_num_rut = i.cpr_num_rut
"""


def _buscar(db, rut: int, codigo: str) -> dict:
    fila = consultar_uno(db, SELECT_BASE + " WHERE i.cpr_num_rut = %s AND i.inv_cod_art = %s", (rut, codigo.upper()))
    if fila is None:
        raise HTTPException(status.HTTP_404_NOT_FOUND, f"No existe el artículo {codigo.upper()} del proveedor {rut}.")
    return fila


@router.get("", response_model=list[Articulo], summary="Listar artículos")
def listar(rut: int | None = None, buscar: str | None = None, critico: bool = False, db=Depends(obtener_conexion)):
    """Lista artículos. Filtros: `rut` del proveedor, `buscar` en código o
    descripción, y `critico=true` para ver solo los de stock crítico."""
    condiciones, parametros = [], []
    if rut is not None:
        condiciones.append("i.cpr_num_rut = %s")
        parametros.append(rut)
    if buscar:
        condiciones.append("(i.inv_cod_art LIKE %s OR i.inv_des_cor LIKE %s OR i.inv_des_lar LIKE %s)")
        parametros += [f"%{buscar.strip()}%"] * 3
    if critico:
        condiciones.append("i.inv_stock <= i.inv_stock_min")
    sql = SELECT_BASE
    if condiciones:
        sql += " WHERE " + " AND ".join(condiciones)
    sql += " ORDER BY i.inv_cod_art, p.pro_raz_soc"
    return consultar(db, sql, parametros)


@router.get("/{rut}/{codigo}", response_model=Articulo, summary="Ver un artículo")
def obtener(rut: int, codigo: str, db=Depends(obtener_conexion)):
    return _buscar(db, rut, codigo)


@router.post("", response_model=Articulo, status_code=status.HTTP_201_CREATED, summary="Crear artículo")
def crear(datos: ArticuloCrear, db=Depends(obtener_conexion)):
    """Crea un artículo. Debe existir antes en la cartola de ese proveedor."""
    if not consultar_uno(db, "SELECT 1 FROM cartola_proveedor WHERE cpr_num_rut = %s AND cpr_cod_art = %s",
                         (datos.cpr_num_rut, datos.inv_cod_art)):
        raise HTTPException(
            status.HTTP_409_CONFLICT,
            f"El artículo {datos.inv_cod_art} no está en la cartola del proveedor {datos.cpr_num_rut}. "
            "Agrégalo primero en Cartola proveedores.",
        )
    if consultar_uno(db, "SELECT 1 FROM inventario WHERE cpr_num_rut = %s AND inv_cod_art = %s",
                     (datos.cpr_num_rut, datos.inv_cod_art)):
        raise HTTPException(status.HTTP_409_CONFLICT, f"El artículo {datos.inv_cod_art} ya existe para este proveedor.")
    insertar(db, "inventario", datos.model_dump())
    db.commit()
    return _buscar(db, datos.cpr_num_rut, datos.inv_cod_art)


@router.put("/{rut}/{codigo}", response_model=Articulo, summary="Modificar artículo")
def modificar(rut: int, codigo: str, datos: ArticuloDatos, db=Depends(obtener_conexion)):
    _buscar(db, rut, codigo)
    actualizar(db, "inventario", datos.model_dump(), {"cpr_num_rut": rut, "inv_cod_art": codigo.upper()})
    db.commit()
    return _buscar(db, rut, codigo)


@router.delete("/{rut}/{codigo}", status_code=status.HTTP_204_NO_CONTENT, summary="Eliminar artículo")
def borrar(rut: int, codigo: str, db=Depends(obtener_conexion)):
    _buscar(db, rut, codigo)
    eliminar(db, "inventario", {"cpr_num_rut": rut, "inv_cod_art": codigo.upper()})
    db.commit()
    return Response(status_code=status.HTTP_204_NO_CONTENT)
