using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Trabajador : Entity<int>
{
    public string Nombre { get; private set; } = default!;
    public string? Dni { get; private set; }
    public string? Cargo { get; private set; }
    public string? Telefono { get; private set; }
    public int? UsuarioId { get; private set; }
    public int? CarpetaId { get; private set; }
    public bool Activo { get; private set; }

    private Trabajador() { }

    public static Trabajador Crear(int id, string nombre, string? dni, string? cargo,
        string? telefono, int? usuarioId, int? carpetaId)
        => new() { Id = id, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   Dni = dni, Cargo = cargo, Telefono = telefono,
                   UsuarioId = usuarioId, CarpetaId = carpetaId, Activo = true };

    public void Actualizar(string nombre, string? dni, string? cargo, string? telefono,
        int? usuarioId, int? carpetaId, bool activo)
    {
        Nombre = nombre; Dni = dni; Cargo = cargo; Telefono = telefono;
        UsuarioId = usuarioId; CarpetaId = carpetaId; Activo = activo;
    }
}
