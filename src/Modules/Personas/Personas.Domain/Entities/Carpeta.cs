using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Carpeta : Entity<int>
{
    public string Nombre { get; private set; } = default!;
    public int? ResponsableId { get; private set; }
    public int? ClienteId { get; private set; }
    public bool Activo { get; private set; }

    private Carpeta() { }

    public static Carpeta Crear(int id, string nombre, int? responsableId, int? clienteId)
        => new() { Id = id, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   ResponsableId = responsableId, ClienteId = clienteId, Activo = true };

    public void Actualizar(string nombre, int? responsableId, bool activo)
    { Nombre = nombre; ResponsableId = responsableId; Activo = activo; }
}
