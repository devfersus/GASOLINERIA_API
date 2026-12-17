using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Proveedor : Entity<int>
{
    public int PersonaId { get; private set; }
    public bool Activo { get; private set; }

    private Proveedor() { }

    public static Proveedor Crear(int idInterno, int personaId)
        => new() { Id = idInterno, PersonaId = personaId, Activo = true };

    public void Actualizar(bool activo)
    {
        Activo = activo;
    }
}
