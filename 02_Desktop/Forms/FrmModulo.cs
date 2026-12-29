using SGC.Desktop.Config;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Forms;

/// <summary>
/// Ventana que muestra un módulo (Proveedores, Cartola, Artículos) cuando se
/// abre desde el menú de empleado. Recibe la pantalla del módulo como
/// UserControl, así la misma pantalla sirve también en el panel del jefe.
/// </summary>
public sealed class FrmModulo : Form
{
    public FrmModulo(string titulo, Control contenido)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = $"Sistema de Gestión Comercial - {titulo}";
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(800, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        contenido.Dock = DockStyle.Fill;

        // Encabezado: nombre del módulo y usuario
        var encabezado = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Tema.Encabezado, Padding = new Padding(18, 8, 18, 6) };
        var usuario = new Label { Text = $"{Sesion.Nombre}  ·  {Sesion.Rol}", Dock = DockStyle.Top, Height = 18, ForeColor = Tema.LateralTexto, Font = Tema.Pequena };
        var nombre = new Label { Text = titulo.ToUpperInvariant(), Dock = DockStyle.Top, Height = 26, ForeColor = Color.White, Font = Tema.Subtitulo };
        encabezado.Controls.Add(usuario);
        encabezado.Controls.Add(nombre);

        // Pie: botón para volver al menú (también con la tecla Esc)
        var pie = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Tema.Tarjeta, Padding = new Padding(16, 10, 16, 10) };
        var volver = new Button
        {
            Text = "←  Volver al menú",
            Dock = DockStyle.Right,
            Width = 190,
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Primario,
            ForeColor = Color.White,
            Font = Tema.Subtitulo,
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel
        };
        volver.FlatAppearance.BorderSize = 0;
        pie.Controls.Add(volver);
        Tema.AplicarBorde(pie);

        Controls.Add(contenido);
        Controls.Add(pie);
        Controls.Add(encabezado);

        CancelButton = volver;
        ResumeLayout(false);
        PerformLayout();
    }
}
