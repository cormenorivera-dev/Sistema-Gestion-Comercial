using SGC.Desktop.Config;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Forms;

/// <summary>
/// Inicio de sesión. En la Etapa 02 es de demostración: se elige un empleado
/// de una lista fija y se muestra su rol. En la Etapa 07 se reemplaza por
/// usuario + contraseña validados contra MySQL.
/// </summary>
public sealed class FrmLogin : Form
{
    private sealed record EmpleadoDemo(string Nombre, string Rol)
    {
        public override string ToString() => $"{Nombre} — {Rol}";
    }

    private readonly ComboBox cboEmpleado = new();
    private readonly Label lblRol = new();
    private readonly Button btnIngresar = new();

    public FrmLogin()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = "SGC — Sistema de Gestión Comercial";
        ClientSize = new Size(520, 380);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Fondo;
        Font = Tema.Normal;

        // Orden de Add: el último agregado se acomoda primero (arriba/abajo),
        // por eso el cuerpo (Fill) se agrega antes que encabezado y pie.
        Controls.Add(CrearCuerpo());
        Controls.Add(CrearPie());
        Controls.Add(CrearEncabezado());

        AcceptButton = btnIngresar;
        ResumeLayout(false);
        PerformLayout();
    }

    private Control CrearEncabezado()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Tema.Encabezado, Padding = new Padding(24, 14, 24, 10) };

        var subtitulo = new Label
        {
            Text = "Inicio de sesión de empleados",
            Dock = DockStyle.Top,
            Height = 22,
            ForeColor = Tema.LateralTexto,
            Font = Tema.Pequena
        };
        var titulo = new Label
        {
            Text = "Bienvenido al SGC",
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = Color.White,
            Font = Tema.Titulo
        };

        panel.Controls.Add(subtitulo);
        panel.Controls.Add(titulo);
        return panel;
    }

    private Control CrearCuerpo()
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 18, 24, 18),
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Tema.Fondo
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));   // etiqueta empleado
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));   // combo
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));   // etiqueta rol
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));   // rol
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // espacio
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // botón

        var lblEmpleado = new Label { Text = "Seleccionar empleado", Dock = DockStyle.Fill, ForeColor = Tema.Texto, TextAlign = ContentAlignment.BottomLeft };

        cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleado.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboEmpleado.Items.AddRange(new object[]
        {
            new EmpleadoDemo("Carlos Muñoz", Permisos.JefeLocal),
            new EmpleadoDemo("Usuario Demo", Permisos.Vendedor),
            new EmpleadoDemo("Usuario Bodega", Permisos.Bodeguero)
        });
        cboEmpleado.SelectedIndexChanged += (_, _) => ActualizarRol();

        var lblTituloRol = new Label { Text = "Rol asignado", Dock = DockStyle.Fill, ForeColor = Tema.Texto, TextAlign = ContentAlignment.BottomLeft };

        lblRol.Dock = DockStyle.Fill;
        lblRol.BackColor = Color.FromArgb(232, 240, 250);
        lblRol.ForeColor = Tema.Primario;
        lblRol.Font = Tema.Subtitulo;
        lblRol.TextAlign = ContentAlignment.MiddleLeft;
        lblRol.Padding = new Padding(10, 0, 0, 0);
        lblRol.Margin = new Padding(3, 3, 3, 3);

        btnIngresar.Text = "Iniciar sesión";
        btnIngresar.Dock = DockStyle.Fill;
        btnIngresar.FlatStyle = FlatStyle.Flat;
        btnIngresar.FlatAppearance.BorderSize = 0;
        btnIngresar.BackColor = Color.FromArgb(17, 24, 39);
        btnIngresar.ForeColor = Color.White;
        btnIngresar.Font = Tema.Subtitulo;
        btnIngresar.Cursor = Cursors.Hand;
        btnIngresar.Click += (_, _) => Ingresar();

        tabla.Controls.Add(lblEmpleado, 0, 0);
        tabla.Controls.Add(cboEmpleado, 0, 1);
        tabla.Controls.Add(lblTituloRol, 0, 2);
        tabla.Controls.Add(lblRol, 0, 3);
        tabla.Controls.Add(btnIngresar, 0, 5);

        cboEmpleado.SelectedIndex = 0;
        return tabla;
    }

    private Control CrearPie()
    {
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = Tema.Encabezado, Padding = new Padding(12, 0, 12, 0) };
        var izquierda = new Label { Text = $"SGC v{AppConfig.Version}", Dock = DockStyle.Left, Width = 200, ForeColor = Tema.LateralTexto, Font = Tema.Pequena, TextAlign = ContentAlignment.MiddleLeft };
        var derecha = new Label { Text = "Modo de pruebas", Dock = DockStyle.Right, Width = 200, ForeColor = Tema.LateralTexto, Font = Tema.Pequena, TextAlign = ContentAlignment.MiddleRight };
        panel.Controls.Add(izquierda);
        panel.Controls.Add(derecha);
        return panel;
    }

    private void ActualizarRol()
    {
        lblRol.Text = cboEmpleado.SelectedItem is EmpleadoDemo e ? e.Rol : string.Empty;
    }

    private void Ingresar()
    {
        if (cboEmpleado.SelectedItem is not EmpleadoDemo empleado)
        {
            MessageBox.Show("Selecciona un empleado.", "SGC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Sesion.Iniciar(empleado.Nombre, empleado.Rol);
        DialogResult = DialogResult.OK;
        Close();
    }
}
