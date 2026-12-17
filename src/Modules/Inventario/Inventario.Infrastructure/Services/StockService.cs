using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Infrastructure.Services;

/// <summary>
/// Implementacion de IStockService.
/// Usa SELECT … FOR UPDATE para evitar race conditions.
/// Bloquea en orden producto_id ASC para evitar deadlocks.
/// </summary>
internal sealed class StockService : IStockService
{
    private readonly AppDbContext _db;
    private readonly IIdGenerator _idGen;

    public StockService(AppDbContext db, IIdGenerator idGen) { _db = db; _idGen = idGen; }

    public async Task<Result<decimal>> DescontarAsync(
        int productoId, decimal cantidad, TipoMovimiento tipo,
        string? referencia, string? observacion, int usuarioId,
        CancellationToken ct = default)
    {
        if (cantidad <= 0)
            return Result.Fail<decimal>(new Error("Inventario.CantidadInvalida", "La cantidad debe ser mayor a cero."));

        // Lock con FOR UPDATE via raw SQL
        var stock = await _db.Database
            .SqlQueryRaw<StockRow>(
                "SELECT sp.producto_id, sp.stock, p.control_stock " +
                "FROM stock_producto sp " +
                "JOIN producto p ON p.id = sp.producto_id " +
                "WHERE sp.producto_id = {0} FOR UPDATE",
                productoId)
            .FirstOrDefaultAsync(ct);

        if (stock is null)
            return Result.Fail<decimal>(InventarioErrors.ProductoNoEncontrado);

        if (stock.ControlStock && stock.Stock < cantidad)
            return Result.Fail<decimal>(InventarioErrors.StockInsuficiente);

        decimal nuevoStock = stock.Stock - cantidad;
        if (nuevoStock < 0m && stock.ControlStock)
            return Result.Fail<decimal>(InventarioErrors.StockNoNegativo);

        await _db.Database.ExecuteSqlRawAsync(
            "UPDATE stock_producto SET stock = {0} WHERE producto_id = {1}",
            nuevoStock, productoId);

        var movId = await _idGen.NextLongAsync("movimiento_stock", "id", ct);
        var mov = MovimientoStock.Crear(productoId, tipo, cantidad, 0m, referencia, observacion, usuarioId, DateTime.UtcNow,
            stockAnterior: stock.Stock, stockActual: nuevoStock);
        mov.SetId((int)movId);
        await _db.Set<MovimientoStock>().AddAsync(mov, ct);

        return Result.Ok(nuevoStock);
    }

    public async Task<Result<decimal>> IncrementarAsync(
        int productoId, decimal cantidad, decimal costoUnitario,
        TipoMovimiento tipo, string? referencia, string? observacion,
        int usuarioId, CancellationToken ct = default,
        int? compraId = null)
    {
        if (cantidad <= 0)
            return Result.Fail<decimal>(new Error("Inventario.CantidadInvalida", "La cantidad debe ser mayor a cero."));

        var stock = await _db.Database
            .SqlQueryRaw<StockRow>(
                "SELECT sp.producto_id, sp.stock, p.control_stock " +
                "FROM stock_producto sp " +
                "JOIN producto p ON p.id = sp.producto_id " +
                "WHERE sp.producto_id = {0} FOR UPDATE",
                productoId)
            .FirstOrDefaultAsync(ct);

        if (stock is null)
            return Result.Fail<decimal>(InventarioErrors.ProductoNoEncontrado);

        decimal nuevoStock = stock.Stock + cantidad;

        await _db.Database.ExecuteSqlRawAsync(
            "UPDATE stock_producto SET stock = {0} WHERE producto_id = {1}",
            nuevoStock, productoId);

        var movId = await _idGen.NextLongAsync("movimiento_stock", "id", ct);
        var mov = MovimientoStock.Crear(productoId, tipo, cantidad, costoUnitario, referencia, observacion, usuarioId, DateTime.UtcNow, compraId,
            stockAnterior: stock.Stock, stockActual: nuevoStock);
        mov.SetId((int)movId);
        await _db.Set<MovimientoStock>().AddAsync(mov, ct);

        return Result.Ok(nuevoStock);
    }

    public async Task<Result<decimal>> AjustarAsync(
        int productoId, decimal nuevaCantidad, string? observacion,
        int usuarioId, CancellationToken ct = default)
    {
        if (nuevaCantidad < 0)
            return Result.Fail<decimal>(InventarioErrors.StockNoNegativo);

        var stock = await _db.Database
            .SqlQueryRaw<StockRow>(
                "SELECT sp.producto_id, sp.stock, p.control_stock " +
                "FROM stock_producto sp " +
                "JOIN producto p ON p.id = sp.producto_id " +
                "WHERE sp.producto_id = {0} FOR UPDATE",
                productoId)
            .FirstOrDefaultAsync(ct);

        if (stock is null)
            return Result.Fail<decimal>(InventarioErrors.ProductoNoEncontrado);

        decimal delta = nuevaCantidad - stock.Stock;
        if (delta == 0m) return Result.Ok(stock.Stock);

        await _db.Database.ExecuteSqlRawAsync(
            "UPDATE stock_producto SET stock = {0} WHERE producto_id = {1}",
            nuevaCantidad, productoId);

        var tipo = delta > 0m ? TipoMovimiento.AJUSTE_ENTRADA : TipoMovimiento.AJUSTE_SALIDA;
        var movId = await _idGen.NextLongAsync("movimiento_stock", "id", ct);
        var mov = MovimientoStock.Crear(
            productoId, tipo, Math.Abs(delta), 0m, "AJUSTE", observacion, usuarioId, DateTime.UtcNow,
            stockAnterior: stock.Stock, stockActual: nuevaCantidad);
        mov.SetId((int)movId);
        await _db.Set<MovimientoStock>().AddAsync(mov, ct);

        return Result.Ok(nuevaCantidad);
    }

    private sealed class StockRow
    {
        public int ProductoId { get; set; }
        public decimal Stock { get; set; }
        public bool ControlStock { get; set; }
    }
}
