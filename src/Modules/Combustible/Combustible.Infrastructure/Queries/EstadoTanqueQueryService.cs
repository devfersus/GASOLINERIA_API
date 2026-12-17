using Almacen.Infrastructure.Common.Persistence;
using Combustible.Application.Tanques;
using Microsoft.EntityFrameworkCore;

namespace Combustible.Infrastructure.Queries;

internal sealed class EstadoTanqueQueryService : IEstadoTanqueQueryService
{
    private readonly AppDbContext _db;
    public EstadoTanqueQueryService(AppDbContext db) => _db = db;

    private const string Sql = @"
        SELECT t.id, t.nombre, t.producto_id, t.capacidad_gal AS capacidad,
               COALESCE(t.alerta_pct, 0) AS alerta_pct,
               p.nombre AS producto_nombre, COALESCE(sp.stock, 0) AS stock,
               (SELECT COUNT(*)::int FROM abastecimiento a WHERE a.tanque_id = t.id) AS total_entregas
        FROM tanque t
        LEFT JOIN producto p ON p.id = t.producto_id
        LEFT JOIN stock_producto sp ON sp.producto_id = t.producto_id";

    public async Task<IReadOnlyList<EstadoTanqueDto>> ObtenerEstadoAsync(CancellationToken ct)
        => (await _db.Database.SqlQueryRaw<TanqueRow>(Sql + " ORDER BY t.nombre").ToListAsync(ct))
            .Select(ADto).ToList();

    public async Task<EstadoTanqueDto?> ObtenerEstadoAsync(int id, CancellationToken ct)
        => (await _db.Database.SqlQueryRaw<TanqueRow>(Sql + " WHERE t.id = {0}", id).ToListAsync(ct))
            .Select(ADto).FirstOrDefault();

    private static EstadoTanqueDto ADto(TanqueRow t)
    {
        var pct = t.Capacidad > 0 ? Math.Round(t.Stock / t.Capacidad * 100, 1) : 0m;
        return new EstadoTanqueDto(t.Id, t.Nombre, t.ProductoId, t.Capacidad, t.Stock, pct,
            t.ProductoNombre, t.AlertaPct, pct <= t.AlertaPct, t.TotalEntregas);
    }

    private sealed class TanqueRow
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int ProductoId { get; set; }
        public string? ProductoNombre { get; set; }
        public decimal Capacidad { get; set; }
        public decimal AlertaPct { get; set; }
        public decimal Stock { get; set; }
        public int TotalEntregas { get; set; }
    }
}
