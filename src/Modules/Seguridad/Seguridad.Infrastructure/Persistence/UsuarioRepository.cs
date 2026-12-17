using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Infrastructure.Persistence;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;
    public UsuarioRepository(AppDbContext context) => _context = context;

    public async Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Set<Usuario>().FindAsync([id], ct);

    public async Task<Usuario?> ObtenerPorAliasAsync(string alias, CancellationToken ct = default)
        => await _context.Set<Usuario>()
            .FirstOrDefaultAsync(u => u.Alias == alias, ct);

    public async Task<bool> ExisteAliasAsync(string alias, int? exceptoId, CancellationToken ct = default)
        => await _context.Set<Usuario>()
            .AnyAsync(u => u.Alias == alias && (exceptoId == null || u.Id != exceptoId), ct);

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default)
        => await _context.Set<Usuario>().AsNoTracking().ToListAsync(ct);

    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
        => await _context.Set<Usuario>().AddAsync(usuario, ct);
}
