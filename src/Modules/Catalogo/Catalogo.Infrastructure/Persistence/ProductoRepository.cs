using Almacen.Infrastructure.Common.Persistence;
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Infrastructure.Persistence;

public sealed class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _db;
    public ProductoRepository(AppDbContext db) => _db = db;

    public async Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId, CancellationToken ct)
        => await _db.Set<Producto>().AnyAsync(p =>
            p.Codigo == codigo && (exceptoId == null || p.Id != exceptoId), ct);

    public async Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Producto>().FindAsync(new object[] { id }, ct);

    public async Task AgregarAsync(Producto producto, CancellationToken ct)
        => await _db.Set<Producto>().AddAsync(producto, ct);

    public async Task AgregarStockAsync(StockProducto stock, CancellationToken ct)
        => await _db.Set<StockProducto>().AddAsync(stock, ct);

    public async Task<StockProducto?> ObtenerStockAsync(int productoId, CancellationToken ct)
        => await _db.Set<StockProducto>().FirstOrDefaultAsync(s => s.ProductoId == productoId, ct);
}
