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
        CrearMenuInventario();
        CrearMenuOrdenes();
        CrearIndicadorAlertas();

        temporizadorAlertas = new System.Windows.Forms.Timer
        {
            Interval = 60000
        };
        temporizadorAlertas.Tick += temporizadorAlertas_Tick;

        Load -= FrmMenuPrincipal_Load;
        Load += FrmMenuPrincipal_Load;

        FormClosed -= FrmMenuPrincipal_FormClosed;
        FormClosed += FrmMenuPrincipal_FormClosed;

        mnuBitacora.Click -= mnuBitacora_Click;
        mnuBitacora.Click += mnuBitacora_Click;

        mnuReportes.Click -= mnuReportes_Click;
        mnuReportes.Click += mnuReportes_Click;

        mnuCerrarSesion.Click -= mnuCerrarSesion_Click;
        mnuCerrarSesion.Click += mnuCerrarSesion_Click;

        mnuSalir.Click -= mnuSalir_Click;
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

    // Menú de E3: inventario de repuestos y alertas
    private readonly ToolStripMenuItem mnuInventario = new("Inventario");
    private readonly ToolStripMenuItem mnuRepuestos = new("Repuestos");
    private readonly ToolStripMenuItem mnuAlertas = new("Alertas");
    private readonly ToolStripStatusLabel tslAlertas = new() { IsLink = true, Visible = false };
    private readonly ConsumidorApi apiAlertas = new();
    private readonly HashSet<int> alertasAvisadas = new();
    private bool consultandoAlertas;

    private void CrearMenuInventario()
    {
        mnuInventario.Font = mnuReportes.Font;
        mnuInventario.ForeColor = mnuReportes.ForeColor;
        mnuInventario.DropDownItems.AddRange(new ToolStripItem[] { mnuRepuestos, mnuAlertas });
        menuPrincipal.Items.Insert(menuPrincipal.Items.IndexOf(mnuRecepcion) + 1, mnuInventario);

        mnuRepuestos.Click += (_, _) => Abrir(new FrmRepuestos());
        mnuAlertas.Click += async (_, _) => await AbrirAlertas();
    }

    private void CrearIndicadorAlertas()
    {
        tslAlertas.Font = tslUsuario.Font;
        tslAlertas.Margin = new Padding(20, 3, 0, 2);
        tslAlertas.Click += async (_, _) => await AbrirAlertas();
        statusPrincipal.Items.Add(tslAlertas);
    }

    private async Task AbrirAlertas()
    {
        Abrir(new FrmAlertas());
        await ConsultarAlertas(avisar: false); // refresca el contador al cerrar
    }

    // Notificación automática: consulta GET /api/alertas (el motor genera las de stock bajo y
    // mantenimiento próximo) y avisa solo de las alertas nuevas que aún no se habían mostrado.
    private async Task ConsultarAlertas(bool avisar)
    {
        if (consultandoAlertas || !SesionUsuario.EstaAutenticado || !SesionUsuario.TienePermiso("alertas.ver"))
            return;

        consultandoAlertas = true;
        try
        {
            var alertas = await apiAlertas.Obtener<List<AutoTaller.Entidades.Alertas.Alerta>>("alertas") ?? [];

            tslAlertas.Visible = true;
            tslAlertas.Text = alertas.Count == 0 ? "Sin alertas" : $"⚠ {alertas.Count} alerta(s) sin leer";
            tslAlertas.LinkColor = alertas.Count == 0 ? Color.LightGreen : Color.Orange;

            var nuevas = alertas.Where(a => alertasAvisadas.Add(a.Id)).ToList();
            if (avisar && nuevas.Count > 0)
            {
                string lista = string.Join(Environment.NewLine, nuevas.Take(5).Select(a => $"• {a.Mensaje}"));
                if (nuevas.Count > 5)
                    lista += $"{Environment.NewLine}... y {nuevas.Count - 5} más.";

                if (MessageBox.Show(this,
                        $"Hay {nuevas.Count} alerta(s) nueva(s):{Environment.NewLine}{Environment.NewLine}{lista}" +
                        $"{Environment.NewLine}{Environment.NewLine}¿Deseas verlas ahora?",
                        "AutoTaller Pro - Alertas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Abrir(new FrmAlertas());
                }
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Si la API no responde no se interrumpe al usuario; se reintenta en el siguiente minuto
            tslAlertas.Visible = true;
            tslAlertas.Text = "Alertas: sin conexión";
            tslAlertas.LinkColor = Color.LightGray;
        }
        finally
        {
            consultandoAlertas = false;
        }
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
            _ = ConsultarAlertas(avisar: true);
        }
    }

    private void FrmMenuPrincipal_FormClosed(object? sender, FormClosedEventArgs e)
    {
        temporizadorAlertas.Stop();
        temporizadorAlertas.Dispose();
    }

    private async void temporizadorAlertas_Tick(object? sender, EventArgs e)
    {
        // E3: consulta periódica de alertas vía ConsumidorApi
        await ConsultarAlertas(avisar: true);
    }

    private void AplicarPermisosPorRol()
    {
        if (!SesionUsuario.EstaAutenticado || SesionUsuario.Actual is null)
        {
            tslUsuario.Text = "Usuario: sin sesión";
            mnuBitacora.Visible = false;
            mnuReportes.Visible = false;
            mnuInventario.Visible = false;
            tslAlertas.Visible = false;
            return;
        }

        var usuario = SesionUsuario.Actual;
        mnuClientes.Visible = SesionUsuario.TienePermiso("clientes.ver");
        mnuVehiculos.Visible = SesionUsuario.TienePermiso("vehiculos.ver");
        mnuServicios.Visible = SesionUsuario.TienePermiso("servicios.ver");
        mnuOrdenes.Visible = SesionUsuario.TienePermiso("ordenes.ver");
        bool verRepuestos = SesionUsuario.TienePermiso("repuestos.ver");
        bool verAlertas = SesionUsuario.TienePermiso("alertas.ver");
        mnuRepuestos.Visible = verRepuestos;
        mnuAlertas.Visible = verAlertas;
        mnuInventario.Visible = verRepuestos || verAlertas;
        tslAlertas.Visible = verAlertas;
        alertasAvisadas.Clear();
        tslUsuario.Text = $"Usuario: {usuario.NombreCompleto} ({usuario.UsuarioLogin}) | Rol: {usuario.RolCodigo}";
        mnuBitacora.Visible = SesionUsuario.TienePermiso("bitacora.ver");
        mnuReportes.Visible = PermisosReportes.Any(SesionUsuario.TienePermiso);
    }

    private void mnuBitacora_Click(object? sender, EventArgs e)
    {
        if (!SesionUsuario.TienePermiso("bitacora.ver"))
        {
            Validador.MostrarError("Tu rol actual no tiene permiso para ver la bitácora.", "Acceso denegado");
            return;
        }

        Abrir(new FrmBitacora());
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
            {
                temporizadorAlertas.Start();
                _ = ConsultarAlertas(avisar: true);
            }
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
