$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'
function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── DOMAIN ───────────────────────────────────────────────────────────────────
W 'Modules\Compras\Compras.Domain\Entities\EstadoRequerimiento.cs' @'
namespace Compras.Domain.Entities;

public enum EstadoRequerimiento { PENDIENTE, APROBADO, ANULADO }
'@

W 'Modules\Compras\Compras.Domain\Entities\RequerimientoCompra.cs' @'
using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public sealed class RequerimientoCompra : AggregateRoot<int>
{
    private readonly List<RequerimientoDetalle> _detalles = new();

    public int    SolicitanteId { get; private set; }
    public EstadoRequerimiento Estado { get; private set; }
    public string? Observacion  { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    public IReadOnlyList<RequerimientoDetalle> Detalles => _detalles.AsReadOnly();

    private RequerimientoCompra() { }

    public static RequerimientoCompra Crear(int solicitanteId, string? obs, DateTime ahora)
    {
        Guard.Positive(solicitanteId, nameof(solicitanteId));
        return new RequerimientoCompra
        {
            SolicitanteId = solicitanteId,
            Estado        = EstadoRequerimiento.PENDIENTE,
            Observacion   = obs,
            FechaCreacion = ahora
        };
    }

    public Result Aprobar(int usuarioId)
    {
        if (Estado != EstadoRequerimiento.PENDIENTE)
            return Result.Fail(ComprasErrors.TransicionInvalida);
        Estado = EstadoRequerimiento.APROBADO;
        return Result.Ok();
    }

    public Result Anular()
    {
        if (Estado == EstadoRequerimiento.ANULADO)
            return Result.Fail(ComprasErrors.RequerimientoYaAnulado);
        Estado = EstadoRequerimiento.ANULADO;
        return Result.Ok();
    }

    public void AgregarDetalle(int productoId, decimal cantidad, string? obs)
        => _detalles.Add(RequerimientoDetalle.Crear(Id, productoId, cantidad, obs));

    public void SetId(int id) { Id = id; }
}
'@

W 'Modules\Compras\Compras.Domain\Entities\RequerimientoDetalle.cs' @'
using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public sealed class RequerimientoDetalle : Entity<int>
{
    public int RequerimientoId { get; private set; }
    public int ProductoId      { get; private set; }
    public decimal Cantidad    { get; private set; }
    public decimal CantidadNoIngresada { get; private set; }
    public string? Observacion { get; private set; }

    private RequerimientoDetalle() { }

    public static RequerimientoDetalle Crear(int reqId, int productoId, decimal cantidad, string? obs)
        => new() { RequerimientoId = reqId, ProductoId = productoId,
                   Cantidad = cantidad, CantidadNoIngresada = cantidad, Observacion = obs };

    public void RegistrarIngreso(decimal cantidad)
    {
        CantidadNoIngresada = Math.Max(0, CantidadNoIngresada - cantidad);
    }
}
'@

W 'Modules\Compras\Compras.Domain\Entities\Compra.cs' @'
using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public enum EstadoCompra { ACTIVA, ANULADA }

public sealed class Compra : AggregateRoot<int>
{
    private readonly List<CompraDetalle> _detalles = new();

    public int    ProveedorId   { get; private set; }
    public int?   RequerimientoId { get; private set; }
    public string? NumeroFactura { get; private set; }
    public EstadoCompra Estado  { get; private set; }
    public string? Observacion  { get; private set; }
    public DateTime FechaCompra { get; private set; }
    public int    UsuarioId     { get; private set; }

    public IReadOnlyList<CompraDetalle> Detalles => _detalles.AsReadOnly();

    private Compra() { }

    public static Compra Crear(int proveedorId, int? requerimientoId,
        string? factura, string? obs, DateTime fecha, int usuarioId)
    {
        Guard.Positive(proveedorId, nameof(proveedorId));
        return new Compra
        {
            ProveedorId     = proveedorId,
            RequerimientoId = requerimientoId,
            NumeroFactura   = factura,
            Estado          = EstadoCompra.ACTIVA,
            Observacion     = obs,
            FechaCompra     = fecha,
            UsuarioId       = usuarioId
        };
    }

    public Result Anular()
    {
        if (Estado == EstadoCompra.ANULADA)
            return Result.Fail(ComprasErrors.CompraYaAnulada);
        Estado = EstadoCompra.ANULADA;
        return Result.Ok();
    }

    public void AgregarDetalle(int productoId, decimal cantidad, decimal costoUnitario)
        => _detalles.Add(CompraDetalle.Crear(Id, productoId, cantidad, costoUnitario));

    public void SetId(int id) { Id = id; }
}
'@

W 'Modules\Compras\Compras.Domain\Entities\CompraDetalle.cs' @'
using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public sealed class CompraDetalle : Entity<int>
{
    public int CompraId        { get; private set; }
    public int ProductoId      { get; private set; }
    public decimal Cantidad    { get; private set; }
    public decimal CostoUnitario { get; private set; }

    private CompraDetalle() { }

    public static CompraDetalle Crear(int compraId, int productoId, decimal cantidad, decimal costo)
        => new() { CompraId = compraId, ProductoId = productoId, Cantidad = cantidad, CostoUnitario = costo };
}
'@

W 'Modules\Compras\Compras.Domain\Entities\ComprasErrors.cs' @'
using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public static class ComprasErrors
{
    public static readonly Error RequerimientoNoEncontrado = new("Compras.ReqNoEncontrado", "El requerimiento no existe.");
    public static readonly Error CompraNoEncontrada        = new("Compras.CompraNoEncontrada", "La compra no existe.");
    public static readonly Error TransicionInvalida        = new("Compras.TransicionInvalida", "Transicion de estado no permitida.");
    public static readonly Error RequerimientoYaAnulado    = new("Compras.ReqYaAnulado", "El requerimiento ya fue anulado.");
    public static readonly Error CompraYaAnulada           = new("Compras.CompraYaAnulada", "La compra ya fue anulada.");
}
'@

# ─── APPLICATION ──────────────────────────────────────────────────────────────
W 'Modules\Compras\Compras.Application\Requerimientos\IRequerimientoRepository.cs' @'
using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public interface IRequerimientoRepository
{
    Task<RequerimientoCompra?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task AgregarAsync(RequerimientoCompra r, CancellationToken ct);
}
'@

W 'Modules\Compras\Compras.Application\Requerimientos\CrearRequerimientoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record DetalleReqInput(int ProductoId, decimal Cantidad, string? Observacion);
public sealed record CrearRequerimientoCommand(int SolicitanteId, string? Observacion, IReadOnlyList<DetalleReqInput> Detalles);

public sealed class CrearRequerimientoUseCase : ICommandUseCase<CrearRequerimientoCommand>
{
    private readonly IRequerimientoRepository _repo;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public CrearRequerimientoUseCase(IRequerimientoRepository repo, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(CrearRequerimientoCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Compras.SinDetalles", "El requerimiento debe tener al menos un detalle."));

        var req = RequerimientoCompra.Crear(cmd.SolicitanteId, cmd.Observacion, _clock.UtcNow);
        var id = await _idGen.NextIntAsync("requerimiento_compra", "id", ct);
        req.SetId(id);
        foreach (var d in cmd.Detalles) req.AgregarDetalle(d.ProductoId, d.Cantidad, d.Observacion);

        await _repo.AgregarAsync(req, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Compras\Compras.Application\Requerimientos\AprobarRequerimientoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record AprobarRequerimientoCommand(int RequerimientoId, int UsuarioId);

public sealed class AprobarRequerimientoUseCase : ICommandUseCase<AprobarRequerimientoCommand>
{
    private readonly IRequerimientoRepository _repo;
    private readonly IUnitOfWork _uow;
    public AprobarRequerimientoUseCase(IRequerimientoRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(AprobarRequerimientoCommand cmd, CancellationToken ct = default)
    {
        var req = await _repo.ObtenerConDetallesAsync(cmd.RequerimientoId, ct);
        if (req is null) return Result.Fail(ComprasErrors.RequerimientoNoEncontrado);
        var r = req.Aprobar(cmd.UsuarioId);
        if (r.IsFailure) return r;
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Compras\Compras.Application\Requerimientos\ICompraRepository.cs' @'
using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public interface ICompraRepository
{
    Task<Compra?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task AgregarAsync(Compra c, CancellationToken ct);
}
'@

W 'Modules\Compras\Compras.Application\Requerimientos\RegistrarCompraUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record DetalleCompraInput(int ProductoId, decimal Cantidad, decimal CostoUnitario);
public sealed record RegistrarCompraCommand(
    int ProveedorId, int? RequerimientoId, string? NumeroFactura,
    string? Observacion, IReadOnlyList<DetalleCompraInput> Detalles, int UsuarioId);

public sealed class RegistrarCompraUseCase : ICommandUseCase<RegistrarCompraCommand>
{
    private readonly ICompraRepository _repo;
    private readonly IRequerimientoRepository _reqRepo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarCompraUseCase(ICompraRepository repo, IRequerimientoRepository reqRepo,
        IStockService stock, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _reqRepo = reqRepo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(RegistrarCompraCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Compras.SinDetalles", "La compra debe tener al menos un detalle."));

        var compra = Compra.Crear(cmd.ProveedorId, cmd.RequerimientoId,
            cmd.NumeroFactura, cmd.Observacion, _clock.UtcNow, cmd.UsuarioId);
        var id = await _idGen.NextIntAsync("compra", "id", ct);
        compra.SetId(id);

        foreach (var d in cmd.Detalles)
        {
            compra.AgregarDetalle(d.ProductoId, d.Cantidad, d.CostoUnitario);
            var r = await _stock.IncrementarAsync(
                d.ProductoId, d.Cantidad, d.CostoUnitario,
                TipoMovimiento.COMPRA, $"CMP-{id}", cmd.NumeroFactura, cmd.UsuarioId, ct);
            if (r.IsFailure) return r;
        }

        // Actualizar cantidades no ingresadas si hay requerimiento
        if (cmd.RequerimientoId.HasValue)
        {
            var req = await _reqRepo.ObtenerConDetallesAsync(cmd.RequerimientoId.Value, ct);
            if (req is not null)
                foreach (var d in cmd.Detalles)
                {
                    var det = req.Detalles.FirstOrDefault(x => x.ProductoId == d.ProductoId);
                    det?.RegistrarIngreso(d.Cantidad);
                }
        }

        await _repo.AgregarAsync(compra, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

# ─── INFRASTRUCTURE ──────────────────────────────────────────────────────────
W 'Modules\Compras\Compras.Infrastructure\Persistence\Configurations\ComprasConfigurations.cs' @'
using Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Compras.Infrastructure.Persistence.Configurations;

public sealed class RequerimientoCompraConfiguration : IEntityTypeConfiguration<RequerimientoCompra>
{
    public void Configure(EntityTypeBuilder<RequerimientoCompra> b)
    {
        b.ToTable("requerimiento_compra");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SolicitanteId).HasColumnName("solicitante_id");
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>();
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(500);
        b.Property(x => x.FechaCreacion).HasColumnName("fecha_creacion");
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.RequerimientoId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class RequerimientoDetalleConfiguration : IEntityTypeConfiguration<RequerimientoDetalle>
{
    public void Configure(EntityTypeBuilder<RequerimientoDetalle> b)
    {
        b.ToTable("requerimiento_compra_detalle");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RequerimientoId).HasColumnName("requerimiento_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)");
        b.Property(x => x.CantidadNoIngresada).HasColumnName("cantidad_no_ingresada").HasColumnType("numeric(12,3)");
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(300);
    }
}

public sealed class CompraConfiguration : IEntityTypeConfiguration<Compra>
{
    public void Configure(EntityTypeBuilder<Compra> b)
    {
        b.ToTable("compra");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.ProveedorId).HasColumnName("proveedor_id");
        b.Property(x => x.RequerimientoId).HasColumnName("requerimiento_id");
        b.Property(x => x.NumeroFactura).HasColumnName("numero_factura").HasMaxLength(50);
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>();
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(500);
        b.Property(x => x.FechaCompra).HasColumnName("fecha_compra");
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.CompraId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class CompraDetalleConfiguration : IEntityTypeConfiguration<CompraDetalle>
{
    public void Configure(EntityTypeBuilder<CompraDetalle> b)
    {
        b.ToTable("compra_detalle");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.CompraId).HasColumnName("compra_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)");
        b.Property(x => x.CostoUnitario).HasColumnName("costo_unitario").HasColumnType("numeric(12,2)");
    }
}
'@

W 'Modules\Compras\Compras.Infrastructure\Persistence\RequerimientoRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Compras.Application.Requerimientos;
using Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Compras.Infrastructure.Persistence;

internal sealed class RequerimientoRepository : IRequerimientoRepository
{
    private readonly AppDbContext _db;
    public RequerimientoRepository(AppDbContext db) => _db = db;

    public Task<RequerimientoCompra?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<RequerimientoCompra>().Include(r => r.Detalles)
              .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task AgregarAsync(RequerimientoCompra r, CancellationToken ct)
        => await _db.Set<RequerimientoCompra>().AddAsync(r, ct);
}
'@

W 'Modules\Compras\Compras.Infrastructure\Persistence\CompraRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Compras.Application.Requerimientos;
using Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Compras.Infrastructure.Persistence;

internal sealed class CompraRepository : ICompraRepository
{
    private readonly AppDbContext _db;
    public CompraRepository(AppDbContext db) => _db = db;

    public Task<Compra?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<Compra>().Include(c => c.Detalles)
              .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AgregarAsync(Compra c, CancellationToken ct)
        => await _db.Set<Compra>().AddAsync(c, ct);
}
'@

W 'Modules\Compras\Compras.Infrastructure\DependencyInjection.cs' @'
using Compras.Application.Requerimientos;
using Compras.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Compras.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddComprasModule(this IServiceCollection services)
    {
        services.AddScoped<IRequerimientoRepository, RequerimientoRepository>();
        services.AddScoped<ICompraRepository, CompraRepository>();
        services.AddScoped<CrearRequerimientoUseCase>();
        services.AddScoped<AprobarRequerimientoUseCase>();
        services.AddScoped<RegistrarCompraUseCase>();
        return services;
    }
}
'@

W 'Modules\Compras\Compras.Api\ComprasEndpoints.cs' @'
using Compras.Application.Requerimientos;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Compras.Api;

public static class ComprasEndpoints
{
    public static IEndpointRouteBuilder MapComprasEndpoints(this IEndpointRouteBuilder app)
    {
        var req = app.MapGroup("/api/v1/requerimientos").RequireAuthorization();
        var cmp = app.MapGroup("/api/v1/compras").RequireAuthorization();

        req.MapPost("/", async (CrearRequerimientoCommand cmd, CrearRequerimientoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        req.MapPost("/{id:int}/aprobar", async (int id,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            AprobarRequerimientoUseCase uc, CancellationToken ct) =>
        {
            int userId = int.TryParse(ctx.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var r = await uc.ExecuteAsync(new AprobarRequerimientoCommand(id, userId), ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        cmp.MapPost("/", async (RegistrarCompraCommand cmd, RegistrarCompraUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}
'@

Write-Host "Compras files done"
