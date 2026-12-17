using Almacen.Infrastructure.Common.Persistence;
using Maquinaria.Application.Mantenimientos;
using Maquinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maquinaria.Infrastructure.Persistence;

internal sealed class MantenimientoRepository : IMantenimientoRepository
{
    private readonly AppDbContext _db;
    public MantenimientoRepository(AppDbContext db) => _db = db;

    public Task<Mantenimiento?> ObtenerConRepuestosAsync(int id, CancellationToken ct)
        => _db.Set<Mantenimiento>().Include(m => m.Repuestos)
              .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<IReadOnlyList<Mantenimiento>> ListarAsync(CancellationToken ct)
        => await _db.Set<Mantenimiento>().AsNoTracking()
            .OrderByDescending(m => m.FechaRealizacion).ToListAsync(ct);

    public async Task AgregarAsync(Mantenimiento m, CancellationToken ct)
        => await _db.Set<Mantenimiento>().AddAsync(m, ct);

    public Task<IReadOnlyDictionary<int, string>> ObtenerNombresEquiposAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
        => TextosAsync("SELECT id, nombre FROM equipo WHERE id = ANY({0})", ids, ct);

    public Task<IReadOnlyDictionary<int, string>> ObtenerMedidasEquiposAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
        => TextosAsync("SELECT id, TRIM(medida) AS nombre FROM equipo WHERE id = ANY({0})", ids, ct);

    public Task<IReadOnlyDictionary<int, string>> ObtenerRepuestosAsync(IReadOnlyCollection<int> mantenimientoIds, CancellationToken ct)
        => TextosAsync(@"
            SELECT r.mantenimiento_id AS id,
                   STRING_AGG(p.nombre || ' (' || TRIM_SCALE(r.cantidad) || ')', ', ' ORDER BY p.nombre) AS nombre
            FROM mantenimiento_repuesto r JOIN producto p ON p.id = r.producto_id
            WHERE r.mantenimiento_id = ANY({0}) GROUP BY r.mantenimiento_id", mantenimientoIds, ct);

    private async Task<IReadOnlyDictionary<int, string>> TextosAsync(string sql, IReadOnlyCollection<int> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return new Dictionary<int, string>();
        var filas = await _db.Database
            .SqlQueryRaw<NombreRow>(sql, ids.Distinct().ToArray())
            .ToListAsync(ct);
        return filas.ToDictionary(f => f.Id, f => f.Nombre);
    }

    private sealed class NombreRow
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
    }
}
