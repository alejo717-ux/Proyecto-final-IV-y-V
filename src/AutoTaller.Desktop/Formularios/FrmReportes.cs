using System.Net;
using AutoTaller.Desktop.Infraestructura;

namespace AutoTaller.Desktop.Formularios;

public partial class FrmReportes : Form
{
    private readonly ConsumidorApi api = new();

    private sealed record OpcionReporte(string Codigo, string Nombre, string Permiso);

    private static readonly OpcionReporte[] CatalogoReportes =
    [
        new("auditoria", "Auditoría y Bitácora", "reportes.auditoria"),
        new("clientes", "Clientes Registrados", "reportes.clientes"),
        new("inventario", "Inventario de Repuestos", "reportes.inventario"),
        new("ordenes", "Órdenes de Servicio", "reportes.ordenes"),
        new("ingresos", "Ingresos Facturados", "reportes.ingresos")
    ];

    public FrmReportes()
    {
        InitializeComponent();
        Load += FrmReportes_Load;
        chkFiltrarFechas.CheckedChanged += chkFiltrarFechas_CheckedChanged;
        btnExportarCsv.Click += btnExportarCsv_Click;
        btnCerrar.Click += btnCerrar_Click;
    }

    private void FrmReportes_Load(object? sender, EventArgs e)
    {
        dtpDesde.Value = DateTime.Today.AddMonths(-1);
        dtpHasta.Value = DateTime.Today;
        dtpDesde.Enabled = false;
        dtpHasta.Enabled = false;

        var disponibles = CatalogoReportes
            .Where(r => SesionUsuario.TienePermiso(r.Permiso))
            .ToList();

        cmbTipoReporte.DisplayMember = nameof(OpcionReporte.Nombre);
        cmbTipoReporte.ValueMember = nameof(OpcionReporte.Codigo);
        cmbTipoReporte.DataSource = disponibles;

        if (disponibles.Count == 0)
        {
            btnExportarCsv.Enabled = false;
            Validador.MostrarError("Tu rol actual no tiene permisos para generar reportes.", "Acceso denegado");
        }
    }

    private void chkFiltrarFechas_CheckedChanged(object? sender, EventArgs e)
    {
        bool activo = chkFiltrarFechas.Checked;
        dtpDesde.Enabled = activo;
        dtpHasta.Enabled = activo;
    }

    private async void btnExportarCsv_Click(object? sender, EventArgs e)
    {
        if (cmbTipoReporte.SelectedItem is not OpcionReporte seleccionado)
        {
            Validador.MostrarError("Selecciona un tipo de reporte.");
            cmbTipoReporte.Focus();
            return;
        }

        if (chkFiltrarFechas.Checked && dtpDesde.Value.Date > dtpHasta.Value.Date)
        {
            Validador.MostrarError("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.");
            dtpDesde.Focus();
            return;
        }

        string ruta = $"reportes/{seleccionado.Codigo}";
        if (chkFiltrarFechas.Checked)
        {
            string desde = dtpDesde.Value.ToString("yyyy-MM-dd");
            string hasta = dtpHasta.Value.ToString("yyyy-MM-dd");
            ruta += $"?desde={desde}&hasta={hasta}";
        }

        btnExportarCsv.Enabled = false;
        Cursor = Cursors.WaitCursor;

        try
        {
            byte[] archivoCsv = await api.DescargarBytes(ruta);

            using var dialogoGuardar = new SaveFileDialog
            {
                Title = "Guardar reporte CSV",
                Filter = "Archivo CSV (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = $"reporte_{seleccionado.Codigo}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dialogoGuardar.ShowDialog() == DialogResult.OK)
            {
                await File.WriteAllBytesAsync(dialogoGuardar.FileName, archivoCsv);
                Validador.MostrarInfo("Reporte exportado correctamente.", "Reportes");
            }
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            Validador.MostrarError(
                "Este reporte aún no está habilitado en la API (lo integran los módulos siguientes).",
                "Reporte no disponible");
        }
        catch (HttpRequestException ex) when (ex.StatusCode is null)
        {
            Validador.MostrarError(
                "No se pudo conectar con la API. Verifica que el servidor esté encendido.",
                "Sin conexión");
        }
        catch (HttpRequestException ex)
        {
            Validador.MostrarError(ex.Message, "Error al generar reporte");
        }
        catch (Exception ex)
        {
            Validador.MostrarError($"Error inesperado al guardar el archivo:\n{ex.Message}", "Error");
        }
        finally
        {
            Cursor = Cursors.Default;
            btnExportarCsv.Enabled = cmbTipoReporte.Items.Count > 0;
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
