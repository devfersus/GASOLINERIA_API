namespace Seguridad.Domain.Usuarios;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<Usuario?> ObtenerPorAliasAsync(string alias, CancellationToken ct = default);
    Task<bool> ExisteAliasAsync(string alias, int? exceptoId, CancellationToken ct = default);
    Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default);
    Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
}
