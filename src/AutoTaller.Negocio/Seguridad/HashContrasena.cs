namespace AutoTaller.Negocio.Seguridad;

public static class HashContrasena
{
    private const int FactorTrabajo = 11;

    public static string Hashear(string clavePlana)
    {
        if (string.IsNullOrWhiteSpace(clavePlana))
            throw new ArgumentException("La contraseña no puede estar vacía.", nameof(clavePlana));

        return BCrypt.Net.BCrypt.HashPassword(clavePlana, FactorTrabajo);
    }

    public static bool Verificar(string clavePlana, string claveHash)
    {
        if (string.IsNullOrWhiteSpace(clavePlana) || string.IsNullOrWhiteSpace(claveHash))
            return false;

        return BCrypt.Net.BCrypt.Verify(clavePlana, claveHash);
    }
}
