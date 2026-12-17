using Almacen.Infrastructure.Common.Persistence;
using Combustible.Application.Abastecimientos;
using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Combustible.Infrastructure.Persistence;

internal sealed class AbastecimientoRepository : IAbastecimientoRepository
{
    private readonly AppDbContext _db;
    public AbastecimientoRepository(AppDbContext db) => _db = db;

    public async Task AgregarAsync(Abastecimiento a, CancellationToken ct)
        => await _db.Set<Abastecimiento>().AddAsync(a, ct);

    public async Task<IReadOnlyList<Abastecimiento>> ListarPorFechaAsync(DateTime fecha, CancellationToken ct)
        => await _db.Set<Abastecimiento>().AsNoTracking()
            .Where(a => a.FechaAbastecimiento.Date == fecha.Date)
            .OrderByDescending(a => a.FechaAbastecimiento)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Abastecimiento>> ListarRecientesAsync(int limite, CancellationToken ct)
        => await _db.Set<Abastecimiento>().AsNoTracking()
            .OrderByDescending(a => a.FechaAbastecimiento).ThenByDescending(a => a.Id)
            .Take(limite)
            .ToListAsync(ct);

    public async Task<IReadOnlyDictionary<int, string>> ObtenerNombresEquiposAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return new Dictionary<int, string>();
        var filas = await _db.Database
            .SqlQueryRaw<NombreRow>("SELECT id, nombre FROM equipo WHERE id = ANY({0})", ids.Distinct().ToArray())
            .ToListAsync(ct);
        return filas.ToDictionary(f => f.Id, f => f.Nombre);
    }

    public async Task<IReadOnlyDictionary<int, string>> ObtenerNombresTanquesAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return new Dictionary<int, string>();
        var filas = await _db.Database
            .SqlQueryRaw<NombreRow>("SELECT id, nombre FROM tanque WHERE id = ANY({0})", ids.Distinct().ToArray())
            .ToListAsync(ct);
        return filas.ToDictionary(f => f.Id, f => f.Nombre);
    }

    private sealed class NombreRow
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
    }
}
