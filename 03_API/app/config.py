"""Configuración de la API: lee los datos de conexión desde 03_API/.env"""

import os
from dataclasses import dataclass
from pathlib import Path

from dotenv import load_dotenv

# .env está en 03_API, una carpeta arriba de app/
load_dotenv(Path(__file__).resolve().parent.parent / ".env")


@dataclass(frozen=True)
class Config:
    db_host: str = os.getenv("DB_HOST", "127.0.0.1")
    db_port: int = int(os.getenv("DB_PORT", "3306"))
    db_user: str = os.getenv("DB_USER", "root")
    db_password: str = os.getenv("DB_PASSWORD", "")
    db_name: str = os.getenv("DB_NAME", "gestion_comercial")


config = Config()
