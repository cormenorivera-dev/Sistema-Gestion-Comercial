namespace SGC.Desktop.Theme;

/// <summary>
/// Colores y fuentes del SGC en un solo lugar, tomados de los diseños.
/// Si cambias un color aquí, cambia en todas las pantallas.
/// </summary>
internal static class Tema
{
    // Barras oscuras (encabezado, menú lateral, barra de estado)
    public static readonly Color Encabezado = Color.FromArgb(28, 43, 63);
    public static readonly Color Lateral = Color.FromArgb(31, 45, 64);
    public static readonly Color LateralSeleccion = Color.FromArgb(46, 74, 107);
    public static readonly Color LateralTexto = Color.FromArgb(203, 213, 225);
    public static readonly Color LateralTitulo = Color.FromArgb(125, 145, 170);

    // Zona de trabajo
    public static readonly Color Fondo = Color.FromArgb(241, 244, 248);
    public static readonly Color Tarjeta = Color.White;
    public static readonly Color Borde = Color.FromArgb(222, 228, 236);
    public static readonly Color Primario = Color.FromArgb(31, 78, 121);
    public static readonly Color Texto = Color.FromArgb(31, 41, 55);
    public static readonly Color TextoSuave = Color.FromArgb(107, 114, 128);

    public static readonly Font Normal = new("Segoe UI", 10F);
    public static readonly Font Pequena = new("Segoe UI", 9F);
    public static readonly Font Seccion = new("Segoe UI Semibold", 8.5F);
    public static readonly Font Subtitulo = new("Segoe UI Semibold", 11F);
    public static readonly Font Titulo = new("Segoe UI Semibold", 15F);
    public static readonly Font Numero = new("Segoe UI Semibold", 20F);

    /// <summary>Dibuja un borde fino alrededor de un panel (tarjetas).</summary>
    public static void AplicarBorde(Control control)
    {
        control.Paint += (_, e) =>
        {
            using var lapiz = new Pen(Borde);
            e.Graphics.DrawRectangle(lapiz, 0, 0, control.Width - 1, control.Height - 1);
        };
    }
}
