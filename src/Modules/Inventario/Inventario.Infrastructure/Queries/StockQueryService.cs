using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Inventario.Application.Stock;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Infrastructure.Queries;

internal sealed class StockQueryService : IStockQueryService
{
    private readonly AppDbContext _db;
    public StockQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<StockItemDto>> ListarAsync(ListarStockQuery q, CancellationToken ct)
    {
        // Raw SQL projection to avoid domain model coupling
        var sql = @"
            SELECT sp.producto_id, p.codigo, p.nombre,
                   u.nombre AS unidad_medida, sp.stock, sp.stock_minimo,
                   p.control_stock, p.activo,
                   c.nombre AS categoria_nombre
            FROM stock_producto sp
            JOIN producto p ON p.id = sp.producto_id
            LEFT JOIN unidad_medida u ON u.id = p.unidad_medida_id
            LEFT JOIN categoria_producto c ON c.id = p.categoria_id
            WHERE p.activo = true";

        var rows = await _db.Database
            .SqlQueryRaw<StockRow>(sql)
            .ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(q.Buscar))
            rows = rows.Where(r => r.Codigo.Contains(q.Buscar, StringComparison.OrdinalIgnoreCase)
                                || r.Nombre.Contains(q.Buscar, StringComparison.OrdinalIgnoreCase)).ToList();

        if (q.SoloBajosDeStock == true)
            rows = rows.Where(r => r.ControlStock && r.Stock <= r.StockMinimo && r.Stock > 0).ToList();

        if (q.SoloAgotados == true)
            rows = rows.Where(r => r.ControlStock && r.Stock == 0).ToList();

        var total = rows.Count;
        var items = rows
            .OrderBy(r => r.Nombre)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(r => new StockItemDto(
                r.ProductoId, r.Codigo, r.Nombre, r.UnidadMedida ?? "",
                r.Stock, r.StockMinimo, r.ControlStock,
                r.ControlStock && r.Stock <= r.StockMinimo,
                r.CategoriaNombre))
            .ToList();

        return new PagedResult<StockItemDto>(items, total, q.Page, q.PageSize);
    }

    private sealed class StockRow
    {
        public int ProductoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string? UnidadMedida { get; set; }
        public decimal Stock { get; set; }
        public decimal StockMinimo { get; set; }
        public bool ControlStock { get; set; }
        public bool Activo { get; set; }
        public string? CategoriaNombre { get; set; }
    }
}
