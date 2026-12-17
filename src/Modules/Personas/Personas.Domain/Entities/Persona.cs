using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Persona : Entity<int>
{
    public int TipoPersona { get; private set; }
    public string NombreRazonSocial { get; private set; } = default!;
    public string? ApellidoPaterno { get; private set; }
    public string? ApellidoMaterno { get; private set; }
    public string? NombreComercial { get; private set; }
    public string? Correo { get; private set; }
    public string? Telefono { get; private set; }
    public string? CodigoPais { get; private set; }
    public string? Direccion { get; private set; }

    private Persona() { }

    public static Persona Crear(int id, int tipo, string nombre,
        string? correo = null, string? telefono = null, string? codigoPais = null)
        => new() { Id = id, TipoPersona = tipo,
                   NombreRazonSocial = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   Correo = correo, Telefono = telefono, CodigoPais = codigoPais };

    public void Actualizar(string nombre, string? correo, string? telefono)
    {
        NombreRazonSocial = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        Correo = correo;
        Telefono = telefono;
    }
}
