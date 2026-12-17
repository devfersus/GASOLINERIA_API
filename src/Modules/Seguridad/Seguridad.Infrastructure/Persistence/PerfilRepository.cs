using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Seguridad.Domain.Perfiles;

namespace Seguridad.Infrastructure.Persistence;

public sealed class PerfilRepository : IPerfilRepository
{
    private readonly AppDbContext _context;
    public PerfilRepository(AppDbContext context) => _context = context;

    public async Task<Perfil?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Set<Perfil>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Perfil>> ListarAsync(CancellationToken ct = default)
        => await _context.Set<Perfil>().AsNoTracking().ToListAsync(ct);

    public async Task AgregarAsync(Perfil perfil, CancellationToken ct = default)
        => await _context.Set<Perfil>().AddAsync(perfil, ct);
}
