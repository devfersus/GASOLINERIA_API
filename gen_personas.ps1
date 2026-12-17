$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
function W($rel, $content) {
    $path = "$BASE\$rel"
    New-Item -ItemType Directory -Force -Path (Split-Path $path) | Out-Null
    Set-Content -Path $path -Value $content -Encoding UTF8
    Write-Host "  -> $([System.IO.Path]::GetFileName($rel))"
}

W 'src\Modules\Personas\Personas.Domain\Entities\Persona.cs' @'
using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Persona : Entity<int>
{
    public int TipoPersona { get; private set; }
    public string NombreRazonSocial { get; private set; } = default!;
    public string? ApellidoPaterno { get; private set; }
    public string? ApellidoMaterno { get; private set; }
    public string? NombreComercial { get; private set; }
    public string? Correo { get; private set; }
    public string? Telefono { get; private set; }
    public string? CodigoPais { get; private set; }
    public string? Direccion { get; private set; }

    private Persona() { }

    public static Persona Crear(int id, int tipo, string nombre,
        string? correo = null, string? telefono = null, string? codigoPais = null)
        => new() { Id = id, TipoPersona = tipo,
                   NombreRazonSocial = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   Correo = correo, Telefono = telefono, CodigoPais = codigoPais };
}
'@

W 'src\Modules\Personas\Personas.Domain\Entities\Trabajador.cs' @'
using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Trabajador : Entity<int>
{
    public string Nombre { get; private set; } = default!;
    public string? Dni { get; private set; }
    public string? Cargo { get; private set; }
    public string? Telefono { get; private set; }
    public int? UsuarioId { get; private set; }
    public int? CarpetaId { get; private set; }
    public bool Activo { get; private set; }

    private Trabajador() { }

    public static Trabajador Crear(int id, string nombre, string? dni, string? cargo,
        string? telefono, int? usuarioId, int? carpetaId)
        => new() { Id = id, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   Dni = dni, Cargo = cargo, Telefono = telefono,
                   UsuarioId = usuarioId, CarpetaId = carpetaId, Activo = true };

    public void Actualizar(string nombre, string? dni, string? cargo, string? telefono,
        int? usuarioId, int? carpetaId, bool activo)
    {
        Nombre = nombre; Dni = dni; Cargo = cargo; Telefono = telefono;
        UsuarioId = usuarioId; CarpetaId = carpetaId; Activo = activo;
    }
}
'@

W 'src\Modules\Personas\Personas.Domain\Entities\Carpeta.cs' @'
using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Carpeta : Entity<int>
{
    public string Nombre { get; private set; } = default!;
    public int? ResponsableId { get; private set; }
    public int? ClienteId { get; private set; }
    public bool Activo { get; private set; }

    private Carpeta() { }

    public static Carpeta Crear(int id, string nombre, int? responsableId, int? clienteId)
        => new() { Id = id, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   ResponsableId = responsableId, ClienteId = clienteId, Activo = true };

    public void Actualizar(string nombre, int? responsableId, bool activo)
    { Nombre = nombre; ResponsableId = responsableId; Activo = activo; }
}
'@

W 'src\Modules\Personas\Personas.Domain\Entities\Proveedor.cs' @'
using Almacen.SharedKernel;

namespace Personas.Domain.Entities;

public sealed class Proveedor : Entity<int>
{
    public int PersonaId { get; private set; }
    public bool Activo { get; private set; }

    private Proveedor() { }

    public static Proveedor Crear(int idInterno, int personaId)
        => new() { Id = idInterno, PersonaId = personaId, Activo = true };
}
'@

W 'src\Modules\Personas\Personas.Domain\PersonasErrors.cs' @'
using Almacen.SharedKernel;

namespace Personas.Domain;

public static class PersonasErrors
{
    public static Error TrabajadorNoEncontrado(int id) =>
        new("trabajador.no_encontrado", $"No existe el trabajador con id {id}.");
    public static Error CarpetaNoEncontrada(int id) =>
        new("carpeta.no_encontrada", $"No existe la carpeta con id {id}.");
}
'@

W 'src\Modules\Personas\Personas.Application\Trabajadores\CrearTrabajadorUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Trabajadores;

public sealed record CrearTrabajadorCommand(
    string Nombre, string? Dni, string? Cargo,
    string? Telefono, int? UsuarioId, int? CarpetaId);

public sealed record CrearTrabajadorResponse(int Id);

public interface ITrabajadorRepository
{
    Task<Trabajador?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Trabajador>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Trabajador t, CancellationToken ct);
}

public sealed class CrearTrabajadorUseCase : IUseCase<CrearTrabajadorCommand, CrearTrabajadorResponse>
{
    private readonly ITrabajadorRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;

    public CrearTrabajadorUseCase(ITrabajadorRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearTrabajadorResponse>> ExecuteAsync(
        CrearTrabajadorCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id = await _ids.NextIntAsync("trabajador", "id", ct);
            var t = Trabajador.Crear(id, cmd.Nombre, cmd.Dni, cmd.Cargo,
                cmd.Telefono, cmd.UsuarioId, cmd.CarpetaId);
            await _repo.AgregarAsync(t, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearTrabajadorResponse>.Ok(new CrearTrabajadorResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
'@

W 'src\Modules\Personas\Personas.Application\Trabajadores\ListarTrabajadoresUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Trabajadores;

public sealed record ListarTrabajadoresQuery();
public sealed record TrabajadorDto(int Id, string Nombre, string? Dni, string? Cargo, int? CarpetaId, bool Activo);

public sealed class ListarTrabajadoresUseCase : IUseCase<ListarTrabajadoresQuery, IReadOnlyList<TrabajadorDto>>
{
    private readonly ITrabajadorRepository _repo;
    public ListarTrabajadoresUseCase(ITrabajadorRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<TrabajadorDto>>> ExecuteAsync(
        ListarTrabajadoresQuery q, CancellationToken ct = default)
    {
        var list = await _repo.ListarAsync(ct);
        return Result<IReadOnlyList<TrabajadorDto>>.Ok(
            list.Select(t => new TrabajadorDto(t.Id, t.Nombre, t.Dni, t.Cargo, t.CarpetaId, t.Activo))
                .ToList());
    }
}
'@

W 'src\Modules\Personas\Personas.Application\Carpetas\CrearCarpetaUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Carpetas;

public sealed record CrearCarpetaCommand(string Nombre, int? ResponsableId, int? ClienteId);
public sealed record CrearCarpetaResponse(int Id);

public interface ICarpetaRepository
{
    Task<Carpeta?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Carpeta>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Carpeta c, CancellationToken ct);
}

public sealed class CrearCarpetaUseCase : IUseCase<CrearCarpetaCommand, CrearCarpetaResponse>
{
    private readonly ICarpetaRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;

    public CrearCarpetaUseCase(ICarpetaRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearCarpetaResponse>> ExecuteAsync(
        CrearCarpetaCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id = await _ids.NextIntAsync("carpeta", "id", ct);
            var c = Carpeta.Crear(id, cmd.Nombre, cmd.ResponsableId, cmd.ClienteId);
            await _repo.AgregarAsync(c, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearCarpetaResponse>.Ok(new CrearCarpetaResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
'@

W 'src\Modules\Personas\Personas.Infrastructure\Persistence\Configurations\PersonasConfigurations.cs' @'
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence.Configurations;

public sealed class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("persona");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.TipoPersona).HasColumnName("tipo_persona");
        builder.Property(p => p.NombreRazonSocial).HasColumnName("nombre_razon_social").HasMaxLength(200);
        builder.Property(p => p.ApellidoPaterno).HasColumnName("apellido_paterno");
        builder.Property(p => p.ApellidoMaterno).HasColumnName("apellido_materno");
        builder.Property(p => p.NombreComercial).HasColumnName("nombre_comercial");
        builder.Property(p => p.Correo).HasColumnName("correo").HasMaxLength(150);
        builder.Property(p => p.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(p => p.CodigoPais).HasColumnName("codigo_pais");
        builder.Property(p => p.Direccion).HasColumnName("direccion");
    }
}

public sealed class TrabajadorConfiguration : IEntityTypeConfiguration<Trabajador>
{
    public void Configure(EntityTypeBuilder<Trabajador> builder)
    {
        builder.ToTable("trabajador");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.Nombre).HasColumnName("nombre").HasMaxLength(150);
        builder.Property(t => t.Dni).HasColumnName("dni").HasMaxLength(15);
        builder.Property(t => t.Cargo).HasColumnName("cargo").HasMaxLength(80);
        builder.Property(t => t.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(t => t.UsuarioId).HasColumnName("usuario_id");
        builder.Property(t => t.CarpetaId).HasColumnName("carpeta_id");
        builder.Property(t => t.Activo).HasColumnName("activo");
    }
}

public sealed class CarpetaConfiguration : IEntityTypeConfiguration<Carpeta>
{
    public void Configure(EntityTypeBuilder<Carpeta> builder)
    {
        builder.ToTable("carpeta");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(80);
        builder.Property(c => c.ResponsableId).HasColumnName("responsable_id");
        builder.Property(c => c.ClienteId).HasColumnName("cliente_id");
        builder.Property(c => c.Activo).HasColumnName("activo");
    }
}

public sealed class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("proveedor");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id_interno");
        builder.Property(p => p.PersonaId).HasColumnName("persona_id");
        builder.Property(p => p.Activo).HasColumnName("activo");
    }
}
'@

W 'src\Modules\Personas\Personas.Infrastructure\Persistence\TrabajadorRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Personas.Application.Trabajadores;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence;

public sealed class TrabajadorRepository : ITrabajadorRepository
{
    private readonly AppDbContext _db;
    public TrabajadorRepository(AppDbContext db) => _db = db;

    public async Task<Trabajador?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Trabajador>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Trabajador>> ListarAsync(CancellationToken ct)
        => await _db.Set<Trabajador>().AsNoTracking().Where(t => t.Activo).ToListAsync(ct);

    public async Task AgregarAsync(Trabajador t, CancellationToken ct)
        => await _db.Set<Trabajador>().AddAsync(t, ct);
}
'@

W 'src\Modules\Personas\Personas.Infrastructure\Persistence\CarpetaRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Personas.Application.Carpetas;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence;

public sealed class CarpetaRepository : ICarpetaRepository
{
    private readonly AppDbContext _db;
    public CarpetaRepository(AppDbContext db) => _db = db;

    public async Task<Carpeta?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Carpeta>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Carpeta>> ListarAsync(CancellationToken ct)
        => await _db.Set<Carpeta>().AsNoTracking().Where(c => c.Activo).ToListAsync(ct);

    public async Task AgregarAsync(Carpeta c, CancellationToken ct)
        => await _db.Set<Carpeta>().AddAsync(c, ct);
}
'@

W 'src\Modules\Personas\Personas.Infrastructure\DependencyInjection.cs' @'
using Microsoft.Extensions.DependencyInjection;
using Personas.Application.Carpetas;
using Personas.Application.Trabajadores;
using Personas.Infrastructure.Persistence;

namespace Personas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPersonasModule(this IServiceCollection services)
    {
        services.AddScoped<ITrabajadorRepository, TrabajadorRepository>();
        services.AddScoped<ICarpetaRepository, CarpetaRepository>();
        services.AddScoped<CrearTrabajadorUseCase>();
        services.AddScoped<ListarTrabajadoresUseCase>();
        services.AddScoped<CrearCarpetaUseCase>();
        return services;
    }
}
'@

W 'src\Modules\Personas\Personas.Api\PersonasEndpoints.cs' @'
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Personas.Application.Carpetas;
using Personas.Application.Trabajadores;

namespace Personas.Api;

public static class PersonasEndpoints
{
    public static IEndpointRouteBuilder MapPersonasEndpoints(this IEndpointRouteBuilder app)
    {
        var trabajadores = app.MapGroup("/api/v1/personas/trabajadores")
            .WithTags("Personas").RequireAuthorization();

        trabajadores.MapGet("/", async ([FromServices] ListarTrabajadoresUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarTrabajadoresQuery(), ct);
            return Results.Ok(r.Value);
        });

        trabajadores.MapPost("/", async (
            [FromBody] CrearTrabajadorCommand cmd,
            [FromServices] CrearTrabajadorUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Created($"/api/v1/personas/trabajadores/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 400);
        });

        var carpetas = app.MapGroup("/api/v1/personas/carpetas")
            .WithTags("Personas").RequireAuthorization();

        carpetas.MapPost("/", async (
            [FromBody] CrearCarpetaCommand cmd,
            [FromServices] CrearCarpetaUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Created($"/api/v1/personas/carpetas/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 400);
        });

        return app;
    }
}
'@

Write-Host "Personas files done"
