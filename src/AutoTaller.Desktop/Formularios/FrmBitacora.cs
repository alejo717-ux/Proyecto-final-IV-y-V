using System.Net;
using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Seguridad;

namespace AutoTaller.Desktop.Formularios;

public partial class FrmBitacora : Form
{
    private readonly ConsumidorApi api = new();

    private static readonly string[] AccionesDisponibles =
    [
        "TODAS",
        "LOGIN_OK",
        "LOGIN_FALLIDO",
        "CREAR",
        "ACTUALIZAR",
        "ELIMINAR",
        "CAMBIO_ESTADO",
        "EXPORTAR",
        "ERROR"
    ];

    public FrmBitacora()
    {
        InitializeComponent();

        cmbAccionFiltro.DataSource = AccionesDisponibles;
        cmbAccionFiltro.SelectedIndex = 0;

        Load -= FrmBitacora_Load;
        Load += FrmBitacora_Load;

        btnBuscar.Click -= btnBuscar_Click;
        btnBuscar.Click += btnBuscar_Click;

        btnLimpiar.Click -= btnLimpiar_Click;
        btnLimpiar.Click += btnLimpiar_Click;
    }

    private async void FrmBitacora_Load(object? sender, EventArgs e)
    {
        await CargarBitacora();
    }

    private async void btnBuscar_Click(object? sender, EventArgs e)
    {
        await CargarBitacora();
    }

    private async void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtUsuarioFiltro.Clear();
        cmbAccionFiltro.SelectedIndex = 0;
        nudTop.Value = 50;
        await CargarBitacora();
    }

    private async Task CargarBitacora()
    {
        if (!SesionUsuario.EstaAutenticado || !SesionUsuario.TienePermiso("bitacora.ver"))
        {
            Validador.MostrarError("Tu rol actual no tiene permiso para ver la bitácora (403).", "Acceso denegado");
            Close();
            return;
        }

        btnBuscar.Enabled = false;
        btnLimpiar.Enabled = false;
        Cursor = Cursors.WaitCursor;

        try
        {
            string ruta = ConstruirRutaConsulta();
            var registros = await api.Obtener<List<BitacoraEntrada>>(ruta) ?? [];

            dgvBitacora.DataSource = registros
                .Select(r => new
                {
                    r.Id,
                    Fecha = r.Fecha.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                    Usuario = r.UsuarioLogin ?? "-",
                    r.Accion,
                    Entidad = r.Entidad ?? "-",
                    EntidadId = r.EntidadId ?? "-",
                    CodigoHttp = r.CodigoHttp.HasValue ? r.CodigoHttp.Value.ToString() : "-",
                    Ruta = r.Ruta ?? "-",
                    Detalle = r.Detalle ?? string.Empty
                })
                .ToList();
        }
        catch (HttpRequestException ex) when (ex.StatusCode is null)
        {
            Validador.MostrarError(
                "No se pudo conectar con la API. Verifica que el servidor esté encendido.",
                "Sin conexión");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        {
            Validador.MostrarError(ex.Message, "Acceso denegado (403)");
        }
        catch (HttpRequestException ex)
        {
            Validador.MostrarError(ex.Message, "Error al consultar bitácora");
        }
        catch (Exception ex)
        {
            Validador.MostrarError($"Error inesperado al cargar la bitácora:\n{ex.Message}", "Error");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnBuscar.Enabled = true;
            btnLimpiar.Enabled = true;
        }
    }

    private string ConstruirRutaConsulta()
    {
        var parametros = new List<string>
        {
            $"top={(int)nudTop.Value}"
        };

        string usuario = txtUsuarioFiltro.Text.Trim();
        if (!string.IsNullOrWhiteSpace(usuario))
            parametros.Add($"usuarioLogin={Uri.EscapeDataString(usuario)}");

        string? accion = cmbAccionFiltro.SelectedItem as string;
        if (!string.IsNullOrWhiteSpace(accion) && !string.Equals(accion, "TODAS", StringComparison.OrdinalIgnoreCase))
            parametros.Add($"accion={Uri.EscapeDataString(accion)}");

        return $"bitacora?{string.Join("&", parametros)}";
    }
}
