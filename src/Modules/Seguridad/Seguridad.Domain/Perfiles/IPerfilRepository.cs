namespace Seguridad.Domain.Perfiles;

public interface IPerfilRepository
{
    Task<Perfil?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Perfil>> ListarAsync(CancellationToken ct = default);
    Task AgregarAsync(Perfil perfil, CancellationToken ct = default);
}
