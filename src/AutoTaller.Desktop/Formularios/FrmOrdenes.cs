using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Clientes;
using AutoTaller.Entidades.Inventario;
using AutoTaller.Entidades.Ordenes;
using AutoTaller.Entidades.Servicios;

namespace AutoTaller.Desktop.Formularios;

// Órdenes de trabajo (E4): la lista y el detalle de la orden en la misma pantalla.
// Las líneas (servicios y repuestos) van dentro de la orden; el estado avanza con un botón.
// Los controles se crean por código (sin Designer), igual que FrmClientes, FrmVehiculos y FrmServicios.
public sealed class FrmOrdenes : Form
{
    private readonly ConsumidorApi api = new();

    // Lista (izquierda)
    private readonly TextBox txtBuscar = new() { Width = 240 };
    private readonly ComboBox cmbFiltroEstado = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
    private readonly DataGridView dgvOrdenes = new();

    // Detalle (derecha)
    private readonly Label lblCabecera = new() { AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
    private readonly ComboBox cmbVehiculo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown numKm = new() { Maximum = 9999999 };
    private readonly NumericUpDown numMecanico = new() { Maximum = 999999 };
    private readonly TextBox txtProblema = new() { Multiline = true, Height = 70, MaxLength = 500, ScrollBars = ScrollBars.Vertical };

    private readonly ComboBox cmbTipo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90 };
    private readonly ComboBox cmbItem = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 205 };
    private readonly NumericUpDown numCantidad = new() { Minimum = 1, Maximum = 9999, Value = 1, Width = 60 };
    private readonly Button btnAgregar = new() { Text = "Agregar", AutoSize = true };
    private readonly Button btnQuitar = new() { Text = "Quitar línea seleccionada", AutoSize = true };
    private readonly DataGridView dgvLineas = new();
    private readonly Label lblTotales = new() { AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

    private readonly Button btnNuevo = new() { Text = "Nueva orden", AutoSize = true };
    private readonly Button btnGuardar = new() { Text = "Guardar", AutoSize = true };
    private readonly Button btnEstado = new() { Text = "Cambiar estado", AutoSize = true };
    private readonly Button btnCancelarOrden = new() { Text = "Cancelar orden", AutoSize = true };

    private sealed record OpcionVehiculo(int Id, string Texto, int KmActual);
    private sealed record OpcionItem(int Id, string Texto, string Nombre, decimal Precio);
    private sealed record LineaVista(string Tipo, string Descripcion, int Cantidad, decimal PrecioUnitario, decimal Importe);

    private List<ServicioTaller> servicios = new();
    private List<Repuesto> repuestos = new();
    private List<DetalleOrden> lineas = new();
    private OrdenTrabajo? ordenActual; 

    public FrmOrdenes()
    {
        Text = "AutoTaller Pro - Órdenes de trabajo";
        ClientSize = new Size(1280, 680);
        StartPosition = FormStartPosition.CenterParent;

        cmbFiltroEstado.Items.AddRange(new object[] { "Todos los estados", "RECIBIDA", "EN_REPARACION", "LISTA", "ENTREGADA", "CANCELADA" });
        cmbFiltroEstado.SelectedIndex = 0;
        cmbTipo.Items.AddRange(new object[] { "Servicio", "Repuesto" });
        cmbTipo.SelectedIndex = 0;

        ConfigurarTablaOrdenes();
        ConfigurarTablaLineas();
        ArmarPantalla();

        Load += async (_, _) => { await CargarCatalogos(); Nueva(); await CargarLista(); };
        btnBuscar.Click += async (_, _) => await CargarLista();
        cmbFiltroEstado.SelectedIndexChanged += async (_, _) => await CargarLista();
        txtBuscar.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await CargarLista();
        };
        dgvOrdenes.DataBindingComplete += (_, _) => Resaltar();
        dgvOrdenes.CellClick += async (_, e) => await Seleccionar(e.RowIndex);

        cmbVehiculo.SelectedIndexChanged += (_, _) => PrellenarKm();
        cmbTipo.SelectedIndexChanged += (_, _) => LlenarItems();
        btnAgregar.Click += (_, _) => AgregarLinea();
        btnQuitar.Click += (_, _) => QuitarLinea();

        btnNuevo.Click += (_, _) => Nueva();
        btnGuardar.Click += async (_, _) => await Guardar();
        btnEstado.Click += async (_, _) => await AvanzarEstado();
        btnCancelarOrden.Click += async (_, _) => await CancelarOrden();
    }

    

    private void ConfigurarTablaOrdenes()
    {
        dgvOrdenes.Dock = DockStyle.Fill;
        dgvOrdenes.ReadOnly = true;
        dgvOrdenes.AllowUserToAddRows = false;
        dgvOrdenes.AllowUserToDeleteRows = false;
        dgvOrdenes.RowHeadersVisible = false;
        dgvOrdenes.MultiSelect = false;
        dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOrdenes.AutoGenerateColumns = false;
        ColumnaOrdenes("Id", "Orden #");
        ColumnaOrdenes("Estado", "Estado");
        ColumnaOrdenes("Placa", "Placa");
        ColumnaOrdenes("ClienteNombre", "Cliente");
        ColumnaOrdenes("Problema", "Problema");
        ColumnaOrdenes("FechaIngreso", "Ingreso");
        ColumnaOrdenes("Total", "Total (B/.)");
        dgvOrdenes.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        dgvOrdenes.Columns[6].DefaultCellStyle.Format = "N2";
    }

    private void ColumnaOrdenes(string propiedad, string titulo) =>
        dgvOrdenes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = propiedad, HeaderText = titulo });

    private void ConfigurarTablaLineas()
    {
        dgvLineas.Width = 440;
        dgvLineas.Height = 160;
        dgvLineas.ReadOnly = true;
        dgvLineas.AllowUserToAddRows = false;
        dgvLineas.AllowUserToDeleteRows = false;
        dgvLineas.RowHeadersVisible = false;
        dgvLineas.MultiSelect = false;
        dgvLineas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLineas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLineas.AutoGenerateColumns = false;
        ColumnaLineas("Tipo", "Tipo");
        ColumnaLineas("Descripcion", "Descripción");
        ColumnaLineas("Cantidad", "Cant.");
        ColumnaLineas("PrecioUnitario", "Precio");
        ColumnaLineas("Importe", "Importe");
        dgvLineas.Columns[3].DefaultCellStyle.Format = "N2";
        dgvLineas.Columns[4].DefaultCellStyle.Format = "N2";
    }

    private void ColumnaLineas(string propiedad, string titulo) =>
        dgvLineas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = propiedad, HeaderText = titulo });

    private void ArmarPantalla()
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { txtBuscar, cmbFiltroEstado, btnBuscar });

        var ficha = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 490,
            Padding = new Padding(10),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        ficha.Controls.Add(lblCabecera);
        Campo(ficha, "Vehículo *", cmbVehiculo);
        Campo(ficha, "Kilometraje de ingreso *", numKm);
        Campo(ficha, "ID del mecánico (0 = sin asignar)", numMecanico);
        Campo(ficha, "Problema reportado *", txtProblema);

        ficha.Controls.Add(new Label { Text = "Servicios y repuestos de la orden", AutoSize = true, Margin = new Padding(3, 10, 3, 3) });
        var agregar = new FlowLayoutPanel { AutoSize = true };
        agregar.Controls.AddRange(new Control[] { cmbTipo, cmbItem, numCantidad, btnAgregar });
        ficha.Controls.Add(agregar);
        ficha.Controls.Add(dgvLineas);
        ficha.Controls.Add(btnQuitar);
        ficha.Controls.Add(lblTotales);

        var botones1 = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 8, 0, 0) };
        botones1.Controls.AddRange(new Control[] { btnNuevo, btnGuardar });
        ficha.Controls.Add(botones1);

        var botones2 = new FlowLayoutPanel { AutoSize = true };
        botones2.Controls.AddRange(new Control[] { btnEstado, btnCancelarOrden });
        ficha.Controls.Add(botones2);

        // El control Fill se agrega primero para que no quede tapado
        Controls.Add(dgvOrdenes);
        Controls.Add(ficha);
        Controls.Add(barra);
    }

    private static void Campo(Control panel, string etiqueta, Control control)
    {
        control.Width = 440;
        panel.Controls.Add(new Label { Text = etiqueta, AutoSize = true });
        panel.Controls.Add(control);
    }

    

    private async Task CargarCatalogos()
    {
        await Ejecutar(async () =>
        {
            var vehiculos = await api.Obtener<List<Vehiculo>>("vehiculos") ?? new List<Vehiculo>();
            servicios = await api.Obtener<List<ServicioTaller>>("servicios") ?? new List<ServicioTaller>();
            repuestos = await api.Obtener<List<Repuesto>>("repuestos") ?? new List<Repuesto>();

            cmbVehiculo.DisplayMember = nameof(OpcionVehiculo.Texto);
            cmbVehiculo.ValueMember = nameof(OpcionVehiculo.Id);
            cmbVehiculo.DataSource = vehiculos
                .Where(v => v.Activo)
                .Select(v => new OpcionVehiculo(v.Id, $"{v.Placa} · {v.Marca} {v.Modelo}", v.KmActual))
                .ToList();

            LlenarItems();
        });
    }

    private void LlenarItems()
    {
        bool esServicio = cmbTipo.SelectedIndex <= 0;

        List<OpcionItem> opciones = esServicio
            ? servicios
                .Where(s => s.Activo)
                .Select(s => new OpcionItem(s.Id, $"{s.Nombre} · B/. {s.CalcularPrecioVenta():N2}", s.Nombre, s.CalcularPrecioVenta()))
                .ToList()
            : repuestos
                .Where(r => r.Activo)
                .Select(r => new OpcionItem(r.Id, $"{r.Nombre} · B/. {r.CalcularPrecioVenta():N2} · stock {r.Stock}", r.Nombre, r.CalcularPrecioVenta()))
                .ToList();

        cmbItem.DisplayMember = nameof(OpcionItem.Texto);
        cmbItem.ValueMember = nameof(OpcionItem.Id);
        cmbItem.DataSource = opciones;
    }

    private async Task CargarLista()
    {
        await Ejecutar(async () =>
        {
            var partes = new List<string>();
            if (cmbFiltroEstado.SelectedIndex > 0)
                partes.Add($"estado={Uri.EscapeDataString(cmbFiltroEstado.Text)}");

            string q = txtBuscar.Text.Trim();
            if (q.Length > 0)
                partes.Add($"q={Uri.EscapeDataString(q)}");

            string ruta = partes.Count == 0 ? "ordenes" : "ordenes?" + string.Join("&", partes);
            dgvOrdenes.DataSource = await api.Obtener<List<OrdenTrabajo>>(ruta) ?? new List<OrdenTrabajo>();
            dgvOrdenes.ClearSelection();
        });
    }

    private async Task CargarDetalle(int id)
    {
        var orden = await api.Obtener<OrdenTrabajo>($"ordenes/{id}");
        if (orden is not null)
            MostrarOrden(orden);
    }

    private async Task Seleccionar(int fila)
    {
        if (fila < 0 || dgvOrdenes.Rows[fila].DataBoundItem is not OrdenTrabajo resumen) return;
        await Ejecutar(async () => await CargarDetalle(resumen.Id));
    }

    

    private void Resaltar()
    {
        foreach (DataGridViewRow fila in dgvOrdenes.Rows)
        {
            if (fila.DataBoundItem is not OrdenTrabajo o) continue;

            Color color = o.Estado switch
            {
                EstadoOrden.EN_REPARACION => Color.FromArgb(255, 224, 130),
                EstadoOrden.LISTA => Color.FromArgb(187, 222, 251),
                EstadoOrden.ENTREGADA => Color.FromArgb(200, 230, 201),
                EstadoOrden.CANCELADA => Color.FromArgb(224, 224, 224),
                _ => Color.Empty
            };

            if (color != Color.Empty)
                fila.DefaultCellStyle.BackColor = color;
        }
    }

    private void Nueva()
    {
        ordenActual = null;
        lineas = new List<DetalleOrden>();
        lblCabecera.Text = "Orden nueva";
        if (cmbVehiculo.Items.Count > 0) cmbVehiculo.SelectedIndex = 0;
        PrellenarKm();
        numMecanico.Value = 0;
        txtProblema.Clear();
        numCantidad.Value = 1;
        RefrescarLineas();
        MostrarTotales(null);
        dgvOrdenes.ClearSelection();
        AplicarPermisos();
        txtProblema.Focus();
    }

    private void MostrarOrden(OrdenTrabajo orden)
    {
        ordenActual = orden; // primero, para que PrellenarKm no pise el km de una orden existente
        lineas = new List<DetalleOrden>(orden.Lineas);

        cmbVehiculo.SelectedValue = orden.VehiculoId;
        numKm.Value = Math.Clamp((decimal)orden.KmIngreso, numKm.Minimum, numKm.Maximum);
        numMecanico.Value = Math.Clamp((decimal)(orden.MecanicoId ?? 0), numMecanico.Minimum, numMecanico.Maximum);
        txtProblema.Text = orden.Problema;

        string cliente = string.IsNullOrWhiteSpace(orden.ClienteNombre) ? "" : $" · {orden.ClienteNombre}";
        lblCabecera.Text = $"Orden #{orden.Id} · {orden.Placa}{cliente} · {orden.Estado}";

        RefrescarLineas();
        MostrarTotales(orden);
        AplicarPermisos();
    }

    private void PrellenarKm()
    {
        if (ordenActual is null && cmbVehiculo.SelectedItem is OpcionVehiculo v)
            numKm.Value = Math.Clamp((decimal)v.KmActual, numKm.Minimum, numKm.Maximum);
    }

    private static bool EsFinal(EstadoOrden estado) =>
        estado == EstadoOrden.ENTREGADA || estado == EstadoOrden.CANCELADA;

    // Siguiente paso del flujo RECIBIDA → EN_REPARACION → LISTA → ENTREGADA (null = no hay más)
    private static EstadoOrden? SiguienteEstado(EstadoOrden estado)
    {
        if (estado == EstadoOrden.RECIBIDA) return EstadoOrden.EN_REPARACION;
        if (estado == EstadoOrden.EN_REPARACION) return EstadoOrden.LISTA;
        if (estado == EstadoOrden.LISTA) return EstadoOrden.ENTREGADA;
        return null;
    }

    private void AplicarPermisos()
    {
        bool cerrada = ordenActual is not null && EsFinal(ordenActual.Estado);
        bool editable = !cerrada;

        cmbVehiculo.Enabled = editable && ordenActual is null; // el vehículo de una orden creada no cambia
        numKm.Enabled = editable;
        numMecanico.Enabled = editable;
        txtProblema.ReadOnly = !editable;
        cmbTipo.Enabled = editable;
        cmbItem.Enabled = editable;
        numCantidad.Enabled = editable;
        btnAgregar.Enabled = editable;
        btnQuitar.Enabled = editable;

        btnNuevo.Visible = SesionUsuario.TienePermiso("ordenes.crear");
        btnGuardar.Visible = editable && SesionUsuario.TienePermiso(ordenActual is null ? "ordenes.crear" : "ordenes.editar");

        EstadoOrden? siguiente = ordenActual is null ? null : SiguienteEstado(ordenActual.Estado);
        btnEstado.Visible = siguiente.HasValue && SesionUsuario.TienePermiso("ordenes.cambiar_estado");
        if (siguiente.HasValue)
            btnEstado.Text = siguiente.Value == EstadoOrden.ENTREGADA ? "Entregar al cliente" : $"Pasar a {siguiente.Value}";

        btnCancelarOrden.Visible = ordenActual is not null && editable && SesionUsuario.TienePermiso("ordenes.cancelar");
    }

    

    private void AgregarLinea()
    {
        if (cmbItem.SelectedItem is not OpcionItem item)
        {
            Validador.MostrarError("Elige un servicio o un repuesto del catálogo.");
            return;
        }

        bool esServicio = cmbTipo.SelectedIndex <= 0;
        int cantidad = (int)numCantidad.Value;

        // Si ya está en la orden, se suma la cantidad en la misma línea
        DetalleOrden? existente = lineas.FirstOrDefault(l => esServicio ? l.ServicioId == item.Id : l.RepuestoId == item.Id);
        if (existente is not null)
        {
            existente.Cantidad += cantidad;
        }
        else
        {
            lineas.Add(new DetalleOrden
            {
                ServicioId = esServicio ? item.Id : (int?)null,
                RepuestoId = esServicio ? (int?)null : item.Id,
                Descripcion = item.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = item.Precio
            });
        }

        numCantidad.Value = 1;
        RefrescarLineas();
        MostrarTotales(null);
    }

    private void QuitarLinea()
    {
        if (dgvLineas.SelectedRows.Count == 0)
        {
            Validador.MostrarError("Selecciona la línea que quieres quitar.");
            return;
        }

        int indice = dgvLineas.SelectedRows[0].Index;
        if (indice < 0 || indice >= lineas.Count) return;

        lineas.RemoveAt(indice);
        RefrescarLineas();
        MostrarTotales(null);
    }

    private void RefrescarLineas()
    {
        dgvLineas.DataSource = lineas
            .Select(l => new LineaVista(
                l.ServicioId.HasValue ? "Servicio" : "Repuesto",
                l.Descripcion,
                l.Cantidad,
                l.PrecioUnitario,
                l.Cantidad * l.PrecioUnitario))
            .ToList();
        dgvLineas.ClearSelection();
    }

    // Con la orden recién cargada o guardada se muestran los totales oficiales de la API;
    // mientras se editan las líneas, un estimado (el oficial se calcula al guardar).
    private void MostrarTotales(OrdenTrabajo? oficial)
    {
        if (oficial is not null)
        {
            lblTotales.Text = $"Subtotal: B/. {oficial.Subtotal:N2}   ITBMS: B/. {oficial.Itbms:N2}{Environment.NewLine}TOTAL: B/. {oficial.Total:N2}";
            return;
        }

        decimal subtotal = lineas.Sum(l => l.Cantidad * l.PrecioUnitario);
        decimal itbms = Math.Round(subtotal * 0.07m, 2, MidpointRounding.AwayFromZero);
        lblTotales.Text = $"Subtotal: B/. {subtotal:N2}   ITBMS (7 %, estimado): B/. {itbms:N2}{Environment.NewLine}TOTAL estimado: B/. {subtotal + itbms:N2}";
    }

    

    private async Task Guardar()
    {
        int vehiculoId = ordenActual?.VehiculoId ?? 0;
        if (ordenActual is null)
        {
            if (cmbVehiculo.SelectedValue is not int elegido)
            {
                Validador.MostrarError("Selecciona el vehículo de la orden.");
                return;
            }
            vehiculoId = elegido;
        }

        if (!Validador.EsTextoRequerido(txtProblema.Text, "Problema reportado", out string mensaje))
        {
            Validador.MostrarError(mensaje);
            return;
        }

        // Al servidor solo van los ids y la cantidad: el precio lo congela la API con el del catálogo
        var orden = new OrdenTrabajo
        {
            VehiculoId = vehiculoId,
            MecanicoId = numMecanico.Value == 0 ? null : (int)numMecanico.Value,
            KmIngreso = (int)numKm.Value,
            Problema = txtProblema.Text.Trim(),
            Lineas = lineas
                .Select(l => new DetalleOrden
                {
                    ServicioId = l.ServicioId,
                    RepuestoId = l.RepuestoId,
                    Descripcion = l.Descripcion,
                    Cantidad = l.Cantidad
                })
                .ToList()
        };

        await Ejecutar(async () =>
        {
            if (ordenActual is null)
            {
                var creada = await api.Enviar<OrdenTrabajo, OrdenTrabajo>(HttpMethod.Post, "ordenes", orden);
                Validador.MostrarInfo(creada is null ? "Orden creada." : $"Orden #{creada.Id} creada.");
                if (creada is not null)
                    await CargarDetalle(creada.Id);
            }
            else
            {
                int id = ordenActual.Id;
                await api.EjecutarSinContenido(HttpMethod.Put, $"ordenes/{id}", orden);
                Validador.MostrarInfo("Orden actualizada.");
                await CargarDetalle(id);
            }

            await CargarLista();
        });
    }

    private async Task AvanzarEstado()
    {
        if (ordenActual is null) return;
        EstadoOrden? siguiente = SiguienteEstado(ordenActual.Estado);
        if (!siguiente.HasValue) return;

        int id = ordenActual.Id;
        string pregunta = siguiente.Value == EstadoOrden.ENTREGADA
            ? $"Al entregar la orden #{id} se descuenta el stock de los repuestos y se programa el próximo mantenimiento del vehículo.\n\n¿Continuar?"
            : $"¿Pasar la orden #{id} a {siguiente.Value}?";

        if (MessageBox.Show(pregunta, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        // 409 si el salto no es válido o si falta stock: la API devuelve el motivo y no cambia nada
        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Patch, $"ordenes/{id}/estado", new CambiarEstadoDto(siguiente.Value));
            await CargarDetalle(id);
            await CargarLista();
        });
    }

    private async Task CancelarOrden()
    {
        if (ordenActual is null) return;

        int id = ordenActual.Id;
        if (MessageBox.Show($"¿Cancelar la orden #{id}? Ya no se podrá modificar.", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await Ejecutar(async () =>
        {
            await api.EjecutarSinContenido(HttpMethod.Delete, $"ordenes/{id}");
            await CargarDetalle(id);
            await CargarLista();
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
}
