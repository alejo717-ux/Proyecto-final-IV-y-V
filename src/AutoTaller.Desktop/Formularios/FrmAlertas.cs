using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Alertas;

namespace AutoTaller.Desktop.Formularios;

// E3 - Alertas sin leer (stock bajo y mantenimiento próximo) que genera el MotorAlertas de la API.
// GET /api/alertas ejecuta el motor y devuelve las no leídas; PATCH /api/alertas/{id}/leida las marca.
public sealed class FrmAlertas : Form
{
    private readonly ConsumidorApi api = new();

    private readonly DataGridView dgv = new();
    private readonly Label lblResumen = new() { AutoSize = true, Margin = new Padding(10, 9, 3, 3) };
    private readonly Button btnActualizar = new() { Text = "Actualizar", AutoSize = true };
    private readonly Button btnMarcarLeida = new() { Text = "Marcar como leída", AutoSize = true };
    private readonly Button btnMarcarTodas = new() { Text = "Marcar todas", AutoSize = true };

    public FrmAlertas()
    {
        Text = "AutoTaller Pro - Alertas";
        ClientSize = new Size(900, 460);
        StartPosition = FormStartPosition.CenterParent;

        ConfigurarTabla();
        ArmarPantalla();

        Load += async (_, _) => { AplicarPermisos(); await Cargar(); };
        btnActualizar.Click += async (_, _) => await Cargar();
        btnMarcarLeida.Click += async (_, _) => await MarcarSeleccionada();
        btnMarcarTodas.Click += async (_, _) => await MarcarTodas();
    }

    private void ConfigurarTabla()
    {
        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.RowHeadersVisible = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.AutoGenerateColumns = false;

        dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo", FillWeight = 25 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Mensaje", HeaderText = "Mensaje", FillWeight = 55 });
        var fecha = new DataGridViewTextBoxColumn { DataPropertyName = "CreadoEn", HeaderText = "Fecha", FillWeight = 20 };
        fecha.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        dgv.Columns.Add(fecha);
    }

    private void ArmarPantalla()
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { btnActualizar, btnMarcarLeida, btnMarcarTodas, lblResumen });

        Controls.Add(dgv);
        Controls.Add(barra);
    }

    private void AplicarPermisos()
    {
        bool puedeMarcar = SesionUsuario.TienePermiso("alertas.marcar_leida");
        btnMarcarLeida.Visible = puedeMarcar;
        btnMarcarTodas.Visible = puedeMarcar;
    }

    private async Task Cargar()
    {
        await Ejecutar(async () =>
        {
            var alertas = await api.Obtener<List<Alerta>>("alertas") ?? new List<Alerta>();
            dgv.DataSource = alertas;
            dgv.ClearSelection();
            lblResumen.Text = alertas.Count == 0
                ? "No hay alertas pendientes."
                : $"{alertas.Count} alerta(s) sin leer.";
        });
    }

    private async Task MarcarSeleccionada()
    {
        if (dgv.CurrentRow?.DataBoundItem is not Alerta alerta)
        {
            Validador.MostrarError("Selecciona una alerta de la lista.");
            return;
        }

        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Patch, $"alertas/{alerta.Id}/leida");
            await Cargar();
        });
    }

    private async Task MarcarTodas()
    {
        if (dgv.DataSource is not List<Alerta> { Count: > 0 } alertas) return;
        if (MessageBox.Show($"¿Marcar las {alertas.Count} alertas como leídas?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await Ejecutar(async () =>
        {
            foreach (var alerta in alertas.ToList())
                await api.EjecutarSinContenido(HttpMethod.Patch, $"alertas/{alerta.Id}/leida");
            await Cargar();
        });
    }

    private async Task Ejecutar(Func<Task> accion)
    {
        UseWaitCursor = true;
        try
        {
            await accion();
        }
        catch (HttpRequestException ex) when (ex.StatusCode is null)
        {
            Validador.MostrarError("No se pudo conectar con la API. Verifica que esté encendida.", "Sin conexión");
        }
        catch (HttpRequestException ex)
        {
            Validador.MostrarError(ex.Message, "AutoTaller Pro");
        }
        catch (TaskCanceledException)
        {
            Validador.MostrarError("La API tardó demasiado en responder.", "Sin conexión");
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
