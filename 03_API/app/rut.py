"""RUT chileno: cálculo del dígito verificador con Módulo 11.

Es la misma fórmula de fn_calcular_dv_rut en MySQL. La API valida primero
para responder un error claro; MySQL vuelve a validar con su trigger.
"""


def calcular_dv(rut: int) -> str:
    """Multiplica los dígitos de derecha a izquierda por 2,3,4,5,6,7,2,3...
    suma, y calcula 11 - (suma mod 11). 11 -> '0', 10 -> 'K'."""
    suma, factor = 0, 2
    while rut > 0:
        suma += (rut % 10) * factor
        rut //= 10
        factor = 2 if factor == 7 else factor + 1
    resto = 11 - (suma % 11)
    if resto == 11:
        return "0"
    if resto == 10:
        return "K"
    return str(resto)


def es_valido(rut: int, dv: str) -> bool:
    if rut is None or dv is None or not 1 <= rut <= 99_999_999:
        return False
    return dv.strip().upper() == calcular_dv(rut)
