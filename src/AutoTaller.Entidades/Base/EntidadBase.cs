namespace AutoTaller.Entidades.Base;

public abstract class EntidadBase : IActivable
{
    public int Id { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public int Version { get; set; } = 1;
}
