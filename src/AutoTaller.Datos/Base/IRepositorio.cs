namespace AutoTaller.Datos.Base;

public interface IRepositorio<T> where T : class
{
    Task<IEnumerable<T>> Listar();
    Task<T?> ObtenerPorId(int id);
    Task<int> Insertar(T entidad);
    Task<bool> Actualizar(T entidad);
    Task<bool> Eliminar(int id);
}
