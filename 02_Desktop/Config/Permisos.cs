namespace SGC.Desktop.Config;

/// <summary>Datos de un módulo: clave interna, nombre visible y descripción.</summary>
public sealed record ModuloInfo(string Clave, string Titulo, string Descripcion);

/// <summary>
/// Qué módulos ve cada rol. En la demo está escrito aquí; en la Etapa 07
/// se leerá desde MySQL y el jefe de local lo administrará desde la interfaz.
/// </summary>
public static class Permisos
{
    // Roles
    public const string JefeLocal = "Jefe de local";
    public const string Vendedor = "Vendedor";
    public const string Bodeguero = "Bodeguero";

    // Módulos maestros (el nombre visible se cambia solo aquí)
    public static readonly ModuloInfo Proveedores =
        new("proveedores", "Proveedores", "Registro y mantención de proveedores");

    public static readonly ModuloInfo Cartola =
        new("cartola", "Cartola proveedores", "Artículos que entrega cada proveedor");

    public static readonly ModuloInfo Articulos =
        new("inventario", "Artículos proveedores", "Inventario: maestro de productos y stock");

    public static IReadOnlyList<ModuloInfo> Maestros { get; } = new[] { Proveedores, Cartola, Articulos };

    // Módulos permitidos por rol (el jefe de local tiene acceso total)
    private static readonly Dictionary<string, string[]> modulosPorRol = new()
    {
        [Vendedor] = new[] { "proveedores", "cartola", "inventario" },
        [Bodeguero] = new[] { "inventario" }
    };

    public static bool EsJefe(string rol) => rol == JefeLocal;

    public static bool PuedeAcceder(string rol, string clave)
    {
        if (EsJefe(rol) || clave == "inicio")
        {
            return true;
        }

        return modulosPorRol.TryGetValue(rol, out var modulos) && modulos.Contains(clave);
    }

    public static IReadOnlyList<ModuloInfo> MaestrosPermitidos(string rol) =>
        Maestros.Where(m => PuedeAcceder(rol, m.Clave)).ToList();
}
