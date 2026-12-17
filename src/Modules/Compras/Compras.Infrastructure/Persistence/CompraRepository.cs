using Almacen.Infrastructure.Common.Persistence;
using Compras.Application.Requerimientos;
using Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Compras.Infrastructure.Persistence;

internal sealed class CompraRepository : ICompraRepository
{
    private readonly AppDbContext _db;
    public CompraRepository(AppDbContext db) => _db = db;

    public async Task<Compra?> ObtenerConDetallesAsync(int id, CancellationToken ct)
    {
        // Detalles is Ignored in EF config (compra_detalle table doesn't exist).
        // The compra items live in movimiento_stock with tipo='COMPRA'.
        // Load the aggregate without Include; the use case will query movements separately.
        return await _db.Set<Compra>()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<IReadOnlyList<CompraMovimientoRow>> ObtenerMovimientosCompraAsync(
        int compraId, CancellationToken ct)
    {
        // Movements for a compra are linked by compra_id column in movimiento_stock
        return await _db.Database
            .SqlQueryRaw<CompraMovimientoRow>(
                @"SELECT producto_id,
                         cantidad,
                         costo_unitario
                  FROM movimiento_stock
                  WHERE tipo = 'COMPRA'
                    AND compra_id = {0}",
                compraId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Compra>> ListarAsync(CancellationToken ct)
        => await _db.Set<Compra>().AsNoTracking()
            .OrderByDescending(c => c.FechaCompra).ToListAsync(ct);

    public async Task AgregarAsync(Compra c, CancellationToken ct)
        => await _db.Set<Compra>().AddAsync(c, ct);
}
