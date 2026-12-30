using SGC.Desktop.Services;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Modulos;

/// <summary>
/// Panel de control: 4 tarjetas de resumen y accesos rápidos.
/// Proveedores, Productos y Stock crítico vienen de la API (/resumen);
/// Ventas muestra "—" hasta que exista el módulo de ventas.
/// </summary>
public sealed class UcInicio : UserControl
{
    private readonly Action<string> navegar;
    private readonly Dictionary<string, Label> valores = new();
    private readonly Label lblAviso = new();

    public UcInicio(Action<string> navegar)
    {
        this.navegar = navegar;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 20, 24, 20),
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Tema.Fondo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));   // título
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));   // subtítulo
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));  // tarjetas
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));   // título accesos
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));  // accesos
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // espacio

        raiz.Controls.Add(new Label { Text = "Panel de control", Dock = DockStyle.Fill, Font = Tema.Titulo, ForeColor = Tema.Texto }, 0, 0);
        var filaSubtitulo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        filaSubtitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
        filaSubtitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filaSubtitulo.Controls.Add(new Label { Text = "Resumen general del sistema", Dock = DockStyle.Fill, ForeColor = Tema.TextoSuave }, 0, 0);
        lblAviso.Dock = DockStyle.Fill;
        lblAviso.ForeColor = Color.FromArgb(185, 28, 28);
        lblAviso.Font = Tema.Pequena;
        filaSubtitulo.Controls.Add(lblAviso, 1, 0);
        raiz.Controls.Add(filaSubtitulo, 0, 1);
        raiz.Controls.Add(CrearTarjetas(), 0, 2);
        raiz.Controls.Add(new Label { Text = "Accesos rápidos", Dock = DockStyle.Fill, Font = Tema.Subtitulo, ForeColor = Tema.Texto, TextAlign = ContentAlignment.BottomLeft }, 0, 3);
        raiz.Controls.Add(CrearAccesos(), 0, 4);

        Controls.Add(raiz);
        ResumeLayout(false);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await CargarResumenAsync();
    }

    private async Task CargarResumenAsync()
    {
        try
        {
            var resumen = await ApiClient.Instancia.ResumenAsync();
            if (IsDisposed) return;
            valores["Proveedores"].Text = resumen.Proveedores.ToString("N0");
            valores["Productos"].Text = resumen.Productos.ToString("N0");
            valores["Stock crítico"].Text = resumen.StockCritico.ToString("N0");
            valores["Stock crítico"].ForeColor = resumen.StockCritico > 0 ? Color.FromArgb(185, 28, 28) : Tema.Texto;
            lblAviso.Text = string.Empty;
        }
        catch (ApiException ex)
        {
            if (IsDisposed) return;
            lblAviso.Text = "Sin datos: " + ex.Message;
        }
    }

    private Control CrearTarjetas()
    {
        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0) };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        tabla.Controls.Add(CrearTarjeta("Proveedores"), 0, 0);
        tabla.Controls.Add(CrearTarjeta("Productos"), 1, 0);
        tabla.Controls.Add(CrearTarjeta("Stock crítico"), 0, 1);
        tabla.Controls.Add(CrearTarjeta("Ventas"), 1, 1);
        return tabla;
    }

    private Control CrearTarjeta(string titulo)
    {
        var tarjeta = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Tarjeta,
            Margin = new Padding(0, 0, 12, 12),
            Padding = new Padding(16, 12, 16, 12)
        };
        Tema.AplicarBorde(tarjeta);

        var valor = new Label { Text = "—", Dock = DockStyle.Top, Height = 46, Font = Tema.Numero, ForeColor = Tema.Texto };
        valores[titulo] = valor;
        var etiqueta = new Label { Text = titulo, Dock = DockStyle.Top, Height = 24, ForeColor = Tema.TextoSuave };

        tarjeta.Controls.Add(valor);
        tarjeta.Controls.Add(etiqueta);
        return tarjeta;
    }

    private Control CrearAccesos()
    {
        var lista = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0)
        };

        lista.Controls.Add(CrearAcceso("+   Nuevo proveedor", "proveedores"));
        lista.Controls.Add(CrearAcceso("+   Nuevo artículo", "cartola"));
        lista.Controls.Add(CrearAcceso("+   Consultar inventario", "inventario"));
        return lista;
    }

    private Button CrearAcceso(string texto, string destino)
    {
        var boton = new Button
        {
            Text = texto,
            Width = 420,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.Primario,
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 8)
        };
        boton.FlatAppearance.BorderColor = Tema.Borde;
        boton.Click += (_, _) => navegar(destino);
        return boton;
    }
}
