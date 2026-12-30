using SGC.Desktop.Config;
using SGC.Desktop.Controles;
using SGC.Desktop.Modulos;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Forms;

/// <summary>
/// Menú de empleado (vendedor, bodeguero): un botón grande por cada módulo
/// permitido para su rol y "Cerrar sesión". Cada botón abre el módulo en
/// su propia ventana (FrmModulo).
/// </summary>
public sealed class FrmMenuEmpleado : Form, IVentanaSesion
{
    private const int AltoBoton = 64;

    public bool CerroSesion { get; private set; }

    public FrmMenuEmpleado()
    {
        var modulos = Permisos.MaestrosPermitidos(Sesion.Rol);

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = $"Sistema de Gestión Comercial - {Sesion.Nombre}";
        // Alto según la cantidad de botones: encabezado + botones + cerrar sesión + pie
        ClientSize = new Size(520, 96 + 40 + modulos.Count * AltoBoton + 70 + 28);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        // Orden de Add: el cuerpo (Fill) antes que pie y encabezado
        Controls.Add(CrearCuerpo(modulos));
        Controls.Add(CrearPie());
        Controls.Add(CrearEncabezado());

        ResumeLayout(false);
        PerformLayout();
    }

    private static Control CrearEncabezado()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Tema.Encabezado, Padding = new Padding(28, 16, 28, 12) };
        var usuario = new Label
        {
            Text = $"{Sesion.Nombre}  ·  {Sesion.Rol}",
            Dock = DockStyle.Top,
            Height = 24,
            ForeColor = Tema.LateralTexto,
            Font = Tema.Pequena
        };
        var titulo = new Label
        {
            Text = "Sistema de Gestión Comercial",
            Dock = DockStyle.Top,
            Height = 42,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 18F)
        };
        panel.Controls.Add(usuario);
        panel.Controls.Add(titulo);
        return panel;
    }

    private Control CrearCuerpo(IReadOnlyList<ModuloInfo> modulos)
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(40, 24, 40, 12),
            ColumnCount = 1,
            RowCount = modulos.Count + 2,
            BackColor = Tema.Fondo
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        for (var i = 0; i < modulos.Count; i++)
        {
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, AltoBoton));
            tabla.Controls.Add(CrearBotonModulo(modulos[i]), 0, i);
        }

        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // espacio
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));   // cerrar sesión

        var cerrarSesion = new LinkLabel
        {
            Text = "←  Cerrar sesión",
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            LinkColor = Tema.Primario,
            ActiveLinkColor = Tema.Primario,
            LinkBehavior = LinkBehavior.HoverUnderline,
            Font = Tema.Normal
        };
        cerrarSesion.LinkClicked += (_, _) => CerrarSesion();
        tabla.Controls.Add(cerrarSesion, 0, modulos.Count + 1);

        return tabla;
    }

    private Button CrearBotonModulo(ModuloInfo modulo)
    {
        var boton = new Button
        {
            Text = modulo.Titulo.ToUpperInvariant(),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 12),
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.Texto,
            Font = Tema.Subtitulo,
            Cursor = Cursors.Hand
        };
        boton.FlatAppearance.BorderColor = Tema.Borde;
        boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 240, 250);
        boton.Click += (_, _) => AbrirModulo(modulo);
        return boton;
    }

    private static Control CrearPie()
    {
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = Tema.Encabezado, Padding = new Padding(12, 0, 12, 0) };
        var izquierda = new Label
        {
            Text = $"SGC v{AppConfig.Version} | {AppConfig.Actual.Entorno}",
            Dock = DockStyle.Left, Width = 240, ForeColor = Tema.LateralTexto, Font = Tema.Pequena, TextAlign = ContentAlignment.MiddleLeft
        };
        var indicador = new IndicadorApi { Dock = DockStyle.Right, Width = 200, TextAlign = ContentAlignment.MiddleRight };
        panel.Controls.Add(izquierda);
        panel.Controls.Add(indicador);
        return panel;
    }

    private void AbrirModulo(ModuloInfo modulo)
    {
        // Etapa 04: vista previa con datos reales. En la Etapa 05, la pantalla real del módulo
        var contenido = new UcVistaPrevia(modulo);
        using var ventana = new FrmModulo(modulo.Titulo, contenido);
        ventana.ShowDialog(this);
    }

    private void CerrarSesion()
    {
        var respuesta = MessageBox.Show($"¿Cerrar la sesión de {Sesion.Nombre}?", "Cerrar sesión",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
        {
            CerroSesion = true;
            Close();
        }
    }
}
