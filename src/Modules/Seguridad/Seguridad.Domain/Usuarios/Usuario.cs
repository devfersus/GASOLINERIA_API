using Almacen.SharedKernel;

namespace Seguridad.Domain.Usuarios;

public sealed class Usuario : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Alias { get; private set; } = default!;
    public int PerfilId { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string? ApellidoPaterno { get; private set; }
    public string? ApellidoMaterno { get; private set; }
    public string? Correo { get; private set; }
    public string? Telefono { get; private set; }
    public string? CodigoPais { get; private set; }
    public bool Camarero { get; private set; }
    public bool EsAsesor { get; private set; }
    public string? PasswordHash { get; private set; }
    public bool Activo { get; private set; }

    private Usuario() { }

    public static Usuario Crear(
        int id, int idInterno, string alias, int perfilId,
        string nombre, string? apellidoPaterno, string? apellidoMaterno,
        string? correo, string? telefono, string? codigoPais)
    {
        return new Usuario
        {
            Id = id,
            IdInterno = idInterno,
            Alias = Guard.NotNullOrWhiteSpace(alias, nameof(alias)),
            PerfilId = perfilId,
            Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
            ApellidoPaterno = apellidoPaterno,
            ApellidoMaterno = apellidoMaterno,
            Correo = correo,
            Telefono = telefono,
            CodigoPais = codigoPais,
            Camarero = false,
            EsAsesor = false,
            PasswordHash = null,
            Activo = true,
        };
    }

    public void EstablecerPassword(string hash)
        => PasswordHash = Guard.NotNullOrWhiteSpace(hash, nameof(hash));

    public void Actualizar(
        string alias, int perfilId, string nombre,
        string? apellidoPaterno, string? apellidoMaterno,
        string? correo, string? telefono, string? codigoPais, bool activo)
    {
        Alias = Guard.NotNullOrWhiteSpace(alias, nameof(alias));
        PerfilId = perfilId;
        Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        ApellidoPaterno = apellidoPaterno;
        ApellidoMaterno = apellidoMaterno;
        Correo = correo;
        Telefono = telefono;
        CodigoPais = codigoPais;
        Activo = activo;
    }

    public string NombreCompleto
        => string.Join(" ", new[] { Nombre, ApellidoPaterno, ApellidoMaterno }
            .Where(s => !string.IsNullOrWhiteSpace(s)));
}
