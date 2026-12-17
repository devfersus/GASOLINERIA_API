using Almacen.Infrastructure.Common.Persistence;
using Maquinaria.Application.Equipos;
using Maquinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maquinaria.Infrastructure.Persistence;

internal sealed class EquipoRepository : IEquipoRepository
{
    private readonly AppDbContext _db;
    public EquipoRepository(AppDbContext db) => _db = db;

    public Task<Equipo?> ObtenerAsync(int id, CancellationToken ct)
        => _db.Set<Equipo>().FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task AgregarAsync(Equipo e, CancellationToken ct)
        => await _db.Set<Equipo>().AddAsync(e, ct);

    public async Task<IReadOnlyList<Equipo>> ListarActivosAsync(CancellationToken ct)
        => await _db.Set<Equipo>().AsNoTracking().Where(e => e.Activo).ToListAsync(ct);

    public async Task<IReadOnlyDictionary<int, decimal>> ObtenerUltimasLecturasMantenimientoAsync(CancellationToken ct)
    {
        var filas = await _db.Database
            .SqlQueryRaw<LecturaRow>(@"
                SELECT DISTINCT ON (m.equipo_id) m.equipo_id AS id, m.lectura
                FROM mantenimiento m ORDER BY m.equipo_id, m.fecha DESC, m.id DESC")
            .ToListAsync(ct);
        return filas.ToDictionary(f => f.Id, f => f.Lectura);
    }

    private sealed class LecturaRow
    {
        public int Id { get; set; }
        public decimal Lectura { get; set; }
    }
}
