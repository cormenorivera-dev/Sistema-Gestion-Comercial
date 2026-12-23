namespace SGC.Desktop.Forms;

/// <summary>
/// Ventana que se abre después del inicio de sesión (panel del jefe o menú
/// de empleado). Indica si se salió con "Cerrar sesión" para volver al login.
/// </summary>
public interface IVentanaSesion
{
    bool CerroSesion { get; }
}
