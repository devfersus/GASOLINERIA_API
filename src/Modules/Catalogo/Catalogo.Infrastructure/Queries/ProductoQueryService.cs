using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Catalogo.Application.Productos.ListarProductos;
using Catalogo.Application.Productos.ObtenerProducto;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Infrastructure.Queries;

public sealed class ProductoQueryService : IProductoQueryService, IProductoFichaQueryService
{
    private readonly AppDbContext _db;
    public ProductoQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<ProductoListDto>> ListarAsync(ListarProductosQuery q, CancellationToken ct)
    {
        // Build WHERE clause dynamically
        var where = q.Filtro switch
        {
            "control_stock" => "WHERE p.control_stock = true AND p.activo = true",
            "inactivos"     => "WHERE p.activo = false",
            _               => "WHERE p.activo = true",
        };

        var searchClause = "";
        if (!string.IsNullOrWhiteSpace(q.Search))
            searchClause = " AND (p.nombre ILIKE '%' || {0} || '%' OR p.codigo ILIKE '%' || {0} || '%')";

        var categoriaClause = "";
        if (q.CategoriaId.HasValue)
            categoriaClause = $" AND p.categoria_id = {q.CategoriaId.Value}";

        var baseSql = $@"
            FROM producto p
            LEFT JOIN stock_producto sp ON sp.producto_id = p.id
            LEFT JOIN unidad_medida u ON u.id = p.unidad_medida_id
            LEFT JOIN categoria_producto c ON c.id = p.categoria_id
            {where}{searchClause}{categoriaClause}";

        // Count
        int total;
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            total = await _db.Database
                .SqlQueryRaw<int>($"SELECT COUNT(*)::int AS \"Value\" {baseSql}", q.Search)
                .FirstOrDefaultAsync(ct);
        }
        else
        {
            total = await _db.Database
                .SqlQueryRaw<int>($"SELECT COUNT(*)::int AS \"Value\" {baseSql}")
                .FirstOrDefaultAsync(ct);
        }

        // Paginated rows
        var offset = (q.Page - 1) * q.PageSize;
        var dataSql = $@"
            SELECT p.id, p.codigo, p.nombre, p.costo, p.precio,
                   sp.stock, sp.stock_minimo,
                   u.nombre AS unidad_medida,
                   c.nombre AS categoria_nombre,
                   p.control_stock, p.activo
            {baseSql}
            ORDER BY p.nombre
            OFFSET {offset} LIMIT {q.PageSize}";

        List<ProductoRow> rows;
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            rows = await _db.Database
                .SqlQueryRaw<ProductoRow>(dataSql, q.Search)
                .ToListAsync(ct);
        }
        else
        {
            rows = await _db.Database
                .SqlQueryRaw<ProductoRow>(dataSql)
                .ToListAsync(ct);
        }

        var items = rows.Select(r => new ProductoListDto(
            r.Id, r.Codigo, r.Nombre,
            r.Costo, r.Precio,
            r.Stock, r.StockMinimo,
            r.UnidadMedida,
            r.CategoriaNombre,
            r.ControlStock, r.Activo)).ToList();

        return new PagedResult<ProductoListDto>(items, total, q.Page, q.PageSize);
    }

    public async Task<ProductoFichaDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        var p = await _db.Set<Producto>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return null;

        var stock = await _db.Set<StockProducto>().AsNoTracking()
            .FirstOrDefaultAsync(s => s.ProductoId == id, ct);

        var unidad = await _db.Set<UnidadMedida>().AsNoTracking()
            .Where(u => u.Id == p.UnidadMedidaId).Select(u => u.Nombre).FirstOrDefaultAsync(ct);
        var categoria = await _db.Set<Categoria>().AsNoTracking()
            .Where(c => c.Id == p.CategoriaId).Select(c => c.Nombre).FirstOrDefaultAsync(ct);

        return new ProductoFichaDto(
            p.Id, p.Codigo, p.Nombre, p.Descripcion,
            p.Costo, p.Precio, p.PrecioMinimo,
            p.UnidadMedidaId, unidad,
            p.CategoriaId, categoria,
            p.SubcategoriaId, p.MarcaId, p.AfectacionIgv,
            p.ControlStock, stock?.Stock, stock?.StockMinimo,
            p.RutaImagen, p.Activo,
            Array.Empty<MovimientoResumenDto>());
    }

    private sealed class ProductoRow
    {
        public int Id { get; set; }
        public string? Codigo { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Costo { get; set; }
        public decimal Precio { get; set; }
        public decimal? Stock { get; set; }
        public decimal? StockMinimo { get; set; }
        public string? UnidadMedida { get; set; }
        public string? CategoriaNombre { get; set; }
        public bool ControlStock { get; set; }
        public bool Activo { get; set; }
    }
}
