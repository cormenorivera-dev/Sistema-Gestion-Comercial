using SGC.Desktop.Theme;

namespace SGC.Desktop.Modulos;

/// <summary>
/// Pantalla temporal para los módulos que aún no se construyen.
/// Cada una se reemplaza por su pantalla real a partir de tu dibujo.
/// </summary>
public sealed class UcEnConstruccion : UserControl
{
    public UcEnConstruccion(string titulo, string descripcion, string etapa)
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
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        raiz.Controls.Add(new Label { Text = titulo, Dock = DockStyle.Fill, Font = Tema.Titulo, ForeColor = Tema.Texto }, 0, 0);
        raiz.Controls.Add(new Label { Text = descripcion, Dock = DockStyle.Fill, ForeColor = Tema.TextoSuave }, 0, 1);

        var tarjeta = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Tarjeta, Padding = new Padding(18, 14, 18, 14), Margin = new Padding(0, 6, 0, 0) };
        Tema.AplicarBorde(tarjeta);
        var mensaje = new Label
        {
            Text = "Este módulo está en construcción.",
            Dock = DockStyle.Top,
            Height = 30,
            Font = Tema.Subtitulo,
            ForeColor = Tema.Texto
        };
        var detalle = new Label
        {
            Text = $"Se desarrolla en: {etapa}",
            Dock = DockStyle.Top,
            Height = 26,
            ForeColor = Tema.TextoSuave
        };
        tarjeta.Controls.Add(detalle);
        tarjeta.Controls.Add(mensaje);
        raiz.Controls.Add(tarjeta, 0, 2);

        Controls.Add(raiz);
        ResumeLayout(false);
    }
}
