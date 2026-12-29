"""Modelos de datos: definen qué campos recibe y devuelve la API y sus reglas.

Los nombres de los campos son los mismos de las columnas de MySQL
(29 campos coincidentes), para que C#, Python y MySQL hablen igual.
"""

from pydantic import BaseModel, Field, field_validator, model_validator

from .rut import calcular_dv, es_valido

PATRON_CORREO = r"^[^@\s]+@[^@\s]+\.[^@\s]+$"


def _texto_limpio(valor: str | None) -> str | None:
    """Quita espacios sobrantes; un texto vacío se guarda como NULL."""
    if valor is None:
        return None
    valor = valor.strip()
    return valor or None


# ---------------------------------------------------------------------------
# PROVEEDORES
# ---------------------------------------------------------------------------

class ProveedorDatos(BaseModel):
    """Campos que se pueden modificar (todo menos el RUT)."""
    pro_raz_soc: str = Field(min_length=1, max_length=100, examples=["Distribuidora Demo A"])
    pro_calle: str | None = Field(None, max_length=100)
    pro_num_calle: str | None = Field(None, max_length=10)
    pro_ciu: str | None = Field(None, max_length=60, examples=["Chillán"])
    pro_pai: str = Field("Chile", max_length=40)
    pro_cond_comp: str | None = Field(None, max_length=30, examples=["Crédito 30 días"])
    pro_nom_cont1: str | None = Field(None, max_length=80)
    pro_tel_cont1: str | None = Field(None, max_length=15)
    pro_mail_cont1: str | None = Field(None, max_length=100, pattern=PATRON_CORREO)
    pro_nom_cont2: str | None = Field(None, max_length=80)
    pro_tel_cont2: str | None = Field(None, max_length=15)
    pro_mail_cont2: str | None = Field(None, max_length=100, pattern=PATRON_CORREO)

    @field_validator("*", mode="before")
    @classmethod
    def limpiar_textos(cls, valor):
        return _texto_limpio(valor) if isinstance(valor, str) else valor


class ProveedorCrear(ProveedorDatos):
    pro_num_rut: int = Field(ge=1, le=99_999_999, examples=[76000000])
    pro_dig_num: str = Field(min_length=1, max_length=1, examples=["0"])

    @field_validator("pro_dig_num")
    @classmethod
    def dv_mayuscula(cls, valor: str) -> str:
        return valor.upper()

    @model_validator(mode="after")
    def validar_rut(self):
        if not es_valido(self.pro_num_rut, self.pro_dig_num):
            raise ValueError(
                f"RUT inválido: {self.pro_num_rut}-{self.pro_dig_num}. "
                f"El dígito verificador correcto es {calcular_dv(self.pro_num_rut)}."
            )
        return self


class Proveedor(ProveedorDatos):
    """Respuesta: un proveedor tal como está en la base."""
    pro_num_rut: int
    pro_dig_num: str
    pro_mail_cont1: str | None = None
    pro_mail_cont2: str | None = None


# ---------------------------------------------------------------------------
# CARTOLA PROVEEDORES
# ---------------------------------------------------------------------------

class CartolaDatos(BaseModel):
    cpr_val_com: float | None = Field(None, ge=0, examples=[1800])
    cpr_val_vta: float | None = Field(None, ge=0, examples=[2500])
    cpr_util: float | None = Field(None, examples=[700])
    cpr_ped_max: int | None = Field(None, ge=0, examples=[300])


class CartolaCrear(CartolaDatos):
    cpr_num_rut: int = Field(ge=1, le=99_999_999, examples=[76000000])
    cpr_cod_art: str = Field(min_length=1, max_length=20, examples=["MANI001"])

    @field_validator("cpr_cod_art")
    @classmethod
    def codigo_mayuscula(cls, valor: str) -> str:
        return valor.strip().upper()


class Cartola(CartolaCrear):
    pro_raz_soc: str | None = None


# ---------------------------------------------------------------------------
# ARTÍCULOS PROVEEDORES (tabla inventario)
# ---------------------------------------------------------------------------

class ArticuloDatos(BaseModel):
    inv_des_lar: str | None = Field(None, max_length=150, examples=["Maní tostado sin sal 1 kg"])
    inv_des_cor: str | None = Field(None, max_length=40, examples=["Maní 1 kg"])
    inv_stock: int = Field(0, ge=0, examples=[150])
    inv_stock_min: int = Field(0, ge=0, examples=[50])
    inv_emb: str | None = Field(None, max_length=30, examples=["Bolsa 1 kg"])
    inv_val_vta: float | None = Field(None, ge=0, examples=[2500])
    inv_val_com: float | None = Field(None, ge=0, examples=[1800])

    @field_validator("inv_des_lar", "inv_des_cor", "inv_emb", mode="before")
    @classmethod
    def limpiar_textos(cls, valor):
        return _texto_limpio(valor) if isinstance(valor, str) else valor


class ArticuloCrear(ArticuloDatos):
    cpr_num_rut: int = Field(ge=1, le=99_999_999, examples=[76000000])
    inv_cod_art: str = Field(min_length=1, max_length=20, examples=["MANI001"])

    @field_validator("inv_cod_art")
    @classmethod
    def codigo_mayuscula(cls, valor: str) -> str:
        return valor.strip().upper()


class Articulo(ArticuloCrear):
    pro_raz_soc: str | None = None
    stock_critico: bool = False


# ---------------------------------------------------------------------------
# OTROS
# ---------------------------------------------------------------------------

class ValidacionRut(BaseModel):
    rut: int
    dv: str
    valido: bool
    dv_correcto: str


class Resumen(BaseModel):
    proveedores: int
    productos: int
    stock_critico: int
