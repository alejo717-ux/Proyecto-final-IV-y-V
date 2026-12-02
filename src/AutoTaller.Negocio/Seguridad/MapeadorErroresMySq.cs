using AutoTaller.Negocio.Excepciones;
using MySqlConnector;

namespace AutoTaller.Negocio.Seguridad;

public static class MapeadorErroresMySql
{
    public static Exception Mapear(MySqlException ex)
    {
        return ex.Number switch
        {
            1062 => new ConflictoException("Ya existe un registro con el mismo valor único en la base de datos.", "DUPLICADO"),
            1451 => new ConflictoException("No se puede eliminar o modificar el registro porque tiene datos asociados.", "REFERENCIA_ACTIVA"),
            1452 => new ValidacionException("Uno de los identificadores relacionados no existe."),
            4025 or 3819 => new ValidacionException("Los datos enviados no cumplen las restricciones de validación de la base de datos."),
            _ => ex
        };
    }
}
