using SGC.Desktop.Services;
using SGC.Desktop.Theme;

namespace SGC.Desktop.Controles;

/// <summary>
/// Texto para la barra de estado que muestra si la API responde:
/// "● API conectada" (verde) o "● API sin conexión" (rojo).
/// Se revisa al abrir la ventana y luego cada 30 segundos.
/// </summary>
public sealed class IndicadorApi : Label
{
    private static readonly Color Verde = Color.FromArgb(74, 222, 128);
    private static readonly Color Rojo = Color.FromArgb(248, 113, 113);

    private readonly System.Windows.Forms.Timer temporizador = new() { Interval = 30_000 };
    private bool verificando;

    public IndicadorApi()
    {
        AutoSize = false;
        Font = Tema.Pequena;
        ForeColor = Tema.LateralTexto;
        Text = "● Verificando API...";
        temporizador.Tick += async (_, _) => await VerificarAsync();
    }

    protected override async void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        temporizador.Start();
        await VerificarAsync();
    }

    public async Task VerificarAsync()
    {
        if (verificando || IsDisposed)
        {
            return;
        }

        verificando = true;
        bool conectada;
        try
        {
            await ApiClient.Instancia.SaludAsync();
            conectada = true;
        }
        catch (Exception)
        {
            conectada = false;
        }
        finally
        {
            verificando = false;
        }

        if (IsDisposed)
        {
            return;
        }

        Text = conectada ? "● API conectada" : "● API sin conexión";
        ForeColor = conectada ? Verde : Rojo;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            temporizador.Dispose();
        }
        base.Dispose(disposing);
    }
}
