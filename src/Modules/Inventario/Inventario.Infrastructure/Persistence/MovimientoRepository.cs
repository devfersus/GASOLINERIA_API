using Almacen.Infrastructure.Common.Persistence;
using Inventario.Application;
using Inventario.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Infrastructure.Persistence;

internal sealed class MovimientoRepository : IMovimientoRepository
{
    private readonly AppDbContext _db;
    public MovimientoRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<MovimientoStock>> ListarPorProductoAsync(
        int productoId, int limite, CancellationToken ct)
    {
        return await _db.Set<MovimientoStock>()
            .AsNoTracking()
            .Where(m => m.ProductoId == productoId)
            .OrderByDescending(m => m.FechaMovimiento)
            .Take(limite)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<MovimientoStock>> ListarAsync(
        int? productoId, string? tipo, int page, int pageSize, CancellationToken ct)
    {
        var query = _db.Set<MovimientoStock>().AsNoTracking().AsQueryable();

        if (productoId.HasValue && productoId.Value > 0)
            query = query.Where(m => m.ProductoId == productoId.Value);

        if (!string.IsNullOrWhiteSpace(tipo) && Enum.TryParse<TipoMovimiento>(tipo, true, out var tipoEnum))
            query = query.Where(m => m.Tipo == tipoEnum);

        return await query
            .OrderByDescending(m => m.FechaMovimiento)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> ContarAsync(int? productoId, string? tipo, CancellationToken ct)
    {
        var query = _db.Set<MovimientoStock>().AsNoTracking().AsQueryable();

        if (productoId.HasValue && productoId.Value > 0)
            query = query.Where(m => m.ProductoId == productoId.Value);

        if (!string.IsNullOrWhiteSpace(tipo) && Enum.TryParse<TipoMovimiento>(tipo, true, out var tipoEnum))
            query = query.Where(m => m.Tipo == tipoEnum);

        return await query.CountAsync(ct);
    }

    public async Task<IReadOnlyDictionary<int, string>> ObtenerNombresProductosAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return new Dictionary<int, string>();
        var filas = await _db.Database
            .SqlQueryRaw<NombreRow>("SELECT id, nombre FROM producto WHERE id = ANY({0})", ids.Distinct().ToArray())
            .ToListAsync(ct);
        return filas.ToDictionary(f => f.Id, f => f.Nombre);
    }

    private sealed class NombreRow
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
    }
}
