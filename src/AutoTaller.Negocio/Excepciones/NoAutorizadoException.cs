namespace AutoTaller.Negocio.Excepciones;

public sealed class NoAutorizadoException : ExcepcionNegocio
{
    public NoAutorizadoException(string mensaje = "No autorizado.", int codigoHttp = 401)
        : base(mensaje, codigoHttp, codigoHttp == 403 ? "PROHIBIDO" : "NO_AUTORIZADO") { }
}
