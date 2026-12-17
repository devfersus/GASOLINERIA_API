using Almacen.SharedKernel;

namespace Seguridad.Domain.Perfiles;

public sealed class Perfil : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;

    private Perfil() { }

    public static Perfil Crear(int id, int idInterno, string nombre)
        => new() { Id = id, IdInterno = idInterno, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)) };

    public void Actualizar(string nombre)
        => Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
}
