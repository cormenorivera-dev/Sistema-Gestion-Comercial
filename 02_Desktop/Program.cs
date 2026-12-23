using SGC.Desktop.Config;
using SGC.Desktop.Forms;

namespace SGC.Desktop;

internal static class Program
{
    /// <summary>
    /// Punto de entrada: carga la configuración y repite el ciclo
    /// inicio de sesión → ventana según el rol:
    ///  - Jefe de local: panel completo (FrmPrincipal).
    ///  - Otros roles: menú de módulos permitidos (FrmMenuEmpleado).
    /// "Cerrar sesión" vuelve al inicio de sesión; la X termina la aplicación.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        AppConfig.Actual = AppConfig.Cargar();

        while (true)
        {
            using (var login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return; // Se cerró el inicio de sesión: la aplicación termina
                }
            }

            using Form ventana = Permisos.EsJefe(Sesion.Rol)
                ? new FrmPrincipal()
                : new FrmMenuEmpleado();

            Application.Run(ventana);

            if (ventana is not IVentanaSesion { CerroSesion: true })
            {
                return; // Se cerró con la X: la aplicación termina
            }

            Sesion.Cerrar(); // Vuelve al inicio de sesión
        }
    }
}
