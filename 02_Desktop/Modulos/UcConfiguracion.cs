using SGC.Desktop.Config;
using SGC.Desktop.Services;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Modulos;

/// <summary>Configuración (solo jefe de local): dirección de la API y prueba de conexión.</summary>
public sealed class UcConfiguracion : UserControl
{
    private readonly Label lblResultado = new();
    private readonly Button btnProbar = new();

    public UcConfiguracion()
    {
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
            RowCount = 4,
            BackColor = Tema.Fondo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        raiz.Controls.Add(new Label { Text = "Configuración", Dock = DockStyle.Fill, Font = Tema.Titulo, ForeColor = Tema.Texto }, 0, 0);
        raiz.Controls.Add(new Label { Text = "Conexión con la API", Dock = DockStyle.Fill, ForeColor = Tema.TextoSuave }, 0, 1);

        var tarjeta = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Tarjeta, Padding = new Padding(18, 14, 18, 14), Margin = new Padding(0, 6, 0, 0) };
        Tema.AplicarBorde(tarjeta);

        lblResultado.Dock = DockStyle.Top;
        lblResultado.Height = 50;
        lblResultado.ForeColor = Tema.TextoSuave;
        lblResultado.Text = "Presiona \"Probar conexión\" para comprobar la API y MySQL.";

        var panelBoton = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 6, 0, 6) };
        btnProbar.Text = "Probar conexión";
        btnProbar.Dock = DockStyle.Left;
        btnProbar.Width = 180;
        btnProbar.FlatStyle = FlatStyle.Flat;
        btnProbar.FlatAppearance.BorderSize = 0;
        btnProbar.BackColor = Tema.Primario;
        btnProbar.ForeColor = Color.White;
        btnProbar.Font = Tema.Subtitulo;
        btnProbar.Cursor = Cursors.Hand;
        btnProbar.Click += async (_, _) => await ProbarAsync();
        panelBoton.Controls.Add(btnProbar);

        var ayuda = new Label
        {
            Text = "Se cambia en appsettings.json, junto a GestionComercial.exe (sin recompilar).",
            Dock = DockStyle.Top, Height = 26, ForeColor = Tema.TextoSuave
        };
        var direccion = new Label
        {
            Text = $"Dirección de la API:  {AppConfig.Actual.ApiBaseUrl}",
            Dock = DockStyle.Top, Height = 30, Font = Tema.Subtitulo, ForeColor = Tema.Texto
        };

        // Orden de Add: el último agregado queda más arriba
        tarjeta.Controls.Add(lblResultado);
        tarjeta.Controls.Add(panelBoton);
        tarjeta.Controls.Add(ayuda);
        tarjeta.Controls.Add(direccion);
        raiz.Controls.Add(tarjeta, 0, 2);

        Controls.Add(raiz);
        ResumeLayout(false);
    }

    private async Task ProbarAsync()
    {
        btnProbar.Enabled = false;
        lblResultado.ForeColor = Tema.TextoSuave;
        lblResultado.Text = "Probando...";

        try
        {
            var salud = await ApiClient.Instancia.SaludAsync();
            if (IsDisposed) return;
            lblResultado.ForeColor = Color.FromArgb(21, 128, 61);
            lblResultado.Text = $"✓ Conectado. Base de datos: {salud.BaseDatos} · MySQL {salud.Mysql}";
        }
        catch (ApiException ex)
        {
            if (IsDisposed) return;
            lblResultado.ForeColor = Color.FromArgb(185, 28, 28);
            lblResultado.Text = "✗ " + ex.Message;
        }
        finally
        {
            if (!IsDisposed) btnProbar.Enabled = true;
        }
    }
}
