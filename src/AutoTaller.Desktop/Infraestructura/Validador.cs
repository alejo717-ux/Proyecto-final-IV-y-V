namespace AutoTaller.Desktop.Infraestructura;

public static class Validador
{
    public static bool EsTextoRequerido(string? valor, string campo, out string mensaje)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            mensaje = $"El campo '{campo}' es obligatorio.";
            return false;
        }
        mensaje = string.Empty;
        return true;
    }

    public static bool TryParseEnteroPositivo(string? texto, string campo, out int resultado, out string mensaje)
    {
        if (!int.TryParse(texto?.Trim(), out resultado) || resultado <= 0)
        {
            resultado = 0;
            mensaje = $"El campo '{campo}' debe ser un número entero mayor que cero.";
            return false;
        }
        mensaje = string.Empty;
        return true;
    }

    public static bool TryParseDecimalNoNegativo(string? texto, string campo, out decimal resultado, out string mensaje)
    {
        if (!decimal.TryParse(texto?.Trim(), out resultado) || resultado < 0)
        {
            resultado = 0m;
            mensaje = $"El campo '{campo}' debe ser un monto numérico igual o mayor que cero.";
            return false;
        }
        mensaje = string.Empty;
        return true;
    }

    public static void RestringirSoloDigitos(KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    public static void MostrarError(string mensaje, string titulo = "Validación") =>
        MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void MostrarInfo(string mensaje, string titulo = "AutoTaller Pro") =>
        MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
}
