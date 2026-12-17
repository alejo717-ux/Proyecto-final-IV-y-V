using System.Text.RegularExpressions;

namespace AutoTaller.Desktop.Infraestructura;

// Reglas de formato de los formularios de Recepción (clientes, vehículos y servicios).
// Cada método devuelve el mensaje de error, o null si el valor es válido.
// La API solo revisa vacío y largo; aquí además se revisa el formato, con los mismos máximos que las columnas.
public static class ReglasCampos
{
    private const RegexOptions Opciones = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled;

    private static readonly Regex Espacios = new(@"\s+", RegexOptions.Compiled);

    // Cédula panameña: 8-123-456, PE-12-345, E-8-123456, 8-AV-123-456
    private static readonly Regex Cedula = new(@"^(?:[0-9]{1,2}|PE|E|N)-(?:AV-|PI-)?[0-9]{1,4}-[0-9]{1,6}$", Opciones);
    // RUC: grupos de letras o números separados por guion, con dígito verificador opcional (DV 12)
    private static readonly Regex Ruc = new(@"^[0-9A-Z]{1,15}(?:-[0-9A-Z]{1,15}){1,4}(?: DV ?[0-9]{1,2})?$", Opciones);
    private static readonly Regex Pasaporte = new(@"^(?=.*[0-9])[0-9A-Z]{5,20}$", Opciones);

    private static readonly Regex NombrePersona = new(@"^\p{L}[\p{L} '.\-]*$", Opciones);
    private static readonly Regex NombreEmpresa = new(@"^[\p{L}0-9][\p{L}0-9 &.,'\-]*$", Opciones);
    private static readonly Regex TelefonoPatron = new(@"^\+?[0-9][0-9 ()\-]*$", Opciones);
    private static readonly Regex CorreoPatron = new(@"^[A-Z0-9._%+\-]+@[A-Z0-9\-]+(?:\.[A-Z0-9\-]+)*\.[A-Z]{2,}$", Opciones);
    private static readonly Regex TextoLibre = new(@"^[\p{L}0-9][\p{L}0-9 .,;:#°ºª&'""()/\-]*$", Opciones);

    // Placa: AB-1234, ABC1234 o solo números (123456)
    private static readonly Regex PlacaPatron = new(@"^(?:[A-Z]{2,3}-?[0-9]{3,5}|[0-9]{5,7})$", Opciones);
    private static readonly Regex MarcaPatron = new(@"^\p{L}[\p{L}0-9 .\-]*$", Opciones);
    private static readonly Regex ModeloPatron = new(@"^[\p{L}0-9][\p{L}0-9 .\-/]*$", Opciones);
    private static readonly Regex ColorPatron = new(@"^\p{L}[\p{L} \-/]*$", Opciones);

    private static readonly Regex CodigoPatron = new(@"^[A-Z0-9][A-Z0-9_\-]{2,19}$", Opciones);
    private static readonly Regex NombreServicioPatron = new(@"^[\p{L}0-9][\p{L}0-9 .,\-/()&]*$", Opciones);

    // Quita espacios al inicio y al final y junta los espacios repetidos
    public static string Limpiar(string? texto) =>
        Espacios.Replace((texto ?? string.Empty).Trim(), " ");

    // ---------- Clientes ----------

    public static string? Documento(string? tipo, string? valor)
    {
        string v = Limpiar(valor);
        if (v.Length == 0) return "El número de documento es obligatorio.";
        if (v.Length > 25) return "El número de documento no puede superar 25 caracteres.";

        return tipo switch
        {
            "CEDULA" => Cedula.IsMatch(v) ? null : "La cédula no tiene un formato válido. Ejemplo: 8-123-456.",
            "RUC" => Ruc.IsMatch(v) ? null : "El RUC no tiene un formato válido. Ejemplo: 155-678-90.",
            "PASAPORTE" => Pasaporte.IsMatch(v) ? null : "El pasaporte debe tener de 5 a 20 letras o números, con al menos un número. Ejemplo: P1234567.",
            _ => "Selecciona el tipo de documento."
        };
    }

    public static string? Nombre(string? valor, bool esEmpresa) => esEmpresa
        ? Texto(valor, "El nombre de la empresa", 3, 80, true, NombreEmpresa, "letras, números, espacios y los signos & . , ' -", 2)
        : Texto(valor, "El nombre", 2, 80, true, NombrePersona, "letras, espacios y los signos . ' -", 2);

    public static string? Apellido(string? valor) =>
        Texto(valor, "El apellido", 2, 80, false, NombrePersona, "letras, espacios y los signos . ' -", 2);

    public static string? Telefono(string? valor)
    {
        string v = Limpiar(valor);
        if (v.Length == 0) return "El teléfono es obligatorio.";
        if (v.Length > 20) return "El teléfono no puede superar 20 caracteres.";

        int digitos = v.Count(char.IsAsciiDigit);
        if (!TelefonoPatron.IsMatch(v) || digitos < 7 || digitos > 15)
            return "El teléfono debe tener de 7 a 15 dígitos y solo admite números, espacios, + ( ) y -. Ejemplo: 6001-1111.";
        return null;
    }

    public static string? Correo(string? valor)
    {
        string v = (valor ?? string.Empty).Trim();
        if (v.Length == 0) return null; // es opcional
        if (v.Length > 120) return "El correo no puede superar 120 caracteres.";
        if (v.Contains("..") || !CorreoPatron.IsMatch(v))
            return "El correo no tiene un formato válido. Ejemplo: nombre@correo.com.";
        return null;
    }

    public static string? Direccion(string? valor) =>
        Texto(valor, "La dirección", 5, 200, false, TextoLibre, "letras, números, espacios y los signos . , ; : # & ' ( ) / -", 3);

    // ---------- Vehículos ----------

    public static string? Placa(string? valor)
    {
        string v = Limpiar(valor);
        if (v.Length == 0) return "La placa es obligatoria.";
        if (v.Length > 10) return "La placa no puede superar 10 caracteres.";
        if (!PlacaPatron.IsMatch(v)) return "La placa no tiene un formato válido. Ejemplo: AB-1234.";
        return null;
    }

    public static string? Marca(string? valor) =>
        Texto(valor, "La marca", 2, 40, true, MarcaPatron, "letras, números, espacios, punto y guion", 2);

    public static string? Modelo(string? valor) =>
        Texto(valor, "El modelo", 1, 40, true, ModeloPatron, "letras, números, espacios y los signos . - /", 1);

    public static string? Color(string? valor) =>
        Texto(valor, "El color", 3, 30, false, ColorPatron, "letras, espacios, guion y /", 3);

    // ---------- Servicios ----------

    public static string? CodigoServicio(string? valor) =>
        Texto(valor, "El código", 3, 20, true, CodigoPatron, "letras, números, guion y guion bajo, sin espacios. Ejemplo: SRV-001", 0);

    public static string? NombreServicio(string? valor) =>
        Texto(valor, "El nombre del servicio", 3, 100, true, NombreServicioPatron, "letras, números, espacios y los signos . , - / ( ) &", 3);

    public static string? Descripcion(string? valor) =>
        Texto(valor, "La descripción", 5, 250, false, TextoLibre, "letras, números, espacios y los signos . , ; : # & ' ( ) / -", 3);

    // ---------- Común ----------

    private static string? Texto(
        string? valor, string etiqueta, int minimo, int maximo, bool obligatorio,
        Regex patron, string permitido, int letrasMinimas)
    {
        string v = Limpiar(valor);
        if (v.Length == 0)
            return obligatorio ? $"{etiqueta} es obligatorio." : null;

        if (v.Length < minimo) return $"{etiqueta} debe tener al menos {minimo} caracteres.";
        if (v.Length > maximo) return $"{etiqueta} no puede superar {maximo} caracteres.";
        if (!patron.IsMatch(v)) return $"{etiqueta} solo admite {permitido}.";
        if (v.Count(char.IsLetter) < letrasMinimas) return $"{etiqueta} debe incluir al menos {letrasMinimas} letras.";
        return null;
    }
}
