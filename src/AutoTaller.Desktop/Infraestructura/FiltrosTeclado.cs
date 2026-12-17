namespace AutoTaller.Desktop.Infraestructura;

// Impiden escribir caracteres que el campo nunca va a aceptar (se usan en el evento KeyPress).
// Pegar texto con Ctrl+V no pasa por aquí: ReglasCampos lo revisa al guardar.
public static class FiltrosTeclado
{
    public static void NombrePersona(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsLetter(c) || c is ' ' or '\'' or '.' or '-');

    public static void NombreEmpresa(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsLetterOrDigit(c) || c is ' ' or '&' or '.' or ',' or '\'' or '-');

    public static void Telefono(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsAsciiDigit(c) || c is ' ' or '+' or '(' or ')' or '-');

    public static void Correo(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '%' or '+' or '-' or '@');

    // Cédula, RUC y pasaporte: letras, números, guion y espacio (para "DV 12")
    public static void Documento(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsAsciiLetterOrDigit(c) || c is '-' or ' ');

    // Placa y código de servicio
    public static void Codigo(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');

    public static void TextoLibre(KeyPressEventArgs e) =>
        Permitir(e, c => char.IsLetterOrDigit(c) || " .,;:#°ºª&'\"()/-".Contains(c));

    private static void Permitir(KeyPressEventArgs e, Func<char, bool> esValido)
    {
        if (!char.IsControl(e.KeyChar) && !esValido(e.KeyChar))
            e.Handled = true;
    }
}
