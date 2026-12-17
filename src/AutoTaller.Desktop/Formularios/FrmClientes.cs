using AutoTaller.Desktop.Infraestructura;
using AutoTaller.Entidades.Clientes;

namespace AutoTaller.Desktop.Formularios;

// CRUD de clientes contra la API. 
public sealed partial class FrmClientes : Form
{
    private readonly ConsumidorApi api = new();

    private ValidacionFormulario validacion = null!; // se crea en ConfigurarValidacion()

    private int idActual; // 0 = registro nuevo

    // Un RUC identifica a una empresa: su nombre admite números y signos que el de una persona no
    private bool EsEmpresa => (cmbTipo.SelectedItem as string) == "RUC";

    public FrmClientes()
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
        validacion.LimpiarAlEditar(cmbTipo, txtDocumento, txtNombre, txtApellido, txtTelefono, txtCorreo, txtDireccion);

        txtDocumento.KeyPress += (_, e) => FiltrosTeclado.Documento(e);
        txtNombre.KeyPress += (_, e) =>
        {
            if (EsEmpresa) FiltrosTeclado.NombreEmpresa(e);
            else FiltrosTeclado.NombrePersona(e);
        };
        txtApellido.KeyPress += (_, e) => FiltrosTeclado.NombrePersona(e);
        txtTelefono.KeyPress += (_, e) => FiltrosTeclado.Telefono(e);
        txtCorreo.KeyPress += (_, e) => FiltrosTeclado.Correo(e);
        txtDireccion.KeyPress += (_, e) => FiltrosTeclado.TextoLibre(e);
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
        validacion.Reiniciar();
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
        string tipo = cmbTipo.SelectedItem?.ToString() ?? string.Empty;

        validacion.Reiniciar();
        validacion.Revisar(txtDocumento, ReglasCampos.Documento(tipo, txtDocumento.Text));
        validacion.Revisar(txtNombre, ReglasCampos.Nombre(txtNombre.Text, EsEmpresa));
        validacion.Revisar(txtApellido, ReglasCampos.Apellido(txtApellido.Text));
        validacion.Revisar(txtTelefono, ReglasCampos.Telefono(txtTelefono.Text));
        validacion.Revisar(txtCorreo, ReglasCampos.Correo(txtCorreo.Text));
        validacion.Revisar(txtDireccion, ReglasCampos.Direccion(txtDireccion.Text));

        if (!validacion.EsValido)
        {
            validacion.MostrarErrores();
            return;
        }

        var cliente = new Cliente
        {
            Id = idActual,
            TipoDocumento = tipo,
            NumeroDocumento = ReglasCampos.Limpiar(txtDocumento.Text).ToUpperInvariant(),
            Nombre = ReglasCampos.Limpiar(txtNombre.Text),
            Apellido = TextoONulo(txtApellido),
            Telefono = ReglasCampos.Limpiar(txtTelefono.Text),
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

    private static string? TextoONulo(TextBox caja)
    {
        string texto = ReglasCampos.Limpiar(caja.Text);
        return texto.Length == 0 ? null : texto;
    }
}
