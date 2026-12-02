using AutoTaller.Desktop.Infraestructura;

namespace AutoTaller.Desktop.Formularios;

public partial class FrmMenuPrincipal : Form
{
    public FrmMenuPrincipal()
    {
        InitializeComponent();
        Load += FrmMenuPrincipal_Load;
        mnuBitacora.Click += mnuBitacora_Click;
        mnuCerrarSesion.Click += mnuCerrarSesion_Click;
        mnuSalir.Click += mnuSalir_Click;
    }

    private void FrmMenuPrincipal_Load(object? sender, EventArgs e)
    {
        AplicarPermisosPorRol();
    }

    private void AplicarPermisosPorRol()
    {
        if (!SesionUsuario.EstaAutenticado || SesionUsuario.Actual is null)
        {
            tslUsuario.Text = "Usuario: sin sesión";
            mnuBitacora.Visible = false;
            return;
        }

        var usuario = SesionUsuario.Actual;
        tslUsuario.Text = $"Usuario: {usuario.NombreCompleto} ({usuario.UsuarioLogin}) | Rol: {usuario.RolCodigo}";
        mnuBitacora.Visible = SesionUsuario.TienePermiso("bitacora.ver");
    }

    private void mnuBitacora_Click(object? sender, EventArgs e)
    {
        Validador.MostrarInfo(
            "La consulta detallada de auditoría está disponible en la sección Bitácora de reportes-alertas.html.",
            "Bitácora");
    }

    private void mnuCerrarSesion_Click(object? sender, EventArgs e)
    {
        DialogResult respuesta = MessageBox.Show(
            "¿Deseas cerrar la sesión actual?",
            "Cerrar sesión",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (respuesta != DialogResult.Yes)
            return;

        SesionUsuario.CerrarSesion();
        Hide();

        using var frmLogin = new FrmLogin();
        if (frmLogin.ShowDialog() == DialogResult.OK)
        {
            AplicarPermisosPorRol();
            Show();
        }
        else
        {
            Application.Exit();
        }
    }

    private void mnuSalir_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }
}
