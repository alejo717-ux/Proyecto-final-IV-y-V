namespace AutoTaller.Desktop.Infraestructura;

// Marca con un ícono rojo cada campo inválido (ErrorProvider) y junta todos los mensajes en un solo aviso,
// para que el usuario corrija todo de una vez en lugar de ver un error por intento.
public sealed class ValidacionFormulario
{
    private readonly ErrorProvider proveedor = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly List<string> mensajes = new();
    private Control? primero;

    public ValidacionFormulario(ContainerControl contenedor)
    {
        proveedor.ContainerControl = contenedor;
    }

    public bool EsValido => mensajes.Count == 0;

    // El ícono rojo desaparece apenas el usuario vuelve a editar ese campo
    public void LimpiarAlEditar(params Control[] controles)
    {
        foreach (Control control in controles)
            control.TextChanged += (_, _) => proveedor.SetError(control, string.Empty);
    }

    public void Reiniciar()
    {
        proveedor.Clear();
        mensajes.Clear();
        primero = null;
    }

    // error = null significa que el campo es válido
    public void Revisar(Control control, string? error)
    {
        if (error is null)
        {
            proveedor.SetError(control, string.Empty);
            return;
        }

        proveedor.SetError(control, error);
        mensajes.Add(error);
        primero ??= control;
    }

    public void MostrarErrores()
    {
        Validador.MostrarError(
            string.Join(Environment.NewLine, mensajes.Select(m => "• " + m)),
            "Revisa los datos");
        primero?.Focus();
    }
}
