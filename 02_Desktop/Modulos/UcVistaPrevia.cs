using System.Globalization;
using SGC.Desktop.Config;
using SGC.Desktop.Services;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Modulos;

/// <summary>
/// Pantalla temporal de cada módulo (Etapa 04): muestra en solo lectura los
/// datos reales que entrega la API. En la Etapa 05 se reemplaza por la
/// pantalla diseñada para ese módulo.
/// </summary>
public sealed class UcVistaPrevia : UserControl
{
    private static readonly CultureInfo Chile = new("es-CL");

    private readonly ModuloInfo modulo;
    private readonly DataGridView grilla = new();
    private readonly Label lblEstado = new();
    private readonly Button btnActualizar = new();

    public UcVistaPrevia(ModuloInfo modulo)
    {
        this.modulo = modulo;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 20, 24, 16),
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Tema.Fondo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));   // título
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));   // descripción
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));   // aviso + actualizar
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // grilla
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));   // estado

        raiz.Controls.Add(new Label { Text = modulo.Titulo, Dock = DockStyle.Fill, Font = Tema.Titulo, ForeColor = Tema.Texto }, 0, 0);
        raiz.Controls.Add(new Label { Text = modulo.Descripcion, Dock = DockStyle.Fill, ForeColor = Tema.TextoSuave }, 0, 1);
        raiz.Controls.Add(CrearAviso(), 0, 2);

        ConfigurarGrilla();
        raiz.Controls.Add(grilla, 0, 3);

        lblEstado.Dock = DockStyle.Fill;
        lblEstado.ForeColor = Tema.TextoSuave;
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        raiz.Controls.Add(lblEstado, 0, 4);

        Controls.Add(raiz);
        ResumeLayout(false);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await CargarAsync();
    }

    private Control CrearAviso()
    {
        var aviso = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 4, 0, 8), BackColor = Color.FromArgb(232, 240, 250) };
        aviso.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        aviso.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));

        aviso.Controls.Add(new Label
        {
            Text = "Pantalla en construcción (Etapa 05). Vista previa de solo lectura con los datos actuales de la API.",
            Dock = DockStyle.Fill,
            ForeColor = Tema.Primario,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        }, 0, 0);

        btnActualizar.Text = "Actualizar";
        btnActualizar.Dock = DockStyle.Fill;
        btnActualizar.Margin = new Padding(6);
        btnActualizar.FlatStyle = FlatStyle.Flat;
        btnActualizar.FlatAppearance.BorderSize = 0;
        btnActualizar.BackColor = Tema.Primario;
        btnActualizar.ForeColor = Color.White;
        btnActualizar.Cursor = Cursors.Hand;
        btnActualizar.Click += async (_, _) => await CargarAsync();
        aviso.Controls.Add(btnActualizar, 1, 0);

        return aviso;
    }

    private void ConfigurarGrilla()
    {
        grilla.Dock = DockStyle.Fill;
        grilla.ReadOnly = true;
        grilla.AutoGenerateColumns = false;
        grilla.AllowUserToAddRows = false;
        grilla.AllowUserToDeleteRows = false;
        grilla.AllowUserToResizeRows = false;
        grilla.RowHeadersVisible = false;
        grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grilla.MultiSelect = false;
        grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grilla.BackgroundColor = Tema.Tarjeta;
        grilla.BorderStyle = BorderStyle.FixedSingle;
        grilla.GridColor = Tema.Borde;
        grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grilla.EnableHeadersVisualStyles = false;
        grilla.ColumnHeadersHeight = 36;
        grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grilla.ColumnHeadersDefaultCellStyle.BackColor = Tema.Encabezado;
        grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.Encabezado;
        grilla.ColumnHeadersDefaultCellStyle.Font = Tema.Seccion;
        grilla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 250);
        grilla.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        grilla.DefaultCellStyle.ForeColor = Tema.Texto;
        grilla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grilla.RowTemplate.Height = 32;

        switch (modulo.Clave)
        {
            case "proveedores":
                Columna("RutCompleto", "RUT", 12);
                Columna("ProRazSoc", "Razón social", 24);
                Columna("ProCiu", "Ciudad", 12);
                Columna("ProCondComp", "Condición de compra", 14);
                Columna("ProNomCont1", "Contacto", 14);
                Columna("ProTelCont1", "Teléfono", 12);
                Columna("ProMailCont1", "Correo", 18);
                break;

            case "cartola":
                Columna("CprNumRut", "RUT", 10, "N0");
                Columna("ProRazSoc", "Proveedor", 22);
                Columna("CprCodArt", "Código", 10);
                Columna("CprValCom", "Valor compra", 12, "$#,##0");
                Columna("CprValVta", "Valor venta", 12, "$#,##0");
                Columna("CprUtil", "Utilidad", 12, "$#,##0");
                Columna("CprPedMax", "Pedido máx.", 10, "N0");
                break;

            case "inventario":
                Columna("InvCodArt", "Código", 10);
                Columna("InvDesCor", "Descripción", 18);
                Columna("ProRazSoc", "Proveedor", 20);
                Columna("InvStock", "Stock", 8, "N0");
                Columna("InvStockMin", "Stock mín.", 8, "N0");
                Columna("InvEmb", "Embalaje", 10);
                Columna("InvValVta", "Valor venta", 10, "$#,##0");
                Columna("StockCritico", "Crítico", 8);
                grilla.CellFormatting += MarcarCriticos;
                break;
        }
    }

    private void Columna(string propiedad, string encabezado, float peso, string? formato = null)
    {
        DataGridViewColumn columna = propiedad == "StockCritico"
            ? new DataGridViewCheckBoxColumn()
            : new DataGridViewTextBoxColumn();

        columna.DataPropertyName = propiedad;
        columna.HeaderText = encabezado;
        columna.FillWeight = peso;
        columna.SortMode = DataGridViewColumnSortMode.NotSortable;
        if (formato is not null)
        {
            columna.DefaultCellStyle.Format = formato;
            columna.DefaultCellStyle.FormatProvider = Chile;
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        grilla.Columns.Add(columna);
    }

    /// <summary>Pinta en rojo las filas con stock crítico.</summary>
    private void MarcarCriticos(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && grilla.Rows[e.RowIndex].DataBoundItem is Models.Articulo { StockCritico: true })
        {
            e.CellStyle!.ForeColor = Color.FromArgb(185, 28, 28);
        }
    }

    private async Task CargarAsync()
    {
        btnActualizar.Enabled = false;
        lblEstado.ForeColor = Tema.TextoSuave;
        lblEstado.Text = "Cargando datos desde la API...";

        try
        {
            object datos;
            int cantidad;
            switch (modulo.Clave)
            {
                case "proveedores":
                    var proveedores = await ApiClient.Instancia.ProveedoresAsync();
                    (datos, cantidad) = (proveedores, proveedores.Count);
                    break;
                case "cartola":
                    var cartola = await ApiClient.Instancia.CartolaAsync();
                    (datos, cantidad) = (cartola, cartola.Count);
                    break;
                default:
                    var articulos = await ApiClient.Instancia.ArticulosAsync();
                    (datos, cantidad) = (articulos, articulos.Count);
                    break;
            }

            if (IsDisposed)
            {
                return;
            }

            grilla.DataSource = datos;
            lblEstado.Text = cantidad == 0
                ? "No hay registros. Puedes cargar datos demo con 01_Database\\09_datos_demo.sql"
                : $"{cantidad} registro(s) · actualizado {DateTime.Now:HH:mm:ss}";
        }
        catch (ApiException ex)
        {
            if (IsDisposed)
            {
                return;
            }

            grilla.DataSource = null;
            lblEstado.ForeColor = Color.FromArgb(185, 28, 28);
            lblEstado.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed)
            {
                btnActualizar.Enabled = true;
            }
        }
    }
}
