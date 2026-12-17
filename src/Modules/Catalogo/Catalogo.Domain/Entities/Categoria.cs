using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Categoria : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string? Icono { get; private set; }
    public int? AmbienteId { get; private set; }
    public int? PadreId { get; private set; }

    private Categoria() { }

    public static Categoria Crear(int id, int idInterno, string nombre, string? icono, int? ambienteId, int? padreId)
        => new() { Id = id, IdInterno = idInterno, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   Icono = icono, AmbienteId = ambienteId, PadreId = padreId };

    public void Actualizar(string nombre, string? icono) { Nombre = nombre; Icono = icono; }
}
