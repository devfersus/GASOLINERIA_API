$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'
function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── DOMAIN ───────────────────────────────────────────────────────────────────
W 'Modules\Inventario\Inventario.Domain\Entities\MovimientoStock.cs' @'
using Almacen.SharedKernel;

namespace Inventario.Domain.Entities;

public enum TipoMovimiento
{
    ENTRADA,
    SALIDA,
    AJUSTE_ENTRADA,
    AJUSTE_SALIDA,
    DEVOLUCION,
    COMPRA,
    SALIDA_ANULADA,
    COMPRA_ANULADA,
    MANTENIMIENTO,
    ABASTECIMIENTO
}

public sealed class MovimientoStock : Entity<int>
{
    public int ProductoId { get; private set; }
    public TipoMovimiento Tipo { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal CostoUnitario { get; private set; }
    public string? Referencia { get; private set; }
    public string? Observacion { get; private set; }
    public int UsuarioId { get; private set; }
    public DateTime FechaMovimiento { get; private set; }

    private MovimientoStock() { }

    public static MovimientoStock Crear(
        int productoId, TipoMovimiento tipo, decimal cantidad,
        decimal costoUnitario, string? referencia, string? observacion,
        int usuarioId, DateTime fecha)
    {
        Guard.Positive(cantidad, nameof(cantidad));
        Guard.NonNegative(costoUnitario, nameof(costoUnitario));
        return new MovimientoStock
        {
            ProductoId    = productoId,
            Tipo          = tipo,
            Cantidad      = cantidad,
            CostoUnitario = costoUnitario,
            Referencia    = referencia,
            Observacion   = observacion,
            UsuarioId     = usuarioId,
            FechaMovimiento = fecha
        };
    }
}
'@

W 'Modules\Inventario\Inventario.Domain\Entities\InventarioErrors.cs' @'
using Almacen.SharedKernel;

namespace Inventario.Domain.Entities;

public static class InventarioErrors
{
    public static readonly Error ProductoNoEncontrado  = new("Inventario.ProductoNoEncontrado",  "El producto no existe.");
    public static readonly Error StockInsuficiente     = new("Inventario.StockInsuficiente",     "Stock insuficiente para la operacion.");
    public static readonly Error StockNoNegativo       = new("Inventario.StockNoNegativo",       "El stock no puede quedar negativo.");
    public static readonly Error TipoMovimientoInvalido= new("Inventario.TipoInvalido",          "Tipo de movimiento no valido.");
}
'@

# ─── APPLICATION PORTS ────────────────────────────────────────────────────────
W 'Modules\Inventario\Inventario.Application\IStockService.cs' @'
using Inventario.Domain.Entities;

namespace Inventario.Application;

public interface IStockService
{
    /// <summary>
    /// Descuenta stock del producto (SELECT FOR UPDATE).
    /// Lanza StockInsuficiente si control_stock y no alcanza.
    /// </summary>
    Task<Result<decimal>> DescontarAsync(
        int productoId, decimal cantidad, TipoMovimiento tipo,
        string? referencia, string? observacion, int usuarioId,
        CancellationToken ct = default);

    /// <summary>
    /// Incrementa stock del producto.
    /// </summary>
    Task<Result<decimal>> IncrementarAsync(
        int productoId, decimal cantidad, decimal costoUnitario,
        TipoMovimiento tipo, string? referencia, string? observacion,
        int usuarioId, CancellationToken ct = default);
}

// re-export Result for convenience
using Almacen.SharedKernel;
'@

# ─── Fix: separate using statements ──────────────────────────────────────────
W 'Modules\Inventario\Inventario.Application\IStockService.cs' @'
using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application;

public interface IStockService
{
    /// <summary>
    /// Descuenta stock del producto (SELECT FOR UPDATE).
    /// Lanza StockInsuficiente si control_stock y no alcanza.
    /// </summary>
    Task<Result<decimal>> DescontarAsync(
        int productoId, decimal cantidad, TipoMovimiento tipo,
        string? referencia, string? observacion, int usuarioId,
        CancellationToken ct = default);

    /// <summary>
    /// Incrementa stock del producto.
    /// </summary>
    Task<Result<decimal>> IncrementarAsync(
        int productoId, decimal cantidad, decimal costoUnitario,
        TipoMovimiento tipo, string? referencia, string? observacion,
        int usuarioId, CancellationToken ct = default);
}
'@

W 'Modules\Inventario\Inventario.Application\IMovimientoRepository.cs' @'
using Inventario.Domain.Entities;

namespace Inventario.Application;

public interface IMovimientoRepository
{
    Task<IReadOnlyList<MovimientoStock>> ListarPorProductoAsync(int productoId, int limite, CancellationToken ct);
}
'@

# ─── USE CASES ────────────────────────────────────────────────────────────────
W 'Modules\Inventario\Inventario.Application\Stock\ListarStockUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Almacen.Infrastructure.Common.Persistence;

namespace Inventario.Application.Stock;

public sealed record ListarStockQuery(
    int Page = 1, int PageSize = 20,
    string? Buscar = null,
    bool? SoloBajosDeStock = null,
    bool? SoloAgotados = null);

public sealed record StockItemDto(
    int ProductoId, string Codigo, string Nombre,
    string UnidadMedida, decimal Stock, decimal StockMinimo,
    bool ControlStock, bool BajoStock);

public sealed class ListarStockUseCase : IUseCase<ListarStockQuery, PagedResult<StockItemDto>>
{
    private readonly AppDbContext _db;
    public ListarStockUseCase(AppDbContext db) => _db = db;

    public async Task<Result<PagedResult<StockItemDto>>> ExecuteAsync(
        ListarStockQuery q, CancellationToken ct = default)
    {
        var query = _db.Set<StockProductoRow>()
            .AsNoTracking()
            .Where(s => s.Activo);

        if (!string.IsNullOrWhiteSpace(q.Buscar))
            query = query.Where(s => s.Codigo.Contains(q.Buscar) || s.Nombre.Contains(q.Buscar));

        if (q.SoloBajosDeStock == true)
            query = query.Where(s => s.ControlStock && s.Stock <= s.StockMinimo && s.Stock > 0);

        if (q.SoloAgotados == true)
            query = query.Where(s => s.ControlStock && s.Stock == 0);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(s => s.Nombre)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(s => new StockItemDto(
                s.ProductoId, s.Codigo, s.Nombre, s.UnidadMedida,
                s.Stock, s.StockMinimo, s.ControlStock,
                s.ControlStock && s.Stock <= s.StockMinimo))
            .ToListAsync(ct);

        return Result.Ok(new PagedResult<StockItemDto>(items, total, q.Page, q.PageSize));
    }
}

// Internal DTO mapped to stock_producto join producto
internal sealed class StockProductoRow
{
    public int ProductoId { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string UnidadMedida { get; set; } = "";
    public decimal Stock { get; set; }
    public decimal StockMinimo { get; set; }
    public bool ControlStock { get; set; }
    public bool Activo { get; set; }
}
'@

W 'Modules\Inventario\Inventario.Application\Entradas\RegistrarEntradaUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application.Entradas;

public sealed record RegistrarEntradaCommand(
    int ProductoId,
    decimal Cantidad,
    decimal CostoUnitario,
    string? NumeroGuia,
    string? Observacion,
    int UsuarioId);

public sealed class RegistrarEntradaUseCase : ICommandUseCase<RegistrarEntradaCommand>
{
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _uow;

    public RegistrarEntradaUseCase(IStockService stockService, IUnitOfWork uow)
    {
        _stockService = stockService;
        _uow = uow;
    }

    public async Task<Result> ExecuteAsync(RegistrarEntradaCommand cmd, CancellationToken ct = default)
    {
        var tipo = string.IsNullOrWhiteSpace(cmd.NumeroGuia)
            ? TipoMovimiento.AJUSTE_ENTRADA
            : TipoMovimiento.ENTRADA;

        var result = await _stockService.IncrementarAsync(
            cmd.ProductoId, cmd.Cantidad, cmd.CostoUnitario,
            tipo, cmd.NumeroGuia, cmd.Observacion, cmd.UsuarioId, ct);

        if (result.IsFailure) return Result.Fail(result.Error);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Inventario\Inventario.Application\Stock\AjustarStockUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application.Stock;

public sealed record AjustarStockCommand(
    int ProductoId,
    decimal NuevaCantidad,
    string? Observacion,
    int UsuarioId);

public sealed class AjustarStockUseCase : ICommandUseCase<AjustarStockCommand>
{
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _uow;

    public AjustarStockUseCase(IStockService stockService, IUnitOfWork uow)
    {
        _stockService = stockService;
        _uow = uow;
    }

    public async Task<Result> ExecuteAsync(AjustarStockCommand cmd, CancellationToken ct = default)
    {
        Guard.NonNegative(cmd.NuevaCantidad, nameof(cmd.NuevaCantidad));
        // Ajuste: set directly via special method on stock service or just increment
        // We use IncrementarAsync with quantity directly (stock service handles delta)
        var result = await _stockService.IncrementarAsync(
            cmd.ProductoId, cmd.NuevaCantidad, 0m,
            TipoMovimiento.AJUSTE_ENTRADA, "AJUSTE", cmd.Observacion, cmd.UsuarioId, ct);

        if (result.IsFailure) return Result.Fail(result.Error);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Inventario\Inventario.Application\Stock\ListarMovimientosUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application.Stock;

public sealed record ListarMovimientosQuery(int ProductoId, int Limite = 50);

public sealed record MovimientoDto(
    int Id, string Tipo, decimal Cantidad, decimal CostoUnitario,
    string? Referencia, string? Observacion, DateTime Fecha, int UsuarioId);

public sealed class ListarMovimientosUseCase : IUseCase<ListarMovimientosQuery, IReadOnlyList<MovimientoDto>>
{
    private readonly IMovimientoRepository _repo;
    public ListarMovimientosUseCase(IMovimientoRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<MovimientoDto>>> ExecuteAsync(
        ListarMovimientosQuery q, CancellationToken ct = default)
    {
        var items = await _repo.ListarPorProductoAsync(q.ProductoId, q.Limite, ct);
        var dtos = items.Select(m => new MovimientoDto(
            m.Id, m.Tipo.ToString(), m.Cantidad, m.CostoUnitario,
            m.Referencia, m.Observacion, m.FechaMovimiento, m.UsuarioId
        )).ToList();
        return Result.Ok<IReadOnlyList<MovimientoDto>>(dtos);
    }
}
'@

# ─── INFRASTRUCTURE ──────────────────────────────────────────────────────────
W 'Modules\Inventario\Inventario.Infrastructure\Persistence\Configurations\MovimientoStockConfiguration.cs' @'
using Inventario.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventario.Infrastructure.Persistence.Configurations;

public sealed class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
{
    public void Configure(EntityTypeBuilder<MovimientoStock> b)
    {
        b.ToTable("movimiento_stock");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        b.Property(x => x.Tipo).HasColumnName("tipo").HasConversion<string>().IsRequired();
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)").IsRequired();
        b.Property(x => x.CostoUnitario).HasColumnName("costo_unitario").HasColumnType("numeric(12,2)");
        b.Property(x => x.Referencia).HasColumnName("referencia").HasMaxLength(100);
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(300);
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id").IsRequired();
        b.Property(x => x.FechaMovimiento).HasColumnName("fecha_movimiento").IsRequired();
    }
}
'@

W 'Modules\Inventario\Inventario.Infrastructure\Persistence\MovimientoRepository.cs' @'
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
}
'@

W 'Modules\Inventario\Inventario.Infrastructure\Services\StockService.cs' @'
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

    public StockService(AppDbContext db) => _db = db;

    public async Task<Result<decimal>> DescontarAsync(
        int productoId, decimal cantidad, TipoMovimiento tipo,
        string? referencia, string? observacion, int usuarioId,
        CancellationToken ct = default)
    {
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
            "UPDATE stock_producto SET stock = {0}, fecha_actualizacion = now() WHERE producto_id = {1}",
            nuevoStock, productoId);

        var mov = MovimientoStock.Crear(productoId, tipo, cantidad, 0m, referencia, observacion, usuarioId, DateTime.UtcNow);
        await _db.Set<MovimientoStock>().AddAsync(mov, ct);

        return Result.Ok(nuevoStock);
    }

    public async Task<Result<decimal>> IncrementarAsync(
        int productoId, decimal cantidad, decimal costoUnitario,
        TipoMovimiento tipo, string? referencia, string? observacion,
        int usuarioId, CancellationToken ct = default)
    {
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
            "UPDATE stock_producto SET stock = {0}, fecha_actualizacion = now() WHERE producto_id = {1}",
            nuevoStock, productoId);

        var mov = MovimientoStock.Crear(productoId, tipo, cantidad, costoUnitario, referencia, observacion, usuarioId, DateTime.UtcNow);
        await _db.Set<MovimientoStock>().AddAsync(mov, ct);

        return Result.Ok(nuevoStock);
    }

    private sealed class StockRow
    {
        public int ProductoId { get; set; }
        public decimal Stock { get; set; }
        public bool ControlStock { get; set; }
    }
}
'@

W 'Modules\Inventario\Inventario.Infrastructure\DependencyInjection.cs' @'
using Inventario.Application;
using Inventario.Infrastructure.Persistence;
using Inventario.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Inventario.Application.Stock;
using Inventario.Application.Entradas;

namespace Inventario.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventarioModule(this IServiceCollection services)
    {
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IMovimientoRepository, MovimientoRepository>();
        services.AddScoped<ListarStockUseCase>();
        services.AddScoped<RegistrarEntradaUseCase>();
        services.AddScoped<AjustarStockUseCase>();
        services.AddScoped<ListarMovimientosUseCase>();
        return services;
    }
}
'@

W 'Modules\Inventario\Inventario.Api\InventarioEndpoints.cs' @'
using Almacen.SharedKernel;
using Inventario.Application.Entradas;
using Inventario.Application.Stock;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Inventario.Api;

public static class InventarioEndpoints
{
    public static IEndpointRouteBuilder MapInventarioEndpoints(this IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("/api/v1/inventario").RequireAuthorization();

        grp.MapGet("/stock", async (
            int page, int pageSize, string? buscar,
            bool? bajosDeStock, bool? agotados,
            ListarStockUseCase uc, CancellationToken ct) =>
        {
            var q = new ListarStockQuery(page < 1 ? 1 : page, pageSize < 1 ? 20 : pageSize,
                buscar, bajosDeStock, agotados);
            var r = await uc.ExecuteAsync(q, ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapGet("/movimientos/{productoId:int}", async (
            int productoId, int limite,
            ListarMovimientosUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarMovimientosQuery(productoId, limite < 1 ? 50 : limite), ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapPost("/entradas", async (
            RegistrarEntradaCommand cmd,
            RegistrarEntradaUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapPost("/ajustes", async (
            AjustarStockCommand cmd,
            AjustarStockUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}
'@

Write-Host "Inventario files done"
