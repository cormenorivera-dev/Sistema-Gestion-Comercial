using System.Globalization;
using System.Text.Json.Serialization;

namespace SGC.Desktop.Models;

// Los nombres JSON son los mismos de las columnas de MySQL y de la API
// (29 campos coincidentes). En C# se usan nombres en formato PascalCase.

/// <summary>Tabla PROVEEDORES (14 campos).</summary>
public sealed class Proveedor
{
    [JsonPropertyName("pro_num_rut")] public int ProNumRut { get; set; }
    [JsonPropertyName("pro_dig_num")] public string ProDigNum { get; set; } = string.Empty;
    [JsonPropertyName("pro_raz_soc")] public string ProRazSoc { get; set; } = string.Empty;
    [JsonPropertyName("pro_calle")] public string? ProCalle { get; set; }
    [JsonPropertyName("pro_num_calle")] public string? ProNumCalle { get; set; }
    [JsonPropertyName("pro_ciu")] public string? ProCiu { get; set; }
    [JsonPropertyName("pro_pai")] public string? ProPai { get; set; }
    [JsonPropertyName("pro_cond_comp")] public string? ProCondComp { get; set; }
    [JsonPropertyName("pro_nom_cont1")] public string? ProNomCont1 { get; set; }
    [JsonPropertyName("pro_tel_cont1")] public string? ProTelCont1 { get; set; }
    [JsonPropertyName("pro_mail_cont1")] public string? ProMailCont1 { get; set; }
    [JsonPropertyName("pro_nom_cont2")] public string? ProNomCont2 { get; set; }
    [JsonPropertyName("pro_tel_cont2")] public string? ProTelCont2 { get; set; }
    [JsonPropertyName("pro_mail_cont2")] public string? ProMailCont2 { get; set; }

    /// <summary>RUT con guion para mostrar en pantalla (no se envía a la API).</summary>
    [JsonIgnore] public string RutCompleto => $"{ProNumRut.ToString("N0", new CultureInfo("es-CL"))}-{ProDigNum}";
}

/// <summary>Tabla CARTOLA_PROVEEDOR (6 campos) + razón social del proveedor.</summary>
public sealed class Cartola
{
    [JsonPropertyName("cpr_num_rut")] public int CprNumRut { get; set; }
    [JsonPropertyName("cpr_cod_art")] public string CprCodArt { get; set; } = string.Empty;
    [JsonPropertyName("cpr_val_com")] public decimal? CprValCom { get; set; }
    [JsonPropertyName("cpr_val_vta")] public decimal? CprValVta { get; set; }
    [JsonPropertyName("cpr_util")] public decimal? CprUtil { get; set; }
    [JsonPropertyName("cpr_ped_max")] public int? CprPedMax { get; set; }

    // Solo lectura: lo agrega la API desde PROVEEDORES
    [JsonPropertyName("pro_raz_soc")] public string? ProRazSoc { get; set; }
}

/// <summary>Tabla INVENTARIO (9 campos) + datos de apoyo que calcula la API.</summary>
public sealed class Articulo
{
    [JsonPropertyName("cpr_num_rut")] public int CprNumRut { get; set; }
    [JsonPropertyName("inv_cod_art")] public string InvCodArt { get; set; } = string.Empty;
    [JsonPropertyName("inv_des_lar")] public string? InvDesLar { get; set; }
    [JsonPropertyName("inv_des_cor")] public string? InvDesCor { get; set; }
    [JsonPropertyName("inv_stock")] public int InvStock { get; set; }
    [JsonPropertyName("inv_stock_min")] public int InvStockMin { get; set; }
    [JsonPropertyName("inv_emb")] public string? InvEmb { get; set; }
    [JsonPropertyName("inv_val_vta")] public decimal? InvValVta { get; set; }
    [JsonPropertyName("inv_val_com")] public decimal? InvValCom { get; set; }

    // Solo lectura: los agrega la API
    [JsonPropertyName("pro_raz_soc")] public string? ProRazSoc { get; set; }
    [JsonPropertyName("stock_critico")] public bool StockCritico { get; set; }
}

/// <summary>Respuesta de /resumen (tarjetas del panel de control).</summary>
public sealed class Resumen
{
    [JsonPropertyName("proveedores")] public int Proveedores { get; set; }
    [JsonPropertyName("productos")] public int Productos { get; set; }
    [JsonPropertyName("stock_critico")] public int StockCritico { get; set; }
}

/// <summary>Respuesta de /salud.</summary>
public sealed class Salud
{
    [JsonPropertyName("estado")] public string Estado { get; set; } = string.Empty;
    [JsonPropertyName("base_datos")] public string BaseDatos { get; set; } = string.Empty;
    [JsonPropertyName("mysql")] public string Mysql { get; set; } = string.Empty;
}

/// <summary>Respuesta de /rut/validar.</summary>
public sealed class ValidacionRut
{
    [JsonPropertyName("rut")] public int Rut { get; set; }
    [JsonPropertyName("dv")] public string Dv { get; set; } = string.Empty;
    [JsonPropertyName("valido")] public bool Valido { get; set; }
    [JsonPropertyName("dv_correcto")] public string DvCorrecto { get; set; } = string.Empty;
}
