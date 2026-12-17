using Almacen.Infrastructure.Common.Persistence;
using Compras.Application.Requerimientos;
using Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Compras.Infrastructure.Persistence;

internal sealed class RequerimientoRepository : IRequerimientoRepository
{
    private readonly AppDbContext _db;
    public RequerimientoRepository(AppDbContext db) => _db = db;

    public Task<RequerimientoCompra?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<RequerimientoCompra>().Include(r => r.Detalles)
              .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<RequerimientoCompra>> ListarAsync(CancellationToken ct)
        => await _db.Set<RequerimientoCompra>().AsNoTracking()
            .OrderByDescending(r => r.FechaCreacion).ToListAsync(ct);

    public async Task AgregarAsync(RequerimientoCompra r, CancellationToken ct)
        => await _db.Set<RequerimientoCompra>().AddAsync(r, ct);
}
