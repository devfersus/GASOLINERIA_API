using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Ambiente : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;
    private Ambiente() { }
    public static Ambiente Crear(int id, int idInterno, string nombre)
        => new() { Id = id, IdInterno = idInterno, Nombre = nombre };
}
