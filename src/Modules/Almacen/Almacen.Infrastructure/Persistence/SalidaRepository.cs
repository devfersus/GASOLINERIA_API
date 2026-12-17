using Almacen.Domain.Salidas;
using Almacen.Application.Salidas;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Persistence;

internal sealed class SalidaRepository : ISalidaRepository
{
    private readonly AppDbContext _db;
    public SalidaRepository(AppDbContext db) => _db = db;

    public Task<Salida?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<Salida>()
              .Include(s => s.Detalles)
              .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<Salida>> ListarAsync(DateTime? fecha, CancellationToken ct)
    {
        var q = _db.Set<Salida>().AsNoTracking();
        if (fecha.HasValue)
            q = q.Where(s => s.FechaSalida.Date == fecha.Value.Date);
        return await q.OrderByDescending(s => s.FechaSalida).ToListAsync(ct);
    }

    public async Task AgregarAsync(Salida s, CancellationToken ct)
        => await _db.Set<Salida>().AddAsync(s, ct);
}
