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
