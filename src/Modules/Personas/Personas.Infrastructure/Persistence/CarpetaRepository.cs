using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Personas.Application.Carpetas;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence;

public sealed class CarpetaRepository : ICarpetaRepository
{
    private readonly AppDbContext _db;
    public CarpetaRepository(AppDbContext db) => _db = db;

    public async Task<Carpeta?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Carpeta>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Carpeta>> ListarAsync(CancellationToken ct)
        => await _db.Set<Carpeta>().AsNoTracking().Where(c => c.Activo).ToListAsync(ct);

    public async Task AgregarAsync(Carpeta c, CancellationToken ct)
        => await _db.Set<Carpeta>().AddAsync(c, ct);

    public async Task<IReadOnlyDictionary<int, int>> ContarSalidasDeHoyAsync(CancellationToken ct)
    {
        var filas = await _db.Database
            .SqlQueryRaw<ConteoRow>(@"
                SELECT carpeta_id AS id, COUNT(*)::int AS total FROM salida
                WHERE NOT anulada AND carpeta_id IS NOT NULL AND fecha::date = CURRENT_DATE
                GROUP BY carpeta_id")
            .ToListAsync(ct);
        return filas.ToDictionary(f => f.Id, f => f.Total);
    }

    private sealed class ConteoRow
    {
        public int Id { get; set; }
        public int Total { get; set; }
    }
}
