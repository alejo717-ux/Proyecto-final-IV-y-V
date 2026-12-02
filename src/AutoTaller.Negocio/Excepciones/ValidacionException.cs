namespace AutoTaller.Negocio.Excepciones;

public sealed class ValidacionException : ExcepcionNegocio
{
    public Dictionary<string, string[]> Errores { get; }

    public ValidacionException(string mensaje, Dictionary<string, string[]>? errores = null)
        : base(mensaje, 422, "VALIDACION")
    {
        Errores = errores ?? new Dictionary<string, string[]>();
    }
}
