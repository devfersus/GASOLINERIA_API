using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Marca : Entity<int>
{
    public string Nombre { get; private set; } = default!;
    private Marca() { }
    public static Marca Crear(int id, string nombre) => new() { Id = id, Nombre = nombre };
}
