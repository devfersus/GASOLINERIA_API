using Almacen.Infrastructure.Common.Persistence;
using Catalogo.Application.Categorias;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Infrastructure.Persistence;

internal sealed class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _db;
    public CategoriaRepository(AppDbContext db) => _db = db;

    public async Task<Categoria?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Categoria>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken ct)
        => await _db.Set<Categoria>().AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(ct);

    public async Task AgregarAsync(Categoria c, CancellationToken ct)
        => await _db.Set<Categoria>().AddAsync(c, ct);

    public async Task<IReadOnlyDictionary<int, int>> ContarProductosAsync(CancellationToken ct)
        => await _db.Set<Producto>().Where(p => p.Activo)
            .GroupBy(p => p.CategoriaId)
            .Select(g => new { g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Total, ct);
}
