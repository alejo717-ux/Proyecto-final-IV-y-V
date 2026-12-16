using AutoTaller.Desktop.Infraestructura;

namespace AutoTaller.Desktop.Formularios;

public partial class FrmMenuPrincipal : Form
{
    private readonly System.Windows.Forms.Timer temporizadorAlertas;

    private static readonly string[] PermisosReportes =
    [
        "reportes.auditoria",
        "reportes.clientes",
        "reportes.inventario",
        "reportes.ordenes",
        "reportes.ingresos"
    ];

    public FrmMenuPrincipal()
    {
        InitializeComponent();
        CrearMenuRecepcion();
        CrearMenuOrdenes();
        temporizadorAlertas = new System.Windows.Forms.Timer
        {
            Interval = 60000
        };
        temporizadorAlertas.Tick += temporizadorAlertas_Tick;

        Load += FrmMenuPrincipal_Load;
        FormClosed += FrmMenuPrincipal_FormClosed;
        mnuBitacora.Click += mnuBitacora_Click;
        mnuReportes.Click += mnuReportes_Click;
        mnuCerrarSesion.Click += mnuCerrarSesion_Click;
        mnuSalir.Click += mnuSalir_Click;
    }

    // Menú de E2: clientes, vehículos y servicios
    private readonly ToolStripMenuItem mnuRecepcion = new("Recepción");
    private readonly ToolStripMenuItem mnuClientes = new("Clientes");
    private readonly ToolStripMenuItem mnuVehiculos = new("Vehículos");
    private readonly ToolStripMenuItem mnuServicios = new("Servicios");

    private void CrearMenuRecepcion()
    {
        mnuRecepcion.Font = mnuReportes.Font;
        mnuRecepcion.ForeColor = mnuReportes.ForeColor;
        mnuRecepcion.DropDownItems.AddRange(new ToolStripItem[] { mnuClientes, mnuVehiculos, mnuServicios });
        menuPrincipal.Items.Insert(1, mnuRecepcion);

        mnuClientes.Click += (_, _) => Abrir(new FrmClientes());
        mnuVehiculos.Click += (_, _) => Abrir(new FrmVehiculos());
        mnuServicios.Click += (_, _) => Abrir(new FrmServicios());
    }

    private void Abrir(Form formulario)
    {
        using (formulario)
            formulario.ShowDialog(this);
    }

    // Menú de E4: órdenes de trabajo
    private readonly ToolStripMenuItem mnuOrdenes = new("Órdenes");

    private void CrearMenuOrdenes()
    {
        mnuOrdenes.Font = mnuReportes.Font;
        mnuOrdenes.ForeColor = mnuReportes.ForeColor;
        menuPrincipal.Items.Insert(Math.Min(2, menuPrincipal.Items.Count), mnuOrdenes);

        mnuOrdenes.Click += (_, _) => Abrir(new FrmOrdenes());
    }

    private void FrmMenuPrincipal_Load(object? sender, EventArgs e)
    {
        AplicarPermisosPorRol();
        if (SesionUsuario.EstaAutenticado && SesionUsuario.TienePermiso("alertas.ver"))
        {
            temporizadorAlertas.Start();
        }
    }

    private void FrmMenuPrincipal_FormClosed(object? sender, FormClosedEventArgs e)
    {
        temporizadorAlertas.Stop();
        temporizadorAlertas.Dispose();
    }

    private void temporizadorAlertas_Tick(object? sender, EventArgs e)
    {
        // En E3 se conecta aquí el contador/consulta periódica a alertas vía ConsumidorApi
    }

    private void AplicarPermisosPorRol()
    {
        if (!SesionUsuario.EstaAutenticado || SesionUsuario.Actual is null)
        {
            tslUsuario.Text = "Usuario: sin sesión";
            mnuBitacora.Visible = false;
            mnuReportes.Visible = false;
            return;
        }

        var usuario = SesionUsuario.Actual;
        mnuClientes.Visible = SesionUsuario.TienePermiso("clientes.ver");
        mnuVehiculos.Visible = SesionUsuario.TienePermiso("vehiculos.ver");
        mnuServicios.Visible = SesionUsuario.TienePermiso("servicios.ver");
        mnuOrdenes.Visible = SesionUsuario.TienePermiso("ordenes.ver");
        tslUsuario.Text = $"Usuario: {usuario.NombreCompleto} ({usuario.UsuarioLogin}) | Rol: {usuario.RolCodigo}";
        mnuBitacora.Visible = SesionUsuario.TienePermiso("bitacora.ver");
        mnuReportes.Visible = PermisosReportes.Any(SesionUsuario.TienePermiso);
    }

    private void mnuBitacora_Click(object? sender, EventArgs e)
    {
        Validador.MostrarInfo(
            "La consulta detallada de auditoría está disponible en la sección Bitácora de reportes-alertas.html.",
            "Bitácora");
    }

    private void mnuReportes_Click(object? sender, EventArgs e)
    {
        using var frmReportes = new FrmReportes();
        frmReportes.ShowDialog(this);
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

        temporizadorAlertas.Stop();
        SesionUsuario.CerrarSesion();
        Hide();

        using var frmLogin = new FrmLogin();
        if (frmLogin.ShowDialog() == DialogResult.OK)
        {
            AplicarPermisosPorRol();
            if (SesionUsuario.TienePermiso("alertas.ver"))
                temporizadorAlertas.Start();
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
