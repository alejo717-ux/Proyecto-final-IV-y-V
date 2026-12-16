using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Servicios;

namespace AutoTaller.Desktop.Formularios;

// CRUD de servicios del taller contra la API. Los controles se crean por código (sin Designer).
public sealed class FrmServicios : Form
{
    private readonly ConsumidorApi api = new();

    private readonly TextBox txtBuscar = new() { Width = 260 };
    private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
    private readonly DataGridView dgv = new();
    private readonly TextBox txtCodigo = new() { MaxLength = 20 };
    private readonly TextBox txtNombre = new() { MaxLength = 100 };
    private readonly TextBox txtDescripcion = new() { MaxLength = 250 };
    private readonly NumericUpDown numPrecio = new() { Maximum = 99999999.99m, DecimalPlaces = 2 };
    private readonly NumericUpDown numKm = new() { Maximum = 1000000 };
    private readonly NumericUpDown numMeses = new() { Maximum = 120 };
    private readonly Button btnNuevo = new() { Text = "Nuevo", AutoSize = true };
    private readonly Button btnGuardar = new() { Text = "Guardar", AutoSize = true };
    private readonly Button btnDesactivar = new() { Text = "Desactivar", AutoSize = true };

    private int idActual; // 0 = registro nuevo

    public FrmServicios()
    {
        Text = "AutoTaller Pro - Servicios";
        ClientSize = new Size(1000, 540);
        StartPosition = FormStartPosition.CenterParent;

        ConfigurarTabla();
        ArmarPantalla();

        Load += async (_, _) => { Limpiar(); await Cargar(); };
        btnBuscar.Click += async (_, _) => await Cargar();
        txtBuscar.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await Cargar();
        };
        dgv.CellClick += (_, e) => Seleccionar(e.RowIndex);
        btnNuevo.Click += (_, _) => Limpiar();
        btnGuardar.Click += async (_, _) => await Guardar();
        btnDesactivar.Click += async (_, _) => await Desactivar();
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
        Columna("Codigo", "Código");
        Columna("Nombre", "Nombre");
        Columna("Precio", "Precio (B/.)");
        Columna("IntervaloKm", "Cada (km)");
        Columna("IntervaloMeses", "Cada (meses)");
        dgv.Columns[2].DefaultCellStyle.Format = "N2";
    }

    private void Columna(string propiedad, string titulo) =>
        dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = propiedad, HeaderText = titulo });

    private void ArmarPantalla()
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { txtBuscar, btnBuscar });

        var ficha = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 310,
            Padding = new Padding(10),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        Campo(ficha, "Código *", txtCodigo);
        Campo(ficha, "Nombre *", txtNombre);
        Campo(ficha, "Descripción", txtDescripcion);
        Campo(ficha, "Precio (B/.) *", numPrecio);
        Campo(ficha, "Se repite cada (km, 0 = no)", numKm);
        Campo(ficha, "Se repite cada (meses, 0 = no)", numMeses);

        var botones = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 8, 0, 0) };
        botones.Controls.AddRange(new Control[] { btnNuevo, btnGuardar, btnDesactivar });
        ficha.Controls.Add(botones);

        // El control Fill se agrega primero para que no quede tapado
        Controls.Add(dgv);
        Controls.Add(ficha);
        Controls.Add(barra);
    }

    private static void Campo(Control panel, string etiqueta, Control control)
    {
        control.Width = 270;
        panel.Controls.Add(new Label { Text = etiqueta, AutoSize = true });
        panel.Controls.Add(control);
    }

    private async Task Cargar()
    {
        await Ejecutar(async () =>
        {
            string q = Uri.EscapeDataString(txtBuscar.Text.Trim());
            string ruta = q.Length == 0 ? "servicios" : $"servicios?q={q}";
            dgv.DataSource = await api.Obtener<List<ServicioTaller>>(ruta) ?? new List<ServicioTaller>();
            dgv.ClearSelection();
        });
    }

    private void Seleccionar(int fila)
    {
        if (fila < 0 || dgv.Rows[fila].DataBoundItem is not ServicioTaller s) return;

        idActual = s.Id;
        txtCodigo.Text = s.Codigo;
        txtNombre.Text = s.Nombre;
        txtDescripcion.Text = s.Descripcion;
        numPrecio.Value = s.Precio;
        numKm.Value = s.IntervaloKm ?? 0;
        numMeses.Value = s.IntervaloMeses ?? 0;
        AplicarPermisos();
    }

    private void Limpiar()
    {
        idActual = 0;
        foreach (var caja in new[] { txtCodigo, txtNombre, txtDescripcion })
            caja.Clear();
        numPrecio.Value = numKm.Value = numMeses.Value = 0;
        dgv.ClearSelection();
        AplicarPermisos();
        txtCodigo.Focus();
    }

    private void AplicarPermisos()
    {
        btnNuevo.Visible = SesionUsuario.TienePermiso("servicios.crear");
        btnGuardar.Visible = SesionUsuario.TienePermiso(idActual == 0 ? "servicios.crear" : "servicios.editar");
        btnDesactivar.Visible = SesionUsuario.TienePermiso("servicios.eliminar");
        btnDesactivar.Enabled = idActual != 0;
    }

    private async Task Guardar()
    {
        if (!Validador.EsTextoRequerido(txtCodigo.Text, "Código", out string mensaje)
            || !Validador.EsTextoRequerido(txtNombre.Text, "Nombre", out mensaje))
        {
            Validador.MostrarError(mensaje);
            return;
        }

        var servicio = new ServicioTaller
        {
            Id = idActual,
            Codigo = txtCodigo.Text.Trim(),
            Nombre = txtNombre.Text.Trim(),
            Descripcion = TextoONulo(txtDescripcion),
            Precio = numPrecio.Value,
            IntervaloKm = numKm.Value == 0 ? null : (int)numKm.Value,
            IntervaloMeses = numMeses.Value == 0 ? null : (int)numMeses.Value
        };

        await Ejecutar(async () =>
        {
            if (idActual == 0)
                await api.EjecutarSinContenido(HttpMethod.Post, "servicios", servicio);
            else
                await api.EjecutarSinContenido(HttpMethod.Put, $"servicios/{idActual}", servicio);

            Validador.MostrarInfo("Servicio guardado.");
            Limpiar();
            await Cargar();
        });
    }

    private async Task Desactivar()
    {
        if (idActual == 0) return;
        if (MessageBox.Show($"¿Desactivar el servicio {txtNombre.Text}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Delete, $"servicios/{idActual}");
            Limpiar();
            await Cargar();
        });
    }

    // Un solo lugar para los errores: la API ya devuelve el detalle (409, 422, 403...)
    private async Task Ejecutar(Func<Task> accion)
    {
        UseWaitCursor = true;
        btnGuardar.Enabled = false;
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
            btnGuardar.Enabled = true;
        }
    }

    private static string? TextoONulo(TextBox caja) =>
        string.IsNullOrWhiteSpace(caja.Text) ? null : caja.Text.Trim();
}
