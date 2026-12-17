using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Servicios;

namespace AutoTaller.Desktop.Formularios;

// CRUD de servicios del taller contra la API. 
public sealed partial class FrmServicios : Form
{
    private readonly ConsumidorApi api = new();

    private ValidacionFormulario validacion = null!; // se crea en ConfigurarValidacion()

    private int idActual; // 0 = registro nuevo

    public FrmServicios()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false; // las columnas se definen en el diseñador
        ConfigurarValidacion();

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

    // Filtros de teclado e íconos de error. Las reglas completas se revisan al guardar (ReglasCampos).
    private void ConfigurarValidacion()
    {
        validacion = new ValidacionFormulario(this);
        validacion.LimpiarAlEditar(txtCodigo, txtNombre, txtDescripcion, numPrecio, numKm, numMeses);

        txtCodigo.KeyPress += (_, e) => FiltrosTeclado.Codigo(e);
        txtNombre.KeyPress += (_, e) => FiltrosTeclado.TextoLibre(e);
        txtDescripcion.KeyPress += (_, e) => FiltrosTeclado.TextoLibre(e);
    }

    // NumericUpDown lanza excepción si el valor sale de su rango: se ajusta al límite en vez de fallar
    private static void Poner(NumericUpDown control, decimal valor) =>
        control.Value = Math.Clamp(valor, control.Minimum, control.Maximum);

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
        Poner(numPrecio, s.Precio);
        Poner(numKm, s.IntervaloKm ?? 0);
        Poner(numMeses, s.IntervaloMeses ?? 0);
        AplicarPermisos();
    }

    private void Limpiar()
    {
        idActual = 0;
        validacion.Reiniciar();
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
        validacion.Reiniciar();
        validacion.Revisar(txtCodigo, ReglasCampos.CodigoServicio(txtCodigo.Text));
        validacion.Revisar(txtNombre, ReglasCampos.NombreServicio(txtNombre.Text));
        validacion.Revisar(txtDescripcion, ReglasCampos.Descripcion(txtDescripcion.Text));
        validacion.Revisar(numPrecio, numPrecio.Value <= 0 ? "El precio debe ser mayor que cero." : null);

        if (!validacion.EsValido)
        {
            validacion.MostrarErrores();
            return;
        }

        var servicio = new ServicioTaller
        {
            Id = idActual,
            Codigo = ReglasCampos.Limpiar(txtCodigo.Text).ToUpperInvariant(),
            Nombre = ReglasCampos.Limpiar(txtNombre.Text),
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

    private static string? TextoONulo(TextBox caja)
    {
        string texto = ReglasCampos.Limpiar(caja.Text);
        return texto.Length == 0 ? null : texto;
    }
}
