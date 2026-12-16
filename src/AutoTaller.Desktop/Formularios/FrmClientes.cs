using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Clientes;

namespace AutoTaller.Desktop.Formularios;

// CRUD de clientes contra la API. Los controles se crean por código (sin Designer).
public sealed class FrmClientes : Form
{
    private readonly ConsumidorApi api = new();

    private readonly TextBox txtBuscar = new() { Width = 260 };
    private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
    private readonly DataGridView dgv = new();
    private readonly ComboBox cmbTipo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtDocumento = new() { MaxLength = 25 };
    private readonly TextBox txtNombre = new() { MaxLength = 80 };
    private readonly TextBox txtApellido = new() { MaxLength = 80 };
    private readonly TextBox txtTelefono = new() { MaxLength = 20 };
    private readonly TextBox txtCorreo = new() { MaxLength = 120 };
    private readonly TextBox txtDireccion = new() { MaxLength = 200 };
    private readonly Button btnNuevo = new() { Text = "Nuevo", AutoSize = true };
    private readonly Button btnGuardar = new() { Text = "Guardar", AutoSize = true };
    private readonly Button btnDesactivar = new() { Text = "Desactivar", AutoSize = true };

    private int idActual; // 0 = registro nuevo

    public FrmClientes()
    {
        Text = "AutoTaller Pro - Clientes";
        ClientSize = new Size(1000, 540);
        StartPosition = FormStartPosition.CenterParent;
        cmbTipo.Items.AddRange(new object[] { "CEDULA", "RUC", "PASAPORTE" });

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
        Columna("NumeroDocumento", "Documento");
        Columna("Nombre", "Nombre");
        Columna("Apellido", "Apellido");
        Columna("Telefono", "Teléfono");
        Columna("Correo", "Correo");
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

        Campo(ficha, "Tipo de documento *", cmbTipo);
        Campo(ficha, "Número de documento *", txtDocumento);
        Campo(ficha, "Nombre *", txtNombre);
        Campo(ficha, "Apellido", txtApellido);
        Campo(ficha, "Teléfono *", txtTelefono);
        Campo(ficha, "Correo", txtCorreo);
        Campo(ficha, "Dirección", txtDireccion);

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
            string ruta = q.Length == 0 ? "clientes" : $"clientes?q={q}";
            dgv.DataSource = await api.Obtener<List<Cliente>>(ruta) ?? new List<Cliente>();
            dgv.ClearSelection();
        });
    }

    private void Seleccionar(int fila)
    {
        if (fila < 0 || dgv.Rows[fila].DataBoundItem is not Cliente c) return;

        idActual = c.Id;
        cmbTipo.SelectedItem = c.TipoDocumento;
        txtDocumento.Text = c.NumeroDocumento;
        txtNombre.Text = c.Nombre;
        txtApellido.Text = c.Apellido;
        txtTelefono.Text = c.Telefono;
        txtCorreo.Text = c.Correo;
        txtDireccion.Text = c.Direccion;
        AplicarPermisos();
    }

    private void Limpiar()
    {
        idActual = 0;
        cmbTipo.SelectedIndex = 0;
        foreach (var caja in new[] { txtDocumento, txtNombre, txtApellido, txtTelefono, txtCorreo, txtDireccion })
            caja.Clear();
        dgv.ClearSelection();
        AplicarPermisos();
        txtDocumento.Focus();
    }

    private void AplicarPermisos()
    {
        btnNuevo.Visible = SesionUsuario.TienePermiso("clientes.crear");
        btnGuardar.Visible = SesionUsuario.TienePermiso(idActual == 0 ? "clientes.crear" : "clientes.editar");
        btnDesactivar.Visible = SesionUsuario.TienePermiso("clientes.eliminar");
        btnDesactivar.Enabled = idActual != 0;
    }

    private async Task Guardar()
    {
        if (!Validador.EsTextoRequerido(txtDocumento.Text, "Número de documento", out string mensaje)
            || !Validador.EsTextoRequerido(txtNombre.Text, "Nombre", out mensaje)
            || !Validador.EsTextoRequerido(txtTelefono.Text, "Teléfono", out mensaje))
        {
            Validador.MostrarError(mensaje);
            return;
        }

        var cliente = new Cliente
        {
            Id = idActual,
            TipoDocumento = cmbTipo.SelectedItem?.ToString() ?? "CEDULA",
            NumeroDocumento = txtDocumento.Text.Trim(),
            Nombre = txtNombre.Text.Trim(),
            Apellido = TextoONulo(txtApellido),
            Telefono = txtTelefono.Text.Trim(),
            Correo = TextoONulo(txtCorreo),
            Direccion = TextoONulo(txtDireccion)
        };

        await Ejecutar(async () =>
        {
            if (idActual == 0)
                await api.EjecutarSinContenido(HttpMethod.Post, "clientes", cliente);
            else
                await api.EjecutarSinContenido(HttpMethod.Put, $"clientes/{idActual}", cliente);

            Validador.MostrarInfo("Cliente guardado.");
            Limpiar();
            await Cargar();
        });
    }

    private async Task Desactivar()
    {
        if (idActual == 0) return;
        if (MessageBox.Show($"¿Desactivar al cliente {txtNombre.Text}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Delete, $"clientes/{idActual}");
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
