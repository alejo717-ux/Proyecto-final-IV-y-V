using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Clientes;

namespace AutoTaller.Desktop.Formularios;

// CRUD de vehículos. Las filas amarillas tienen mantenimiento próximo. 
public sealed partial class FrmVehiculos : Form
{
    private readonly ConsumidorApi api = new();

    private readonly HashSet<int> idsProximos = new();
    private sealed record OpcionCliente(int Id, string Nombre);

    private ValidacionFormulario validacion = null!; // se crea en ConfigurarValidacion()

    private int idActual; // 0 = registro nuevo
    private int kmRegistrado; // km guardado del vehículo seleccionado: no puede bajar (la API responde 422)

    public FrmVehiculos()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false; // las columnas se definen en el diseñador
        numAnio.Maximum = DateTime.Today.Year + 1;           // depende de la fecha: no se puede fijar en el diseñador
        dtpProx.MaxDate = DateTime.Today.AddYears(10);
        ConfigurarValidacion();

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

    // Filtros de teclado e íconos de error. Las reglas completas se revisan al guardar (ReglasCampos).
    private void ConfigurarValidacion()
    {
        validacion = new ValidacionFormulario(this);
        validacion.LimpiarAlEditar(cmbCliente, txtPlaca, txtMarca, txtModelo, txtColor, numAnio, numKm, numProxKm);

        txtPlaca.KeyPress += (_, e) => FiltrosTeclado.Codigo(e);
        txtMarca.KeyPress += (_, e) => FiltrosTeclado.TextoLibre(e);
        txtModelo.KeyPress += (_, e) => FiltrosTeclado.TextoLibre(e);
        txtColor.KeyPress += (_, e) => FiltrosTeclado.NombrePersona(e);
    }

    // NumericUpDown lanza excepción si el valor sale de su rango: se ajusta al límite en vez de fallar
    private static void Poner(NumericUpDown control, decimal valor) =>
        control.Value = Math.Clamp(valor, control.Minimum, control.Maximum);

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
        Poner(numAnio, v.Anio);
        Poner(numKm, v.KmActual);
        Poner(numProxKm, v.ProxMantKm ?? 0);
        kmRegistrado = v.KmActual;

        DateTime fecha = v.ProxMantFecha ?? DateTime.Today;
        dtpProx.Value = fecha < dtpProx.MinDate ? dtpProx.MinDate : fecha > dtpProx.MaxDate ? dtpProx.MaxDate : fecha;
        dtpProx.Checked = v.ProxMantFecha.HasValue;
        AplicarPermisos();
    }

    private void Limpiar()
    {
        idActual = 0;
        kmRegistrado = 0;
        validacion.Reiniciar();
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
        int anio = (int)numAnio.Value;
        int anioMaximo = DateTime.Today.Year + 1;
        int km = (int)numKm.Value;
        int proxKm = (int)numProxKm.Value;

        validacion.Reiniciar();
        validacion.Revisar(cmbCliente, cmbCliente.SelectedValue is int ? null : "Selecciona el cliente dueño del vehículo.");
        validacion.Revisar(txtPlaca, ReglasCampos.Placa(txtPlaca.Text));
        validacion.Revisar(txtMarca, ReglasCampos.Marca(txtMarca.Text));
        validacion.Revisar(txtModelo, ReglasCampos.Modelo(txtModelo.Text));
        validacion.Revisar(txtColor, ReglasCampos.Color(txtColor.Text));
        validacion.Revisar(numAnio, anio < 1950 || anio > anioMaximo ? $"El año debe estar entre 1950 y {anioMaximo}." : null);
        validacion.Revisar(numKm, idActual != 0 && km < kmRegistrado
            ? $"El kilometraje no puede ser menor al registrado ({kmRegistrado:N0} km)."
            : null);

        if (!validacion.EsValido)
        {
            validacion.MostrarErrores();
            return;
        }

        // Estos casos son posibles (un mantenimiento vencido), así que se pide confirmar en vez de bloquear
        var avisos = new List<string>();
        if (dtpProx.Checked && dtpProx.Value.Date < DateTime.Today)
            avisos.Add($"La fecha del próximo mantenimiento ({dtpProx.Value:dd/MM/yyyy}) ya pasó.");
        if (proxKm > 0 && proxKm <= km)
            avisos.Add($"El próximo mantenimiento ({proxKm:N0} km) ya fue superado por el kilometraje actual ({km:N0} km).");

        if (avisos.Count > 0 && MessageBox.Show(
                string.Join(Environment.NewLine, avisos) + Environment.NewLine + Environment.NewLine + "¿Guardar de todos modos?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var vehiculo = new Vehiculo
        {
            Id = idActual,
            ClienteId = (int)cmbCliente.SelectedValue!,
            Placa = ReglasCampos.Limpiar(txtPlaca.Text).ToUpperInvariant(),
            Marca = ReglasCampos.Limpiar(txtMarca.Text),
            Modelo = ReglasCampos.Limpiar(txtModelo.Text),
            Color = TextoONulo(txtColor),
            Anio = anio,
            KmActual = km,
            ProxMantFecha = dtpProx.Checked ? dtpProx.Value.Date : null,
            ProxMantKm = proxKm == 0 ? null : proxKm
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

    private static string? TextoONulo(TextBox caja)
    {
        string texto = ReglasCampos.Limpiar(caja.Text);
        return texto.Length == 0 ? null : texto;
    }
}
