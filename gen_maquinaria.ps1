$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'
function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── DOMAIN ───────────────────────────────────────────────────────────────────
W 'Modules\Maquinaria\Maquinaria.Domain\Entities\Equipo.cs' @'
using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public sealed class Equipo : AggregateRoot<int>
{
    public string Codigo        { get; private set; } = "";
    public string Nombre        { get; private set; } = "";
    public string? Clase        { get; private set; }
    public string? Tipo         { get; private set; }
    public string MedidaControl { get; private set; } = "HORAS"; // HORAS | KM
    public decimal LecturaActual { get; private set; }
    public decimal IntervaloMantenimiento { get; private set; }
    public decimal ConsumoCombustibleRef  { get; private set; }
    public bool Activo          { get; private set; }

    private Equipo() { }

    public static Equipo Crear(string codigo, string nombre, string? clase, string? tipo,
        string medida, decimal lecturaActual, decimal intervalo, decimal consumoRef)
    {
        Guard.NotNullOrWhiteSpace(codigo, nameof(codigo));
        Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        return new Equipo
        {
            Codigo                 = codigo,
            Nombre                 = nombre,
            Clase                  = clase,
            Tipo                   = tipo,
            MedidaControl          = medida,
            LecturaActual          = lecturaActual,
            IntervaloMantenimiento = intervalo,
            ConsumoCombustibleRef  = consumoRef,
            Activo                 = true
        };
    }

    public void ActualizarLectura(decimal nuevaLectura)
    {
        Guard.NonNegative(nuevaLectura, nameof(nuevaLectura));
        LecturaActual = nuevaLectura;
    }

    public void Desactivar() => Activo = false;
}
'@

W 'Modules\Maquinaria\Maquinaria.Domain\Entities\Mantenimiento.cs' @'
using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public sealed class Mantenimiento : AggregateRoot<int>
{
    private readonly List<MantenimientoRepuesto> _repuestos = new();

    public int    EquipoId       { get; private set; }
    public decimal LecturaAlMantener { get; private set; }
    public string? Descripcion   { get; private set; }
    public DateTime FechaRealizacion { get; private set; }
    public int    UsuarioId      { get; private set; }

    public IReadOnlyList<MantenimientoRepuesto> Repuestos => _repuestos.AsReadOnly();

    private Mantenimiento() { }

    public static Mantenimiento Crear(int equipoId, decimal lectura,
        string? descripcion, DateTime fecha, int usuarioId)
    {
        Guard.Positive(equipoId, nameof(equipoId));
        return new Mantenimiento
        {
            EquipoId            = equipoId,
            LecturaAlMantener   = lectura,
            Descripcion         = descripcion,
            FechaRealizacion    = fecha,
            UsuarioId           = usuarioId
        };
    }

    public void AgregarRepuesto(int productoId, decimal cantidad, decimal costoUnitario)
        => _repuestos.Add(MantenimientoRepuesto.Crear(Id, productoId, cantidad, costoUnitario));

    public void SetId(int id) { Id = id; }
}
'@

W 'Modules\Maquinaria\Maquinaria.Domain\Entities\MantenimientoRepuesto.cs' @'
using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public sealed class MantenimientoRepuesto : Entity<int>
{
    public int MantenimientoId { get; private set; }
    public int ProductoId      { get; private set; }
    public decimal Cantidad    { get; private set; }
    public decimal CostoUnitario { get; private set; }

    private MantenimientoRepuesto() { }

    public static MantenimientoRepuesto Crear(int mantId, int productoId, decimal cantidad, decimal costo)
        => new() { MantenimientoId = mantId, ProductoId = productoId, Cantidad = cantidad, CostoUnitario = costo };
}
'@

W 'Modules\Maquinaria\Maquinaria.Domain\Entities\MaquinariaErrors.cs' @'
using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public static class MaquinariaErrors
{
    public static readonly Error EquipoNoEncontrado         = new("Maquinaria.EquipoNoEncontrado", "El equipo no existe.");
    public static readonly Error MantenimientoNoEncontrado  = new("Maquinaria.MantNoEncontrado",   "El mantenimiento no existe.");
}
'@

# ─── APPLICATION ──────────────────────────────────────────────────────────────
W 'Modules\Maquinaria\Maquinaria.Application\Equipos\IEquipoRepository.cs' @'
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public interface IEquipoRepository
{
    Task<Equipo?> ObtenerAsync(int id, CancellationToken ct);
    Task AgregarAsync(Equipo e, CancellationToken ct);
    Task<IReadOnlyList<Equipo>> ListarActivosAsync(CancellationToken ct);
}
'@

W 'Modules\Maquinaria\Maquinaria.Application\Equipos\CrearEquipoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public sealed record CrearEquipoCommand(
    string Codigo, string Nombre, string? Clase, string? Tipo,
    string MedidaControl, decimal LecturaActual,
    decimal IntervaloMantenimiento, decimal ConsumoCombustibleRef);

public sealed class CrearEquipoUseCase : ICommandUseCase<CrearEquipoCommand>
{
    private readonly IEquipoRepository _repo;
    private readonly IIdGenerator _idGen;
    private readonly IUnitOfWork _uow;

    public CrearEquipoUseCase(IEquipoRepository repo, IIdGenerator idGen, IUnitOfWork uow)
    { _repo = repo; _idGen = idGen; _uow = uow; }

    public async Task<Result> ExecuteAsync(CrearEquipoCommand cmd, CancellationToken ct = default)
    {
        var e = Equipo.Crear(cmd.Codigo, cmd.Nombre, cmd.Clase, cmd.Tipo,
            cmd.MedidaControl, cmd.LecturaActual, cmd.IntervaloMantenimiento, cmd.ConsumoCombustibleRef);
        // Equipo inherits AggregateRoot<int> which uses Id property
        await _repo.AgregarAsync(e, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Maquinaria\Maquinaria.Application\Mantenimientos\IMantenimientoRepository.cs' @'
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Mantenimientos;

public interface IMantenimientoRepository
{
    Task<Mantenimiento?> ObtenerConRepuestosAsync(int id, CancellationToken ct);
    Task AgregarAsync(Mantenimiento m, CancellationToken ct);
}
'@

W 'Modules\Maquinaria\Maquinaria.Application\Mantenimientos\RegistrarMantenimientoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;
using Maquinaria.Application.Equipos;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Mantenimientos;

public sealed record RepuestoInput(int ProductoId, decimal Cantidad, decimal CostoUnitario);

public sealed record RegistrarMantenimientoCommand(
    int EquipoId, decimal LecturaNueva, string? Descripcion,
    IReadOnlyList<RepuestoInput> Repuestos, int UsuarioId);

public sealed class RegistrarMantenimientoUseCase : ICommandUseCase<RegistrarMantenimientoCommand>
{
    private readonly IMantenimientoRepository _repo;
    private readonly IEquipoRepository _equipoRepo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarMantenimientoUseCase(IMantenimientoRepository repo, IEquipoRepository equipoRepo,
        IStockService stock, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _equipoRepo = equipoRepo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(RegistrarMantenimientoCommand cmd, CancellationToken ct = default)
    {
        var equipo = await _equipoRepo.ObtenerAsync(cmd.EquipoId, ct);
        if (equipo is null) return Result.Fail(MaquinariaErrors.EquipoNoEncontrado);

        var mant = Mantenimiento.Crear(cmd.EquipoId, cmd.LecturaNueva, cmd.Descripcion, _clock.UtcNow, cmd.UsuarioId);
        var id = await _idGen.NextIntAsync("mantenimiento", "id", ct);
        mant.SetId(id);

        foreach (var r in (cmd.Repuestos ?? []).OrderBy(x => x.ProductoId))
        {
            mant.AgregarRepuesto(r.ProductoId, r.Cantidad, r.CostoUnitario);
            var sr = await _stock.DescontarAsync(
                r.ProductoId, r.Cantidad, TipoMovimiento.MANTENIMIENTO,
                $"MANT-{id}", cmd.Descripcion, cmd.UsuarioId, ct);
            if (sr.IsFailure) return sr;
        }

        equipo.ActualizarLectura(cmd.LecturaNueva);
        await _repo.AgregarAsync(mant, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Maquinaria\Maquinaria.Application\Equipos\ListarEquiposUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public sealed record EquipoDto(
    int Id, string Codigo, string Nombre, string? Clase, string? Tipo,
    string MedidaControl, decimal LecturaActual, decimal IntervaloMantenimiento);

public sealed class ListarEquiposUseCase : IUseCase<bool, IReadOnlyList<EquipoDto>>
{
    private readonly IEquipoRepository _repo;
    public ListarEquiposUseCase(IEquipoRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<EquipoDto>>> ExecuteAsync(bool _, CancellationToken ct = default)
    {
        var equipos = await _repo.ListarActivosAsync(ct);
        var dtos = equipos.Select(e => new EquipoDto(
            e.Id, e.Codigo, e.Nombre, e.Clase, e.Tipo,
            e.MedidaControl, e.LecturaActual, e.IntervaloMantenimiento
        )).ToList();
        return Result.Ok<IReadOnlyList<EquipoDto>>(dtos);
    }
}
'@

# ─── INFRASTRUCTURE ──────────────────────────────────────────────────────────
W 'Modules\Maquinaria\Maquinaria.Infrastructure\Persistence\Configurations\MaquinariaConfigurations.cs' @'
using Maquinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maquinaria.Infrastructure.Persistence.Configurations;

public sealed class EquipoConfiguration : IEntityTypeConfiguration<Equipo>
{
    public void Configure(EntityTypeBuilder<Equipo> b)
    {
        b.ToTable("equipo");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Codigo).HasColumnName("codigo").HasMaxLength(30).IsRequired();
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(150).IsRequired();
        b.Property(x => x.Clase).HasColumnName("clase").HasMaxLength(50);
        b.Property(x => x.Tipo).HasColumnName("tipo").HasMaxLength(50);
        b.Property(x => x.MedidaControl).HasColumnName("medida_control").HasMaxLength(10);
        b.Property(x => x.LecturaActual).HasColumnName("lectura_actual").HasColumnType("numeric(12,2)");
        b.Property(x => x.IntervaloMantenimiento).HasColumnName("intervalo_mantenimiento").HasColumnType("numeric(12,2)");
        b.Property(x => x.ConsumoCombustibleRef).HasColumnName("consumo_combustible_ref").HasColumnType("numeric(8,2)");
        b.Property(x => x.Activo).HasColumnName("activo");
    }
}

public sealed class MantenimientoConfiguration : IEntityTypeConfiguration<Mantenimiento>
{
    public void Configure(EntityTypeBuilder<Mantenimiento> b)
    {
        b.ToTable("mantenimiento");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.EquipoId).HasColumnName("equipo_id");
        b.Property(x => x.LecturaAlMantener).HasColumnName("lectura_al_mantener").HasColumnType("numeric(12,2)");
        b.Property(x => x.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
        b.Property(x => x.FechaRealizacion).HasColumnName("fecha_realizacion");
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.HasMany(x => x.Repuestos).WithOne().HasForeignKey(r => r.MantenimientoId);
        b.Navigation(x => x.Repuestos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class MantenimientoRepuestoConfiguration : IEntityTypeConfiguration<MantenimientoRepuesto>
{
    public void Configure(EntityTypeBuilder<MantenimientoRepuesto> b)
    {
        b.ToTable("mantenimiento_repuesto");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.MantenimientoId).HasColumnName("mantenimiento_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)");
        b.Property(x => x.CostoUnitario).HasColumnName("costo_unitario").HasColumnType("numeric(12,2)");
    }
}
'@

W 'Modules\Maquinaria\Maquinaria.Infrastructure\Persistence\EquipoRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Maquinaria.Application.Equipos;
using Maquinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maquinaria.Infrastructure.Persistence;

internal sealed class EquipoRepository : IEquipoRepository
{
    private readonly AppDbContext _db;
    public EquipoRepository(AppDbContext db) => _db = db;

    public Task<Equipo?> ObtenerAsync(int id, CancellationToken ct)
        => _db.Set<Equipo>().FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task AgregarAsync(Equipo e, CancellationToken ct)
        => await _db.Set<Equipo>().AddAsync(e, ct);

    public async Task<IReadOnlyList<Equipo>> ListarActivosAsync(CancellationToken ct)
        => await _db.Set<Equipo>().AsNoTracking().Where(e => e.Activo).ToListAsync(ct);
}
'@

W 'Modules\Maquinaria\Maquinaria.Infrastructure\Persistence\MantenimientoRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Maquinaria.Application.Mantenimientos;
using Maquinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maquinaria.Infrastructure.Persistence;

internal sealed class MantenimientoRepository : IMantenimientoRepository
{
    private readonly AppDbContext _db;
    public MantenimientoRepository(AppDbContext db) => _db = db;

    public Task<Mantenimiento?> ObtenerConRepuestosAsync(int id, CancellationToken ct)
        => _db.Set<Mantenimiento>().Include(m => m.Repuestos)
              .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task AgregarAsync(Mantenimiento m, CancellationToken ct)
        => await _db.Set<Mantenimiento>().AddAsync(m, ct);
}
'@

W 'Modules\Maquinaria\Maquinaria.Infrastructure\DependencyInjection.cs' @'
using Maquinaria.Application.Equipos;
using Maquinaria.Application.Mantenimientos;
using Maquinaria.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Maquinaria.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMaquinariaModule(this IServiceCollection services)
    {
        services.AddScoped<IEquipoRepository, EquipoRepository>();
        services.AddScoped<IMantenimientoRepository, MantenimientoRepository>();
        services.AddScoped<CrearEquipoUseCase>();
        services.AddScoped<ListarEquiposUseCase>();
        services.AddScoped<RegistrarMantenimientoUseCase>();
        return services;
    }
}
'@

W 'Modules\Maquinaria\Maquinaria.Api\MaquinariaEndpoints.cs' @'
using Maquinaria.Application.Equipos;
using Maquinaria.Application.Mantenimientos;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Maquinaria.Api;

public static class MaquinariaEndpoints
{
    public static IEndpointRouteBuilder MapMaquinariaEndpoints(this IEndpointRouteBuilder app)
    {
        var eqp = app.MapGroup("/api/v1/equipos").RequireAuthorization();
        var mnt = app.MapGroup("/api/v1/mantenimientos").RequireAuthorization();

        eqp.MapGet("/", async (ListarEquiposUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(true, ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        eqp.MapPost("/", async (CrearEquipoCommand cmd, CrearEquipoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        mnt.MapPost("/", async (RegistrarMantenimientoCommand cmd, RegistrarMantenimientoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}
'@

Write-Host "Maquinaria files done"
