"""Pruebas de la API del SGC (equivalente al script 05 de la base de datos).

Uso (con la API corriendo en otra terminal):
    python pruebas_api.py

Crea los datos demo (RUT 76000000-0, 76000001-9, 76000002-7), prueba las
reglas y al final BORRA todo lo que creó. Resultado esperado: todo PASA.
Solo usa la biblioteca estándar de Python.
"""

import json
import urllib.error
import urllib.request

URL = "http://127.0.0.1:8000"
DEMO = [(76000000, "0", "Distribuidora Demo A", 1800, 150),
        (76000001, "9", "Distribuidora Demo B", 1650, 150),
        (76000002, "7", "Distribuidora Demo C", 1950, 100)]
resultados: list[tuple[str, str, str]] = []


def pedir(metodo: str, ruta: str, cuerpo: dict | None = None) -> tuple[int, object]:
    datos = json.dumps(cuerpo).encode("utf-8") if cuerpo is not None else None
    peticion = urllib.request.Request(URL + ruta, data=datos, method=metodo,
                                      headers={"Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(peticion) as respuesta:
            texto = respuesta.read().decode("utf-8")
            return respuesta.status, (json.loads(texto) if texto else None)
    except urllib.error.HTTPError as error:
        texto = error.read().decode("utf-8")
        return error.code, (json.loads(texto) if texto else None)


def probar(nombre: str, esperado, obtenido) -> None:
    resultados.append((nombre, str(esperado), str(obtenido)))


def limpiar() -> None:
    for rut, *_ in DEMO:
        pedir("DELETE", f"/articulos/{rut}/MANI001")
        pedir("DELETE", f"/cartola/{rut}/MANI001")
        pedir("DELETE", f"/proveedores/{rut}")


def main() -> None:
    try:
        estado, _ = pedir("GET", "/salud")
    except urllib.error.URLError:
        print("No se pudo conectar con la API. ¿Está corriendo uvicorn en otra terminal?")
        return
    probar("01 API y MySQL responden (/salud)", 200, estado)

    _, r = pedir("GET", "/rut/validar?rut=76000006&dv=k")
    probar("02 Validar RUT 76000006-k", True, r["valido"])

    try:
        codigos = [pedir("POST", "/proveedores", {"pro_num_rut": rut, "pro_dig_num": dv, "pro_raz_soc": nombre,
                                                  "pro_ciu": "Chillán"})[0] for rut, dv, nombre, *_ in DEMO]
        probar("03 Crear 3 proveedores demo", [201, 201, 201], codigos)

        estado, r = pedir("POST", "/proveedores", {"pro_num_rut": 76000003, "pro_dig_num": "9", "pro_raz_soc": "RUT Malo"})
        probar("04 Rechazar RUT inválido", 422, estado)

        estado, _ = pedir("POST", "/proveedores", {"pro_num_rut": 76000000, "pro_dig_num": "0", "pro_raz_soc": "Repetido"})
        probar("05 Rechazar proveedor repetido", 409, estado)

        estado, _ = pedir("POST", "/proveedores", {"pro_num_rut": 76000006, "pro_dig_num": "K", "pro_raz_soc": "X",
                                                   "pro_mail_cont1": "correo-malo"})
        probar("06 Rechazar correo mal escrito", 422, estado)

        estado, r = pedir("PUT", "/proveedores/76000000", {"pro_raz_soc": "Distribuidora Demo A", "pro_cond_comp": "Contado"})
        probar("07 Modificar proveedor", "Contado", r.get("pro_cond_comp") if estado == 200 else estado)

        codigos = [pedir("POST", "/cartola", {"cpr_num_rut": rut, "cpr_cod_art": "mani001", "cpr_val_com": compra,
                                              "cpr_val_vta": 2500, "cpr_ped_max": 300})[0] for rut, _, _, compra, _ in DEMO]
        probar("08 Agregar MANI001 a la cartola de los 3", [201, 201, 201], codigos)

        estado, _ = pedir("POST", "/cartola", {"cpr_num_rut": 99999999, "cpr_cod_art": "MANI001"})
        probar("09 Rechazar cartola de proveedor inexistente", 404, estado)

        codigos = [pedir("POST", "/articulos", {"cpr_num_rut": rut, "inv_cod_art": "MANI001", "inv_des_cor": "Maní 1 kg",
                                                "inv_stock": stock, "inv_stock_min": 50, "inv_val_com": compra,
                                                "inv_val_vta": 2500})[0] for rut, _, _, compra, stock in DEMO]
        probar("10 Crear artículos relacionados", [201, 201, 201], codigos)

        estado, _ = pedir("POST", "/articulos", {"cpr_num_rut": 76000000, "inv_cod_art": "NOEXISTE"})
        probar("11 Rechazar artículo sin cartola", 409, estado)

        estado, _ = pedir("PUT", "/articulos/76000000/MANI001", {"inv_stock": -5})
        probar("12 Rechazar stock negativo", 422, estado)

        _, lista = pedir("GET", "/articulos?buscar=MANI001")
        demo = [a for a in lista if a["cpr_num_rut"] in {d[0] for d in DEMO}]
        probar("13 Stock total MANI001", 400, sum(a["inv_stock"] for a in demo))

        _, lista = pedir("GET", "/cartola?codigo=MANI001")
        demo = sorted((c for c in lista if c["cpr_num_rut"] in {d[0] for d in DEMO}), key=lambda c: c["cpr_val_com"])
        probar("14 Menor precio de compra", "1650 Distribuidora Demo B",
               f"{demo[0]['cpr_val_com']:.0f} {demo[0]['pro_raz_soc']}" if demo else "sin datos")

        estado, _ = pedir("DELETE", "/proveedores/76000000")
        probar("15 Rechazar borrar proveedor con artículos", 409, estado)

        _, r = pedir("GET", "/resumen")
        probar("16 Resumen cuenta los proveedores demo", True, r["proveedores"] >= 3)
    finally:
        limpiar()

    estado, _ = pedir("GET", "/proveedores/76000000")
    probar("17 Datos de prueba eliminados", 404, estado)

    print(f"\n{'N°/Prueba':<48}{'Esperado':<28}{'Obtenido':<28}Resultado")
    print("-" * 115)
    pasaron = 0
    for nombre, esperado, obtenido in resultados:
        ok = esperado == obtenido
        pasaron += ok
        print(f"{nombre:<48}{esperado:<28}{obtenido:<28}{'PASA' if ok else 'FALLA'}")
    print(f"\n{pasaron} de {len(resultados)} pruebas pasaron")


if __name__ == "__main__":
    main()
