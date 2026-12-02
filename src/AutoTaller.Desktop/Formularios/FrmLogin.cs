using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Dtos;

namespace AutoTaller.Desktop.Formularios;

public partial class FrmLogin : Form
{
    private readonly ConsumidorApi api = new();
    private int intentosFallidos;
    private const int MaxIntentos = 3;

    public FrmLogin()
    {
        InitializeComponent();
        btnIngresar.Click += btnIngresar_Click;
        btnSalir.Click += btnSalir_Click;
    }

    private void btnSalir_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private async void btnIngresar_Click(object? sender, EventArgs e)
    {
        string usuario = txtUsuario.Text.Trim();
        string clave = txtClave.Text;

        if (!Validador.EsTextoRequerido(usuario, "Usuario o correo", out string msgUsuario))
        {
            Validador.MostrarError(msgUsuario);
            txtUsuario.Focus();
            return;
        }

        if (!Validador.EsTextoRequerido(clave, "Contraseña", out string msgClave))
        {
            Validador.MostrarError(msgClave);
            txtClave.Focus();
            return;
        }

        btnIngresar.Enabled = false;
        Cursor = Cursors.WaitCursor;

        try
        {
            var respuesta = await api.Enviar<LoginRequestDto, LoginResponseDto>(
                HttpMethod.Post,
                "auth/login",
                new LoginRequestDto(usuario, clave));

            if (respuesta is null || string.IsNullOrWhiteSpace(respuesta.Token))
            {
                Validador.MostrarError("No se recibió una sesión válida desde la API.");
                return;
            }

            SesionUsuario.IniciarSesion(respuesta);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (HttpRequestException ex)
        {
            intentosFallidos++;
            Validador.MostrarError(
                $"{ex.Message}\nIntento {intentosFallidos} de {MaxIntentos}.",
                "Acceso denegado");
            txtClave.Clear();
            txtClave.Focus();

            if (intentosFallidos >= MaxIntentos)
            {
                Validador.MostrarError("Se alcanzó el máximo de intentos permitidos.", "Seguridad");
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }
        catch (Exception ex)
        {
            Validador.MostrarError($"Error inesperado al conectar con la API:\n{ex.Message}", "Error");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnIngresar.Enabled = true;
        }
    }
}
