using SGC.Desktop.Config;
using SGC.Desktop.Modulos;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Forms;

/// <summary>
/// Ventana principal: encabezado, menú lateral, zona de contenido y barra de
/// estado. La usa el jefe de local; los demás roles usan FrmMenuEmpleado.
/// </summary>
public sealed class FrmPrincipal : Form, IVentanaSesion
{
    private readonly Panel pnlContenido = new();
    private readonly Dictionary<string, Button> botonesMenu = new();
    private readonly string rol = Sesion.Rol;
    private string moduloActual = string.Empty;

    /// <summary>true si se salió con "Cerrar sesión" (vuelve al login).</summary>
    public bool CerroSesion { get; private set; }

    public FrmPrincipal()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = $"SGC | Sistema de Gestión Comercial - {Sesion.Nombre}";
        ClientSize = new Size(1150, 720);
        MinimumSize = new Size(960, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        pnlContenido.Dock = DockStyle.Fill;
        pnlContenido.BackColor = Tema.Fondo;

        // Orden de Add: Fill primero; luego lateral, pie y encabezado.
        Controls.Add(pnlContenido);
        Controls.Add(CrearMenuLateral());
        Controls.Add(CrearBarraEstado());
        Controls.Add(CrearEncabezado());

        ResumeLayout(false);
        PerformLayout();

        Navegar("inicio");
    }

    // ------------------------------------------------------------------
    // Estructura de la ventana
    // ------------------------------------------------------------------

    private Control CrearEncabezado()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Tema.Encabezado, Padding = new Padding(18, 8, 18, 6) };
        var version = new Label { Text = $"Versión {AppConfig.Version}", Dock = DockStyle.Top, Height = 18, ForeColor = Tema.LateralTexto, Font = Tema.Pequena };
        var titulo = new Label { Text = "SGC | Sistema de Gestión Comercial", Dock = DockStyle.Top, Height = 26, ForeColor = Color.White, Font = Tema.Subtitulo };
        panel.Controls.Add(version);
        panel.Controls.Add(titulo);
        return panel;
    }

    private Control CrearBarraEstado()
    {
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = Tema.Encabezado, Padding = new Padding(12, 0, 12, 0) };
        var izquierda = new Label
        {
            Text = $"SGC v{AppConfig.Version} | {AppConfig.Actual.Entorno}",
            Dock = DockStyle.Left, Width = 300, ForeColor = Tema.LateralTexto, Font = Tema.Pequena, TextAlign = ContentAlignment.MiddleLeft
        };
        var derecha = new Label
        {
            Text = $"{Sesion.Nombre} ({rol})",
            Dock = DockStyle.Right, Width = 320, ForeColor = Tema.LateralTexto, Font = Tema.Pequena, TextAlign = ContentAlignment.MiddleRight
        };
        panel.Controls.Add(izquierda);
        panel.Controls.Add(derecha);
        return panel;
    }

    private Control CrearMenuLateral()
    {
        var esJefe = Permisos.EsJefe(rol);
        var lateral = new Panel { Dock = DockStyle.Left, Width = 236, BackColor = Tema.Lateral };

        var lista = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(10, 8, 10, 8),
            BackColor = Tema.Lateral
        };

        lista.Controls.Add(CrearTituloSeccion("GENERAL"));
        lista.Controls.Add(CrearBotonMenu("inicio", "Inicio"));

        // Maestros: el jefe ve todos; los demás roles, solo los permitidos
        lista.Controls.Add(CrearTituloSeccion(esJefe ? "MAESTROS" : "MIS MÓDULOS"));
        foreach (var modulo in Permisos.MaestrosPermitidos(rol))
        {
            lista.Controls.Add(CrearBotonMenu(modulo.Clave, modulo.Titulo));
        }

        if (esJefe)
        {
            lista.Controls.Add(CrearTituloSeccion("MÓDULOS FUTUROS"));
            foreach (var futuro in new[] { "Compras", "Ventas", "Clientes", "Bodega", "Informes" })
            {
                var boton = CrearBotonMenu(futuro.ToLowerInvariant(), futuro);
                boton.Enabled = false; // se habilitan cuando se construyan
                lista.Controls.Add(boton);
            }
        }

        // Pie del menú: "Cerrar sesión" sobre "Configuración" (solo jefe)
        var pieLateral = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = esJefe ? 92 : 48,
            Padding = new Padding(10, 4, 10, 6),
            BackColor = Tema.Lateral
        };

        var cerrarSesion = CrearBotonAccion("Cerrar sesión");
        cerrarSesion.Click += (_, _) => CerrarSesion();
        pieLateral.Controls.Add(cerrarSesion);

        if (esJefe)
        {
            var separador = new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = Tema.Lateral };
            var configuracion = CrearBotonMenu("configuracion", "Configuración");
            configuracion.Dock = DockStyle.Bottom;
            pieLateral.Controls.Add(separador);
            pieLateral.Controls.Add(configuracion); // último agregado = queda más abajo
        }

        lateral.Controls.Add(lista);
        lateral.Controls.Add(pieLateral);
        return lateral;
    }

    private static Label CrearTituloSeccion(string texto) => new()
    {
        Text = texto,
        Width = 214,
        Height = 30,
        ForeColor = Tema.LateralTitulo,
        Font = Tema.Seccion,
        TextAlign = ContentAlignment.BottomLeft,
        Margin = new Padding(0, 6, 0, 2)
    };

    private Button CrearBotonMenu(string clave, string texto)
    {
        var boton = CrearBotonAccion(texto);
        boton.Dock = DockStyle.None;
        boton.Width = 214;
        boton.Margin = new Padding(0, 1, 0, 1);
        boton.Tag = clave;
        boton.Click += (_, _) => Navegar(clave);

        botonesMenu[clave] = boton;
        return boton;
    }

    private static Button CrearBotonAccion(string texto)
    {
        var boton = new Button
        {
            Text = "   " + texto,
            Dock = DockStyle.Bottom,
            Height = 38,
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Lateral,
            ForeColor = Tema.LateralTexto,
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand
        };
        boton.FlatAppearance.BorderSize = 0;
        boton.FlatAppearance.MouseOverBackColor = Tema.LateralSeleccion;
        return boton;
    }

    // ------------------------------------------------------------------
    // Navegación entre módulos
    // ------------------------------------------------------------------

    public void Navegar(string clave)
    {
        if (clave == moduloActual)
        {
            return;
        }

        if (!Permisos.PuedeAcceder(rol, clave))
        {
            MessageBox.Show("No tienes permiso para acceder a este módulo.", "SGC",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Control modulo = clave switch
        {
            "inicio" => new UcInicio(Navegar),
            "proveedores" => CrearEnConstruccion(Permisos.Proveedores),
            "cartola" => CrearEnConstruccion(Permisos.Cartola),
            "inventario" => CrearEnConstruccion(Permisos.Articulos),
            "configuracion" => new UcEnConstruccion("Configuración", $"Dirección de la API: {AppConfig.Actual.ApiBaseUrl}", "Etapa 04 · Integración"),
            _ => new UcEnConstruccion("Módulo", "Módulo no disponible", "Pendiente")
        };

        // Reemplaza el módulo anterior y libera su memoria
        foreach (Control anterior in pnlContenido.Controls.Cast<Control>().ToList())
        {
            pnlContenido.Controls.Remove(anterior);
            anterior.Dispose();
        }

        modulo.Dock = DockStyle.Fill;
        pnlContenido.Controls.Add(modulo);
        moduloActual = clave;
        MarcarSeleccion(clave);
    }

    private static UcEnConstruccion CrearEnConstruccion(ModuloInfo info) =>
        new(info.Titulo, info.Descripcion, "Etapa 05 · Mantenedores");

    private void MarcarSeleccion(string clave)
    {
        foreach (var (k, boton) in botonesMenu)
        {
            var activo = k == clave;
            boton.BackColor = activo ? Tema.LateralSeleccion : Tema.Lateral;
            boton.ForeColor = activo ? Color.White : Tema.LateralTexto;
        }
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
