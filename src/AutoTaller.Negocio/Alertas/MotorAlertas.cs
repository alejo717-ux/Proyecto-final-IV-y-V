using AutoTaller.Datos.Alertas;
using AutoTaller.Entidades.Alertas;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Negocio.Alertas;

/// <summary>
/// Ejecuta todas las reglas registradas (IReglaAlerta) y guarda las alertas nuevas.
/// Estructuras de datos:
///  - Queue&lt;Alerta&gt; (cola FIFO): las alertas se guardan en el orden en que llegaron.
///  - HashSet&lt;string&gt;: descarta en O(1) las claves repetidas dentro de la misma corrida.
/// La base de datos es la segunda barrera: la columna UNIQUE clave_pendiente impide
/// guardar una alerta igual a otra que sigue sin leer.
/// </summary>
public sealed class MotorAlertas
{
    private readonly IEnumerable<IReglaAlerta> reglas;
    private readonly AlertaBD alertaBD;

    public MotorAlertas(IEnumerable<IReglaAlerta> reglas, AlertaBD alertaBD)
    {
        this.reglas = reglas;
        this.alertaBD = alertaBD;
    }

    // Evalúa las reglas, guarda las nuevas y devuelve todas las no leídas.
    public async Task<IReadOnlyList<Alerta>> Ejecutar()
    {
        var cola = new Queue<Alerta>();
        var clavesVistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Productor: cada regla encola lo que encuentra (polimorfismo: misma llamada, distinta regla)
        foreach (IReglaAlerta regla in reglas)
        {
            foreach (Alerta alerta in await regla.Evaluar())
            {
                if (clavesVistas.Add(alerta.Clave))
                    cola.Enqueue(alerta);
            }
        }

        // Consumidor: se guardan en orden de llegada
        while (cola.Count > 0)
        {
            await alertaBD.InsertarSiNoExiste(cola.Dequeue());
        }

        return await alertaBD.ListarNoLeidas();
    }
}
