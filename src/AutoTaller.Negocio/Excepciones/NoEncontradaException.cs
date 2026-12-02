namespace AutoTaller.Negocio.Excepciones;

public sealed class NoEncontradaException : ExcepcionNegocio
{
    public NoEncontradaException(string mensaje = "Recurso no encontrado.")
        : base(mensaje, 404, "NO_ENCONTRADO") { }
}
