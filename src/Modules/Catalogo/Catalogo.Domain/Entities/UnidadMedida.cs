using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class UnidadMedida : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string Abreviatura { get; private set; } = default!;

    private UnidadMedida() { }
    public static UnidadMedida Crear(int id, int idInterno, string nombre, string abreviatura)
        => new() { Id = id, IdInterno = idInterno, Nombre = nombre, Abreviatura = abreviatura };
}
