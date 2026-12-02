namespace AutoTaller.Negocio.Excepciones;

public sealed class ConflictoException : ExcepcionNegocio
{
    public ConflictoException(string mensaje, string? codigoError = "CONFLICTO")
        : base(mensaje, 409, codigoError) { }
}
