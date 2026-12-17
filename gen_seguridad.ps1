$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'

function W($rel, $content) {
    $path = "$BASE\$rel"
    New-Item -ItemType Directory -Force -Path (Split-Path $path) | Out-Null
    Set-Content -Path $path -Value $content -Encoding UTF8
    Write-Host "  -> $rel"
}

# ---- Seguridad.Infrastructure Configurations ----
W 'src\Modules\Seguridad\Seguridad.Infrastructure\Persistence\Configurations\UsuarioConfiguration.cs' @'
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuario");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.IdInterno).HasColumnName("id_interno");
        builder.Property(u => u.Alias).HasColumnName("alias").HasMaxLength(60);
        builder.Property(u => u.PerfilId).HasColumnName("perfil_id");
        builder.Property(u => u.Nombre).HasColumnName("nombre").HasMaxLength(100);
        builder.Property(u => u.ApellidoPaterno).HasColumnName("apellido_paterno");
        builder.Property(u => u.ApellidoMaterno).HasColumnName("apellido_materno");
        builder.Property(u => u.Correo).HasColumnName("correo").HasMaxLength(150);
        builder.Property(u => u.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(u => u.CodigoPais).HasColumnName("codigo_pais").HasMaxLength(5);
        builder.Property(u => u.Camarero).HasColumnName("camarero");
        builder.Property(u => u.EsAsesor).HasColumnName("es_asesor");
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(200);
        builder.Property(u => u.Activo).HasColumnName("activo");
        builder.Ignore(u => u.NombreCompleto);
    }
}
'@

W 'src\Modules\Seguridad\Seguridad.Infrastructure\Persistence\Configurations\PerfilConfiguration.cs' @'
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguridad.Domain.Perfiles;

namespace Seguridad.Infrastructure.Persistence.Configurations;

public sealed class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("perfil");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.IdInterno).HasColumnName("id_interno");
        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(100);
    }
}
'@

W 'src\Modules\Seguridad\Seguridad.Infrastructure\Persistence\Configurations\ParametroConfiguration.cs' @'
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguridad.Infrastructure.Persistence.Entities;

namespace Seguridad.Infrastructure.Persistence.Configurations;

public sealed class ParametroConfiguration : IEntityTypeConfiguration<ParametroEntity>
{
    public void Configure(EntityTypeBuilder<ParametroEntity> builder)
    {
        builder.ToTable("parametro");
        builder.HasKey(p => p.Clave);
        builder.Property(p => p.Clave).HasColumnName("clave").HasMaxLength(60);
        builder.Property(p => p.Valor).HasColumnName("valor").HasMaxLength(200);
        builder.Property(p => p.Descripcion).HasColumnName("descripcion");
    }
}
'@

W 'src\Modules\Seguridad\Seguridad.Infrastructure\Persistence\PerfilRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Seguridad.Domain.Perfiles;

namespace Seguridad.Infrastructure.Persistence;

public sealed class PerfilRepository : IPerfilRepository
{
    private readonly AppDbContext _context;
    public PerfilRepository(AppDbContext context) => _context = context;

    public async Task<Perfil?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Set<Perfil>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Perfil>> ListarAsync(CancellationToken ct = default)
        => await _context.Set<Perfil>().AsNoTracking().ToListAsync(ct);

    public async Task AgregarAsync(Perfil perfil, CancellationToken ct = default)
        => await _context.Set<Perfil>().AddAsync(perfil, ct);
}
'@

W 'src\Modules\Seguridad\Seguridad.Infrastructure\DependencyInjection.cs' @'
using Microsoft.Extensions.DependencyInjection;
using Seguridad.Application.Auth.Login;
using Seguridad.Application.Auth.CambiarPassword;
using Seguridad.Application.Ports;
using Seguridad.Application.Usuarios.CrearUsuario;
using Seguridad.Application.Usuarios.ListarUsuarios;
using Seguridad.Domain.Usuarios;
using Seguridad.Domain.Perfiles;
using Seguridad.Infrastructure.Persistence;
using Seguridad.Infrastructure.Services;

namespace Seguridad.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSeguridadModule(this IServiceCollection services)
    {
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPerfilRepository, PerfilRepository>();
        services.AddScoped<IParametroRepository, ParametroRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<CambiarPasswordUseCase>();
        services.AddScoped<CrearUsuarioUseCase>();
        services.AddScoped<ListarUsuariosUseCase>();
        return services;
    }
}
'@

W 'src\Modules\Seguridad\Seguridad.Api\SeguridadEndpoints.cs' @'
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;
using Seguridad.Application.Auth.Login;
using Seguridad.Application.Auth.CambiarPassword;
using Seguridad.Application.Usuarios.CrearUsuario;
using Seguridad.Application.Usuarios.ListarUsuarios;

namespace Seguridad.Api;

public static class SeguridadEndpoints
{
    public static IEndpointRouteBuilder MapSeguridadEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/v1/auth").WithTags("Auth");

        auth.MapPost("/login", async (
            [FromBody] LoginRequest req,
            [FromServices] LoginUseCase uc,
            CancellationToken ct) =>
        {
            var result = await uc.ExecuteAsync(new LoginCommand(req.Alias, req.Password), ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Problem(detail: result.Error!.Description, statusCode: 401,
                    extensions: new Dictionary<string, object?> { ["code"] = result.Error.Code });
        }).AllowAnonymous();

        auth.MapGet("/me", (HttpContext ctx) =>
        {
            var id = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var alias = ctx.User.FindFirst(ClaimTypes.Name)?.Value;
            var perfil = ctx.User.FindFirst("perfil_id")?.Value;
            var rol = ctx.User.FindFirst(ClaimTypes.Role)?.Value;
            return Results.Ok(new { usuarioId = id, alias, perfilId = perfil, rolFuncional = rol });
        }).RequireAuthorization();

        auth.MapPost("/cambiar-password", async (
            [FromBody] CambiarPasswordRequest req,
            HttpContext ctx,
            [FromServices] CambiarPasswordUseCase uc,
            CancellationToken ct) =>
        {
            var userId = int.TryParse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;
            var result = await uc.ExecuteAsync(new CambiarPasswordCommand(userId, req.PasswordActual, req.PasswordNuevo), ct);
            return result.IsSuccess ? Results.NoContent()
                : Results.Problem(detail: result.Error!.Description, statusCode: 400,
                    extensions: new Dictionary<string, object?> { ["code"] = result.Error.Code });
        }).RequireAuthorization();

        // Usuarios CRUD
        var usuarios = app.MapGroup("/api/v1/seguridad/usuarios").WithTags("Seguridad").RequireAuthorization();

        usuarios.MapGet("/", async ([FromServices] ListarUsuariosUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarUsuariosQuery(), ct);
            return Results.Ok(r.Value);
        });

        usuarios.MapPost("/", async (
            [FromBody] CrearUsuarioCommand cmd,
            [FromServices] CrearUsuarioUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess
                ? Results.Created($"/api/v1/seguridad/usuarios/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 409,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        return app;
    }
}

public sealed record LoginRequest(string Alias, string Password);
public sealed record CambiarPasswordRequest(string PasswordActual, string PasswordNuevo);
'@

Write-Host "Seguridad files done"
