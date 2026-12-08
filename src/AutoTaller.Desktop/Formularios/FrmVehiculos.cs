using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Clientes;

namespace AutoTaller.Desktop.Formularios;

// CRUD de vehículos. Las filas amarillas tienen mantenimiento próximo. Los controles se crean por código (sin Designer).
public sealed class FrmVehiculos : Form
{
    private readonly ConsumidorApi api = new();

    private readonly TextBox txtBuscar = new() { Width = 260 };
    private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
    private readonly DataGridView dgv = new();
    private readonly CheckBox chkProximos = new() { Text = "Solo mantenimiento próximo", AutoSize = true };
    private readonly ComboBox cmbCliente = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtPlaca = new() { MaxLength = 10 };
    private readonly TextBox txtMarca = new() { MaxLength = 40 };
    private readonly TextBox txtModelo = new() { MaxLength = 40 };
    private readonly TextBox txtColor = new() { MaxLength = 30 };
    private readonly NumericUpDown numAnio = new() { Minimum = 1950, Maximum = DateTime.Today.Year + 1 };
    private readonly NumericUpDown numKm = new() { Maximum = 9999999 };
    private readonly NumericUpDown numProxKm = new() { Maximum = 9999999 };
    private readonly DateTimePicker dtpProx = new() { ShowCheckBox = true, Format = DateTimePickerFormat.Short };

    private readonly HashSet<int> idsProximos = new();
    private sealed record OpcionCliente(int Id, string Nombre);
    private readonly Button btnNuevo = new() { Text = "Nuevo", AutoSize = true };
    private readonly Button btnGuardar = new() { Text = "Guardar", AutoSize = true };
    private readonly Button btnDesactivar = new() { Text = "Desactivar", AutoSize = true };

    private int idActual; // 0 = registro nuevo

    public FrmVehiculos()
    {
        Text = "AutoTaller Pro - Vehículos";
        ClientSize = new Size(1000, 540);
        StartPosition = FormStartPosition.CenterParent;

        ConfigurarTabla();
        ArmarPantalla();

        Load += async (_, _) => { await CargarClientes(); Limpiar(); await Cargar(); };
        chkProximos.CheckedChanged += async (_, _) => await Cargar();
        dgv.DataBindingComplete += (_, _) => Resaltar();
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
        Columna("Placa", "Placa");
        Columna("ClienteNombre", "Cliente");
        Columna("Marca", "Marca");
        Columna("Modelo", "Modelo");
        Columna("KmActual", "Km actual");
        Columna("ProxMantFecha", "Próx. fecha");
        Columna("ProxMantKm", "Próx. km");
        dgv.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy";
    }

    private void Columna(string propiedad, string titulo) =>
        dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = propiedad, HeaderText = titulo });

    private void ArmarPantalla()
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, chkProximos });

        var ficha = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 310,
            Padding = new Padding(10),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        Campo(ficha, "Cliente *", cmbCliente);
        Campo(ficha, "Placa *", txtPlaca);
        Campo(ficha, "Marca *", txtMarca);
        Campo(ficha, "Modelo *", txtModelo);
        Campo(ficha, "Año *", numAnio);
        Campo(ficha, "Color", txtColor);
        Campo(ficha, "Kilometraje actual *", numKm);
        Campo(ficha, "Próximo mantenimiento (fecha)", dtpProx);
        Campo(ficha, "Próximo mantenimiento (km, 0 = sin definir)", numProxKm);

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

    private async Task CargarClientes()
    {
        await Ejecutar(async () =>
        {
            var clientes = await api.Obtener<List<Cliente>>("clientes") ?? new List<Cliente>();
            cmbCliente.DisplayMember = nameof(OpcionCliente.Nombre);
            cmbCliente.ValueMember = nameof(OpcionCliente.Id);
            cmbCliente.DataSource = clientes
                .Select(c => new OpcionCliente(c.Id, $"{c.Nombre} {c.Apellido}".Trim()))
                .ToList();
        });
    }

    private async Task Cargar()
    {
        await Ejecutar(async () =>
        {
            var proximos = await api.Obtener<List<Vehiculo>>("vehiculos?proximos=true") ?? new List<Vehiculo>();
            idsProximos.Clear();
            idsProximos.UnionWith(proximos.Select(v => v.Id));

            string ruta = $"vehiculos?proximos={(chkProximos.Checked ? "true" : "false")}";
            string q = Uri.EscapeDataString(txtBuscar.Text.Trim());
            if (q.Length > 0) ruta += $"&q={q}";

            dgv.DataSource = await api.Obtener<List<Vehiculo>>(ruta) ?? new List<Vehiculo>();
            dgv.ClearSelection();
        });
    }

    private void Resaltar()
    {
        foreach (DataGridViewRow fila in dgv.Rows)
        {
            if (fila.DataBoundItem is Vehiculo v && idsProximos.Contains(v.Id))
                fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 130);
        }
    }

    private void Seleccionar(int fila)
    {
        if (fila < 0 || dgv.Rows[fila].DataBoundItem is not Vehiculo v) return;

        idActual = v.Id;
        cmbCliente.SelectedValue = v.ClienteId;
        txtPlaca.Text = v.Placa;
        txtMarca.Text = v.Marca;
        txtModelo.Text = v.Modelo;
        txtColor.Text = v.Color;
        numAnio.Value = v.Anio;
        numKm.Value = v.KmActual;
        numProxKm.Value = v.ProxMantKm ?? 0;
        dtpProx.Value = v.ProxMantFecha ?? DateTime.Today;
        dtpProx.Checked = v.ProxMantFecha.HasValue;
        AplicarPermisos();
    }

    private void Limpiar()
    {
        idActual = 0;
        if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = 0;
        foreach (var caja in new[] { txtPlaca, txtMarca, txtModelo, txtColor })
            caja.Clear();
        numAnio.Value = DateTime.Today.Year;
        numKm.Value = numProxKm.Value = 0;
        dtpProx.Value = DateTime.Today;
        dtpProx.Checked = false;
        dgv.ClearSelection();
        AplicarPermisos();
        txtPlaca.Focus();
    }

    private void AplicarPermisos()
    {
        btnNuevo.Visible = SesionUsuario.TienePermiso("vehiculos.crear");
        btnGuardar.Visible = SesionUsuario.TienePermiso(idActual == 0 ? "vehiculos.crear" : "vehiculos.editar");
        btnDesactivar.Visible = SesionUsuario.TienePermiso("vehiculos.eliminar");
        btnDesactivar.Enabled = idActual != 0;
    }

    private async Task Guardar()
    {
        if (cmbCliente.SelectedValue is not int clienteId)
        {
            Validador.MostrarError("Selecciona el cliente dueño del vehículo.");
            return;
        }

        if (!Validador.EsTextoRequerido(txtPlaca.Text, "Placa", out string mensaje)
            || !Validador.EsTextoRequerido(txtMarca.Text, "Marca", out mensaje)
            || !Validador.EsTextoRequerido(txtModelo.Text, "Modelo", out mensaje))
        {
            Validador.MostrarError(mensaje);
            return;
        }

        var vehiculo = new Vehiculo
        {
            Id = idActual,
            ClienteId = clienteId,
            Placa = txtPlaca.Text.Trim().ToUpperInvariant(),
            Marca = txtMarca.Text.Trim(),
            Modelo = txtModelo.Text.Trim(),
            Color = TextoONulo(txtColor),
            Anio = (int)numAnio.Value,
            KmActual = (int)numKm.Value,
            ProxMantFecha = dtpProx.Checked ? dtpProx.Value.Date : null,
            ProxMantKm = numProxKm.Value == 0 ? null : (int)numProxKm.Value
        };

        await Ejecutar(async () =>
        {
            if (idActual == 0)
                await api.EjecutarSinContenido(HttpMethod.Post, "vehiculos", vehiculo);
            else
                await api.EjecutarSinContenido(HttpMethod.Put, $"vehiculos/{idActual}", vehiculo);

            Validador.MostrarInfo("Vehículo guardado.");
            Limpiar();
            await Cargar();
        });
    }

    private async Task Desactivar()
    {
        if (idActual == 0) return;
        if (MessageBox.Show($"¿Desactivar el vehículo {txtPlaca.Text}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Delete, $"vehiculos/{idActual}");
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
