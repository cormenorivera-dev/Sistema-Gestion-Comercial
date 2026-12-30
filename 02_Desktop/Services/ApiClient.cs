using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SGC.Desktop.Config;
using SGC.Desktop.Models;

namespace SGC.Desktop.Services;

/// <summary>Error de la API con un mensaje listo para mostrar al usuario.</summary>
public sealed class ApiException(string mensaje, int estadoHttp) : Exception(mensaje)
{
    /// <summary>Código HTTP (0 = no se pudo conectar).</summary>
    public int EstadoHttp { get; } = estadoHttp;
}

/// <summary>
/// Único punto de comunicación entre el ejecutable y la API.
/// Las pantallas nunca hablan con MySQL: siempre pasan por aquí.
/// Jerarquía: MySQL (datos) → API Python (reglas) → C# (pantallas).
/// </summary>
public sealed class ApiClient
{
    public static ApiClient Instancia { get; } = new();

    private static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(10) };

    private static readonly JsonSerializerOptions opcionesJson = new(JsonSerializerDefaults.Web)
    {
        // Los campos vacíos no se envían: la API aplica sus valores por defecto
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private ApiClient() { }

    private static Uri Base => new(AppConfig.Actual.ApiBaseUrl.TrimEnd('/') + "/");

    // ------------------------------------------------------------------
    // Sistema
    // ------------------------------------------------------------------
    public Task<Salud> SaludAsync() => EnviarAsync<Salud>(HttpMethod.Get, "salud");
    public Task<Resumen> ResumenAsync() => EnviarAsync<Resumen>(HttpMethod.Get, "resumen");
    public Task<ValidacionRut> ValidarRutAsync(int rut, string dv) =>
        EnviarAsync<ValidacionRut>(HttpMethod.Get, "rut/validar" + Consulta(("rut", rut.ToString()), ("dv", dv)));

    // ------------------------------------------------------------------
    // Proveedores
    // ------------------------------------------------------------------
    public Task<List<Proveedor>> ProveedoresAsync(string? buscar = null) =>
        EnviarAsync<List<Proveedor>>(HttpMethod.Get, "proveedores" + Consulta(("buscar", buscar)));

    public Task<Proveedor> ProveedorAsync(int rut) =>
        EnviarAsync<Proveedor>(HttpMethod.Get, $"proveedores/{rut}");

    public Task<Proveedor> CrearProveedorAsync(Proveedor proveedor) =>
        EnviarAsync<Proveedor>(HttpMethod.Post, "proveedores", proveedor);

    public Task<Proveedor> ModificarProveedorAsync(Proveedor proveedor) =>
        EnviarAsync<Proveedor>(HttpMethod.Put, $"proveedores/{proveedor.ProNumRut}", proveedor);

    public Task EliminarProveedorAsync(int rut) =>
        EnviarSinRespuestaAsync(HttpMethod.Delete, $"proveedores/{rut}");

    // ------------------------------------------------------------------
    // Cartola proveedores
    // ------------------------------------------------------------------
    public Task<List<Cartola>> CartolaAsync(int? rut = null, string? codigo = null) =>
        EnviarAsync<List<Cartola>>(HttpMethod.Get, "cartola" + Consulta(("rut", rut?.ToString()), ("codigo", codigo)));

    public Task<Cartola> CrearCartolaAsync(Cartola item) =>
        EnviarAsync<Cartola>(HttpMethod.Post, "cartola", item);

    public Task<Cartola> ModificarCartolaAsync(Cartola item) =>
        EnviarAsync<Cartola>(HttpMethod.Put, $"cartola/{item.CprNumRut}/{Uri.EscapeDataString(item.CprCodArt)}", item);

    public Task EliminarCartolaAsync(int rut, string codigo) =>
        EnviarSinRespuestaAsync(HttpMethod.Delete, $"cartola/{rut}/{Uri.EscapeDataString(codigo)}");

    // ------------------------------------------------------------------
    // Artículos proveedores (inventario)
    // ------------------------------------------------------------------
    public Task<List<Articulo>> ArticulosAsync(int? rut = null, string? buscar = null, bool soloCriticos = false) =>
        EnviarAsync<List<Articulo>>(HttpMethod.Get, "articulos" + Consulta(
            ("rut", rut?.ToString()), ("buscar", buscar), ("critico", soloCriticos ? "true" : null)));

    public Task<Articulo> CrearArticuloAsync(Articulo articulo) =>
        EnviarAsync<Articulo>(HttpMethod.Post, "articulos", articulo);

    public Task<Articulo> ModificarArticuloAsync(Articulo articulo) =>
        EnviarAsync<Articulo>(HttpMethod.Put, $"articulos/{articulo.CprNumRut}/{Uri.EscapeDataString(articulo.InvCodArt)}", articulo);

    public Task EliminarArticuloAsync(int rut, string codigo) =>
        EnviarSinRespuestaAsync(HttpMethod.Delete, $"articulos/{rut}/{Uri.EscapeDataString(codigo)}");

    // ------------------------------------------------------------------
    // Envío y manejo de errores
    // ------------------------------------------------------------------
    private static async Task<T> EnviarAsync<T>(HttpMethod metodo, string ruta, object? cuerpo = null)
    {
        using var respuesta = await EjecutarAsync(metodo, ruta, cuerpo);
        var resultado = await respuesta.Content.ReadFromJsonAsync<T>(opcionesJson);
        return resultado ?? throw new ApiException("La API respondió sin datos.", (int)respuesta.StatusCode);
    }

    private static async Task EnviarSinRespuestaAsync(HttpMethod metodo, string ruta)
    {
        using var respuesta = await EjecutarAsync(metodo, ruta, null);
    }

    private static async Task<HttpResponseMessage> EjecutarAsync(HttpMethod metodo, string ruta, object? cuerpo)
    {
        using var peticion = new HttpRequestMessage(metodo, new Uri(Base, ruta));
        if (cuerpo is not null)
        {
            peticion.Content = JsonContent.Create(cuerpo, cuerpo.GetType(), options: opcionesJson);
        }

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await http.SendAsync(peticion);
        }
        catch (HttpRequestException)
        {
            throw new ApiException($"No se pudo conectar con la API en {AppConfig.Actual.ApiBaseUrl}. Revisa que esté encendida (uvicorn).", 0);
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("La API no respondió a tiempo.", 0);
        }

        if (respuesta.IsSuccessStatusCode)
        {
            return respuesta;
        }

        var mensaje = await LeerMensajeErrorAsync(respuesta);
        var estado = (int)respuesta.StatusCode;
        respuesta.Dispose();
        throw new ApiException(mensaje, estado);
    }

    /// <summary>
    /// La API devuelve {"detail": "texto"} o, si falló una validación,
    /// {"detail": [{"msg": "..."}, ...]}. Se convierte en un texto legible.
    /// </summary>
    private static async Task<string> LeerMensajeErrorAsync(HttpResponseMessage respuesta)
    {
        try
        {
            using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
            if (documento.RootElement.TryGetProperty("detail", out var detalle))
            {
                if (detalle.ValueKind == JsonValueKind.String)
                {
                    return detalle.GetString()!;
                }

                if (detalle.ValueKind == JsonValueKind.Array)
                {
                    var mensajes = detalle.EnumerateArray()
                        .Select(e => e.TryGetProperty("msg", out var m) ? m.GetString() ?? string.Empty : string.Empty)
                        .Select(m => m.Replace("Value error, ", string.Empty))
                        .Where(m => m.Length > 0);
                    return string.Join(Environment.NewLine, mensajes);
                }
            }
        }
        catch (JsonException)
        {
            // La respuesta no era JSON: se usa el mensaje genérico de abajo
        }

        return respuesta.StatusCode == HttpStatusCode.NotFound
            ? "No se encontró el registro."
            : $"La API respondió con error {(int)respuesta.StatusCode}.";
    }

    private static string Consulta(params (string Clave, string? Valor)[] parametros)
    {
        var partes = parametros
            .Where(p => !string.IsNullOrWhiteSpace(p.Valor))
            .Select(p => $"{p.Clave}={Uri.EscapeDataString(p.Valor!.Trim())}")
            .ToList();
        return partes.Count == 0 ? string.Empty : "?" + string.Join("&", partes);
    }
}
