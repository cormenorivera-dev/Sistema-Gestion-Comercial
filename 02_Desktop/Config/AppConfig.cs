using System.Text.Json;

namespace SGC.Desktop.Config;

/// <summary>
/// Lee appsettings.json (junto al .exe). Así la dirección de la API se cambia
/// sin recompilar: hoy apunta a este PC, en la Etapa 08 apuntará al servidor
/// que compartirán las sucursales.
/// </summary>
public sealed class AppConfig
{
    public static AppConfig Actual { get; set; } = new();

    public string ApiBaseUrl { get; init; } = "http://127.0.0.1:8000";
    public string Entorno { get; init; } = "Desarrollo";

    public static string Version =>
        typeof(AppConfig).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";

    public static AppConfig Cargar()
    {
        var ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(ruta))
        {
            return new AppConfig();
        }

        using var documento = JsonDocument.Parse(File.ReadAllText(ruta));
        var raiz = documento.RootElement;

        string Leer(string seccion, string clave, string porDefecto) =>
            raiz.TryGetProperty(seccion, out var s)
            && s.TryGetProperty(clave, out var v)
            && v.ValueKind == JsonValueKind.String
                ? v.GetString()!
                : porDefecto;

        return new AppConfig
        {
            ApiBaseUrl = Leer("Api", "BaseUrl", "http://127.0.0.1:8000"),
            Entorno = Leer("App", "Entorno", "Desarrollo")
        };
    }
}
