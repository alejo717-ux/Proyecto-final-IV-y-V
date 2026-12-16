using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Inventario;

namespace AutoTaller.Desktop.Formularios;

// E3 - CRUD de repuestos (inventario) contra la API. Controles creados por código (sin Designer),
// igual que FrmServicios. Los repuestos con stock bajo se pintan en rojo.
public sealed class FrmRepuestos : Form
{
    private readonly ConsumidorApi api = new();

    private readonly TextBox txtBuscar = new() { Width = 260 };
    private readonly CheckBox chkSoloBajos = new() { Text = "Solo stock bajo", AutoSize = true, Margin = new Padding(8, 6, 3, 3) };
    private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
    private readonly DataGridView dgv = new();
    private readonly TextBox txtCodigo = new() { MaxLength = 30 };
    private readonly TextBox txtNombre = new() { MaxLength = 100 };
    private readonly TextBox txtDescripcion = new() { MaxLength = 250 };
    private readonly NumericUpDown numCosto = new() { Maximum = 99999999.99m, DecimalPlaces = 2 };
    private readonly NumericUpDown numMargen = new() { Maximum = 500, DecimalPlaces = 2, Value = 30 };
    private readonly NumericUpDown numStock = new() { Maximum = 1000000 };
    private readonly NumericUpDown numStockMinimo = new() { Maximum = 1000000, Value = 5 };
    private readonly Label lblPrecioVenta = new() { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
    private readonly Button btnNuevo = new() { Text = "Nuevo", AutoSize = true };
    private readonly Button btnGuardar = new() { Text = "Guardar", AutoSize = true };
    private readonly Button btnDesactivar = new() { Text = "Desactivar", AutoSize = true };

    private int idActual; // 0 = registro nuevo

    public FrmRepuestos()
    {
        Text = "AutoTaller Pro - Inventario de repuestos";
        ClientSize = new Size(1100, 560);
        StartPosition = FormStartPosition.CenterParent;

        ConfigurarTabla();
        ArmarPantalla();

        Load += async (_, _) => { Limpiar(); await Cargar(); };
        btnBuscar.Click += async (_, _) => await Cargar();
        chkSoloBajos.CheckedChanged += async (_, _) => await Cargar();
        txtBuscar.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await Cargar();
        };
        dgv.CellClick += (_, e) => Seleccionar(e.RowIndex);
        dgv.CellFormatting += PintarStockBajo;
        numCosto.ValueChanged += (_, _) => MostrarPrecioVenta();
        numMargen.ValueChanged += (_, _) => MostrarPrecioVenta();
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
        Columna("Costo", "Costo (B/.)", "N2");
        Columna("MargenPct", "Margen (%)", "N2");
        Columna("PrecioVenta", "Precio venta (B/.)", "N2");
        Columna("Stock", "Stock");
        Columna("StockMinimo", "Stock mínimo");
    }

    private void Columna(string propiedad, string titulo, string? formato = null)
    {
        var columna = new DataGridViewTextBoxColumn { DataPropertyName = propiedad, HeaderText = titulo };
        if (formato is not null)
            columna.DefaultCellStyle.Format = formato;
        dgv.Columns.Add(columna);
    }

    private void ArmarPantalla()
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, chkSoloBajos });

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
        Campo(ficha, "Costo (B/.) *", numCosto);
        Campo(ficha, "Margen de ganancia (%)", numMargen);
        Campo(ficha, "Stock actual", numStock);
        Campo(ficha, "Stock mínimo (avisa al llegar aquí)", numStockMinimo);
        ficha.Controls.Add(new Label { Text = "Precio de venta (costo + margen):", AutoSize = true, Margin = new Padding(3, 8, 3, 0) });
        ficha.Controls.Add(lblPrecioVenta);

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
            var parametros = new List<string>();
            string q = Uri.EscapeDataString(txtBuscar.Text.Trim());
            if (q.Length > 0) parametros.Add($"q={q}");
            if (chkSoloBajos.Checked) parametros.Add("bajos=true");

            string ruta = parametros.Count == 0 ? "repuestos" : $"repuestos?{string.Join("&", parametros)}";
            dgv.DataSource = await api.Obtener<List<Repuesto>>(ruta) ?? new List<Repuesto>();
            dgv.ClearSelection();
        });
    }

    // Fila en rojo claro cuando el stock está en el mínimo o por debajo
    private void PintarStockBajo(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle is null || dgv.Rows[e.RowIndex].DataBoundItem is not Repuesto { StockBajo: true }) return;
        e.CellStyle.BackColor = Color.FromArgb(255, 220, 220);
        e.CellStyle.ForeColor = Color.DarkRed;
    }

    private void Seleccionar(int fila)
    {
        if (fila < 0 || dgv.Rows[fila].DataBoundItem is not Repuesto r) return;

        idActual = r.Id;
        txtCodigo.Text = r.Codigo;
        txtNombre.Text = r.Nombre;
        txtDescripcion.Text = r.Descripcion;
        numCosto.Value = Math.Min(r.Costo, numCosto.Maximum);
        numMargen.Value = Math.Clamp(r.MargenPct, numMargen.Minimum, numMargen.Maximum);
        numStock.Value = Math.Clamp(r.Stock, 0, (int)numStock.Maximum);
        numStockMinimo.Value = Math.Clamp(r.StockMinimo, 0, (int)numStockMinimo.Maximum);
        MostrarPrecioVenta();
        AplicarPermisos();
    }

    private void Limpiar()
    {
        idActual = 0;
        foreach (var caja in new[] { txtCodigo, txtNombre, txtDescripcion })
            caja.Clear();
        numCosto.Value = 0;
        numMargen.Value = 30;
        numStock.Value = 0;
        numStockMinimo.Value = 5;
        MostrarPrecioVenta();
        dgv.ClearSelection();
        AplicarPermisos();
        txtCodigo.Focus();
    }

    private void MostrarPrecioVenta()
    {
        // Misma fórmula que Repuesto.CalcularPrecioVenta() (la API es la que manda)
        var temporal = new Repuesto { Costo = numCosto.Value, MargenPct = numMargen.Value };
        lblPrecioVenta.Text = $"B/. {temporal.PrecioVenta:N2}";
    }

    private void AplicarPermisos()
    {
        btnNuevo.Visible = SesionUsuario.TienePermiso("repuestos.crear");
        btnGuardar.Visible = SesionUsuario.TienePermiso(idActual == 0 ? "repuestos.crear" : "repuestos.editar");
        btnDesactivar.Visible = SesionUsuario.TienePermiso("repuestos.eliminar");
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

        var repuesto = new Repuesto
        {
            Id = idActual,
            Codigo = txtCodigo.Text.Trim(),
            Nombre = txtNombre.Text.Trim(),
            Descripcion = TextoONulo(txtDescripcion),
            Costo = numCosto.Value,
            MargenPct = numMargen.Value,
            Stock = (int)numStock.Value,
            StockMinimo = (int)numStockMinimo.Value
        };

        await Ejecutar(async () =>
        {
            if (idActual == 0)
                await api.EjecutarSinContenido(HttpMethod.Post, "repuestos", repuesto);
            else
                await api.EjecutarSinContenido(HttpMethod.Put, $"repuestos/{idActual}", repuesto);

            Validador.MostrarInfo(repuesto.StockBajo
                ? "Repuesto guardado. Ojo: quedó con stock bajo, se generará una alerta."
                : "Repuesto guardado.");
            Limpiar();
            await Cargar();
        });
    }

    private async Task Desactivar()
    {
        if (idActual == 0) return;
        if (MessageBox.Show($"¿Desactivar el repuesto {txtNombre.Text}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Delete, $"repuestos/{idActual}");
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
