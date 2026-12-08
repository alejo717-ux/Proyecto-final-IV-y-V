namespace AutoTaller.Negocio.Excepciones;

public abstract class ExcepcionNegocio : Exception
{
    public int CodigoHttp { get; }
    public string? CodigoError { get; }

    protected ExcepcionNegocio(string mensaje, int codigoHttp, string? codigoError = null)
        : base(mensaje)
    {
        CodigoHttp = codigoHttp;
        CodigoError = codigoError;
    }
}

public sealed class NoEncontradaException : ExcepcionNegocio
{
    public NoEncontradaException(string mensaje = "Recurso no encontrado.")
        : base(mensaje, 404, "NO_ENCONTRADO") { }
}

public sealed class ConflictoException : ExcepcionNegocio
{
    public ConflictoException(string mensaje, string? codigoError = "CONFLICTO")
        : base(mensaje, 409, codigoError) { }
}

public sealed class ValidacionException : ExcepcionNegocio
{
    public Dictionary<string, string[]> Errores { get; }

    public ValidacionException(string mensaje, Dictionary<string, string[]>? errores = null)
        : base(mensaje, 422, "VALIDACION")
    {
        Errores = errores ?? new Dictionary<string, string[]>();
    }
}

public sealed class NoAutorizadoException : ExcepcionNegocio
{
    public NoAutorizadoException(string mensaje = "No autorizado.", int codigoHttp = 401)
        : base(mensaje, codigoHttp, codigoHttp == 403 ? "PROHIBIDO" : "NO_AUTORIZADO") { }
}
