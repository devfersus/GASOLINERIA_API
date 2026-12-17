$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'
function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── DOMAIN ───────────────────────────────────────────────────────────────────
W 'Modules\Combustible\Combustible.Domain\Entities\Tanque.cs' @'
using Almacen.SharedKernel;

namespace Combustible.Domain.Entities;

public sealed class Tanque : AggregateRoot<int>
{
    public string Nombre         { get; private set; } = "";
    public int    ProductoId     { get; private set; }
    public decimal CapacidadTotal{ get; private set; }
    public bool   Activo         { get; private set; }

    private Tanque() { }

    public static Tanque Crear(string nombre, int productoId, decimal capacidad)
    {
        Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(capacidad, nameof(capacidad));
        return new Tanque { Nombre = nombre, ProductoId = productoId, CapacidadTotal = capacidad, Activo = true };
    }
}
'@

W 'Modules\Combustible\Combustible.Domain\Entities\Abastecimiento.cs' @'
using Almacen.SharedKernel;

namespace Combustible.Domain.Entities;

public sealed class Abastecimiento : AggregateRoot<int>
{
    public int    EquipoId       { get; private set; }
    public int    ProductoId     { get; private set; }
    public decimal Galones       { get; private set; }
    public decimal HorasTrabajadas { get; private set; }
    public string? Observacion   { get; private set; }
    public DateTime FechaAbastecimiento { get; private set; }
    public int    UsuarioId      { get; private set; }

    private Abastecimiento() { }

    public static Abastecimiento Crear(int equipoId, int productoId, decimal galones,
        decimal horasTrabajadas, string? obs, DateTime fecha, int usuarioId)
    {
        Guard.Positive(equipoId, nameof(equipoId));
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(galones, nameof(galones));
        return new Abastecimiento
        {
            EquipoId            = equipoId,
            ProductoId          = productoId,
            Galones             = galones,
            HorasTrabajadas     = horasTrabajadas,
            Observacion         = obs,
            FechaAbastecimiento = fecha,
            UsuarioId           = usuarioId
        };
    }

    public void SetId(int id) { Id = id; }
}
'@

W 'Modules\Combustible\Combustible.Domain\Entities\CombustibleErrors.cs' @'
using Almacen.SharedKernel;

namespace Combustible.Domain.Entities;

public static class CombustibleErrors
{
    public static readonly Error TanqueNoEncontrado   = new("Combustible.TanqueNoEncontrado",   "El tanque no existe.");
    public static readonly Error StockInsuficiente    = new("Combustible.StockInsuficiente",    "Stock de combustible insuficiente.");
}
'@

# ─── APPLICATION ──────────────────────────────────────────────────────────────
W 'Modules\Combustible\Combustible.Application\Tanques\ITanqueRepository.cs' @'
using Combustible.Domain.Entities;

namespace Combustible.Application.Tanques;

public interface ITanqueRepository
{
    Task<Tanque?> ObtenerAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Tanque>> ListarActivosAsync(CancellationToken ct);
}
'@

W 'Modules\Combustible\Combustible.Application\Abastecimientos\IAbastecimientoRepository.cs' @'
using Combustible.Domain.Entities;

namespace Combustible.Application.Abastecimientos;

public interface IAbastecimientoRepository
{
    Task AgregarAsync(Abastecimiento a, CancellationToken ct);
    Task<IReadOnlyList<Abastecimiento>> ListarPorFechaAsync(DateTime fecha, CancellationToken ct);
}
'@

W 'Modules\Combustible\Combustible.Application\Abastecimientos\RegistrarAbastecimientoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Combustible.Domain.Entities;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Combustible.Application.Abastecimientos;

public sealed record RegistrarAbastecimientoCommand(
    int EquipoId,
    int ProductoId,
    decimal Galones,
    decimal HorasTrabajadas,
    string? Observacion,
    int UsuarioId);

public sealed class RegistrarAbastecimientoUseCase : ICommandUseCase<RegistrarAbastecimientoCommand>
{
    private readonly IAbastecimientoRepository _repo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarAbastecimientoUseCase(IAbastecimientoRepository repo, IStockService stock,
        IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(RegistrarAbastecimientoCommand cmd, CancellationToken ct = default)
    {
        // Descontar stock del producto combustible
        var sr = await _stock.DescontarAsync(
            cmd.ProductoId, cmd.Galones, TipoMovimiento.ABASTECIMIENTO,
            $"ABAST-EQ{cmd.EquipoId}", cmd.Observacion, cmd.UsuarioId, ct);
        if (sr.IsFailure) return sr;

        var ab = Abastecimiento.Crear(cmd.EquipoId, cmd.ProductoId, cmd.Galones,
            cmd.HorasTrabajadas, cmd.Observacion, _clock.UtcNow, cmd.UsuarioId);
        var id = await _idGen.NextIntAsync("abastecimiento", "id", ct);
        ab.SetId(id);

        await _repo.AgregarAsync(ab, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Combustible\Combustible.Application\Tanques\EstadoTanqueUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Almacen.SharedKernel;
using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Combustible.Application.Tanques;

public sealed record EstadoTanqueDto(
    int TanqueId, string Nombre, int ProductoId,
    decimal CapacidadTotal, decimal StockActual, decimal PorcentajeOcupado);

public sealed class EstadoTanqueUseCase : IUseCase<bool, IReadOnlyList<EstadoTanqueDto>>
{
    private readonly ITanqueRepository _tanques;
    private readonly AppDbContext _db;

    public EstadoTanqueUseCase(ITanqueRepository tanques, AppDbContext db)
    { _tanques = tanques; _db = db; }

    public async Task<Result<IReadOnlyList<EstadoTanqueDto>>> ExecuteAsync(bool _, CancellationToken ct = default)
    {
        var tanques = await _tanques.ListarActivosAsync(ct);
        var result = new List<EstadoTanqueDto>();

        foreach (var t in tanques)
        {
            var stock = await _db.Database
                .SqlQueryRaw<decimal>("SELECT stock FROM stock_producto WHERE producto_id = {0}", t.ProductoId)
                .FirstOrDefaultAsync(ct);

            var pct = t.CapacidadTotal > 0 ? Math.Round(stock / t.CapacidadTotal * 100, 1) : 0m;
            result.Add(new EstadoTanqueDto(t.Id, t.Nombre, t.ProductoId, t.CapacidadTotal, stock, pct));
        }

        return Result.Ok<IReadOnlyList<EstadoTanqueDto>>(result);
    }
}
'@

# ─── INFRASTRUCTURE ──────────────────────────────────────────────────────────
W 'Modules\Combustible\Combustible.Infrastructure\Persistence\Configurations\CombustibleConfigurations.cs' @'
using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Combustible.Infrastructure.Persistence.Configurations;

public sealed class TanqueConfiguration : IEntityTypeConfiguration<Tanque>
{
    public void Configure(EntityTypeBuilder<Tanque> b)
    {
        b.ToTable("tanque");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        b.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        b.Property(x => x.CapacidadTotal).HasColumnName("capacidad_total").HasColumnType("numeric(12,2)");
        b.Property(x => x.Activo).HasColumnName("activo");
    }
}

public sealed class AbastecimientoConfiguration : IEntityTypeConfiguration<Abastecimiento>
{
    public void Configure(EntityTypeBuilder<Abastecimiento> b)
    {
        b.ToTable("abastecimiento");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.EquipoId).HasColumnName("equipo_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Galones).HasColumnName("galones").HasColumnType("numeric(12,3)");
        b.Property(x => x.HorasTrabajadas).HasColumnName("horas_trabajadas").HasColumnType("numeric(10,2)");
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(300);
        b.Property(x => x.FechaAbastecimiento).HasColumnName("fecha_abastecimiento");
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
    }
}
'@

W 'Modules\Combustible\Combustible.Infrastructure\Persistence\TanqueRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Combustible.Application.Tanques;
using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Combustible.Infrastructure.Persistence;

internal sealed class TanqueRepository : ITanqueRepository
{
    private readonly AppDbContext _db;
    public TanqueRepository(AppDbContext db) => _db = db;

    public Task<Tanque?> ObtenerAsync(int id, CancellationToken ct)
        => _db.Set<Tanque>().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Tanque>> ListarActivosAsync(CancellationToken ct)
        => await _db.Set<Tanque>().AsNoTracking().Where(t => t.Activo).ToListAsync(ct);
}
'@

W 'Modules\Combustible\Combustible.Infrastructure\Persistence\AbastecimientoRepository.cs' @'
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
}
'@

W 'Modules\Combustible\Combustible.Infrastructure\DependencyInjection.cs' @'
using Combustible.Application.Abastecimientos;
using Combustible.Application.Tanques;
using Combustible.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Combustible.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCombustibleModule(this IServiceCollection services)
    {
        services.AddScoped<ITanqueRepository, TanqueRepository>();
        services.AddScoped<IAbastecimientoRepository, AbastecimientoRepository>();
        services.AddScoped<RegistrarAbastecimientoUseCase>();
        services.AddScoped<EstadoTanqueUseCase>();
        return services;
    }
}
'@

W 'Modules\Combustible\Combustible.Api\CombustibleEndpoints.cs' @'
using Combustible.Application.Abastecimientos;
using Combustible.Application.Tanques;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Combustible.Api;

public static class CombustibleEndpoints
{
    public static IEndpointRouteBuilder MapCombustibleEndpoints(this IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("/api/v1/combustible").RequireAuthorization();

        grp.MapGet("/tanques", async (EstadoTanqueUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(true, ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapPost("/abastecimientos", async (
            RegistrarAbastecimientoCommand cmd,
            RegistrarAbastecimientoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}
'@

Write-Host "Combustible files done"
