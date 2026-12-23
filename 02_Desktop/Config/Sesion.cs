namespace SGC.Desktop.Config;

/// <summary>
/// Usuario que inició sesión. En la Etapa 02 es una sesión de demostración;
/// en la Etapa 07 se llenará con el usuario validado contra MySQL.
/// </summary>
public static class Sesion
{
    public static string Nombre { get; private set; } = string.Empty;
    public static string Rol { get; private set; } = string.Empty;

    public static void Iniciar(string nombre, string rol)
    {
        Nombre = nombre;
        Rol = rol;
    }

    public static void Cerrar()
    {
        Nombre = string.Empty;
        Rol = string.Empty;
    }
}
