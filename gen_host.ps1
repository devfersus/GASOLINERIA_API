$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
$HOST_DIR = "$BASE\src\Host\Almacen.Api"
function W($rel, $content) {
    $full = "$HOST_DIR\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── appsettings.json ─────────────────────────────────────────────────────────
W '..\..\..\appsettings.json' @'
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=almacen;Username=postgres;Password=TU_PASSWORD_AQUI"
  },
  "Jwt": {
    "Key": "CAMBIA_ESTA_CLAVE_SECRETA_MINIMO_32_CARACTERES",
    "Issuer": "AlmacenApi",
    "Audience": "AlmacenFrontend",
    "DuracionMinutos": 480
  },
  "App": {
    "TimeZone": "America/Lima"
  },
  "Storage": {
    "BasePath": "uploads"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    }
  },
  "AllowedHosts": "*",
  "AllowedOrigins": [ "http://localhost:5173", "http://localhost:3000" ]
}
'@

W '..\..\..\appsettings.Development.json' @'
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=almacen;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Key": "desarrollo_clave_secreta_minimo_32_caracteres_ok",
    "Issuer": "AlmacenApi",
    "Audience": "AlmacenFrontend",
    "DuracionMinutos": 1440
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft.EntityFrameworkCore": "Information"
      }
    }
  }
}
'@

# ─── Middleware ───────────────────────────────────────────────────────────────
W 'Middleware\SecurityHeadersMiddleware.cs' @'
using Microsoft.AspNetCore.Http;

namespace Almacen.Api.Middleware;

public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Content-Type-Options"]    = "nosniff";
        context.Response.Headers["X-Frame-Options"]           = "DENY";
        context.Response.Headers["X-XSS-Protection"]          = "1; mode=block";
        context.Response.Headers["Referrer-Policy"]           = "strict-origin-when-cross-origin";
        context.Response.Headers["Permissions-Policy"]        = "geolocation=(), microphone=()";
        await _next(context);
    }
}
'@

W 'Middleware\DomainExceptionHandler.cs' @'
using Almacen.SharedKernel;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Almacen.Api.Middleware;

public sealed class DomainExceptionHandler : IExceptionHandler
{
    private readonly ILogger<DomainExceptionHandler> _log;
    public DomainExceptionHandler(ILogger<DomainExceptionHandler> log) => _log = log;

    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        if (ex is not DomainException domEx) return false;

        _log.LogWarning("DomainException: {Code} - {Desc}", domEx.Error.Code, domEx.Error.Description);

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title  = "Regla de negocio violada",
            Type   = "https://httpstatuses.com/422"
        };
        problem.Extensions["code"] = domEx.Error.Code;
        problem.Extensions["detail"] = domEx.Error.Description;

        ctx.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await ctx.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
'@

W 'Middleware\CorrelationIdMiddleware.cs' @'
using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace Almacen.Api.Middleware;

public sealed class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("N")[..12];

        context.Response.Headers["X-Correlation-Id"] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
            await _next(context);
    }
}
'@

# ─── Program.cs ──────────────────────────────────────────────────────────────
W 'Program.cs' @'
using Almacen.Api.Middleware;
using Almacen.Infrastructure.Common;
using Catalogo.Infrastructure;
using Combustible.Api;
using Combustible.Infrastructure;
using Compras.Api;
using Compras.Infrastructure;
using Inventario.Api;
using Inventario.Infrastructure;
using Almacen.Infrastructure;
using Almacen.Api;
using Maquinaria.Api;
using Maquinaria.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Personas.Infrastructure;
using Seguridad.Api;
using Seguridad.Infrastructure;
using Serilog;
using System.Text;
using Catalogo.Api;
using Personas.Api;

var builder = WebApplication.CreateBuilder(args);

// ── Serilog ──────────────────────────────────────────────────────────────────
builder.Host.UseSerilog((ctx, lc) =>
    lc.ReadFrom.Configuration(ctx.Configuration)
      .Enrich.FromLogContext()
      .WriteTo.Console());

// ── Database + Infrastructure ─────────────────────────────────────────────────
builder.Services.AddInfrastructureCommon(builder.Configuration);

// ── JWT ───────────────────────────────────────────────────────────────────────
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey     = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key no configurado.");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtSection["Issuer"],
            ValidAudience            = jwtSection["Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew                = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// ── CORS ──────────────────────────────────────────────────────────────────────
var origins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

// ── Swagger ───────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Almacen API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new()
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new()
    {
        {
            new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// ── Problem Details ──────────────────────────────────────────────────────────
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

// ── HttpContextAccessor ───────────────────────────────────────────────────────
builder.Services.AddHttpContextAccessor();

// ── Modulos ───────────────────────────────────────────────────────────────────
builder.Services.AddSeguridadModule(builder.Configuration);
builder.Services.AddCatalogoModule();
builder.Services.AddPersonasModule();
builder.Services.AddInventarioModule();
builder.Services.AddAlmacenModule();
builder.Services.AddComprasModule();
builder.Services.AddMaquinariaModule();
builder.Services.AddCombustibleModule();

// ── Health Checks ─────────────────────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddNpgsql(builder.Configuration.GetConnectionString("Default")!);

// ── Build ─────────────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// ── Endpoints por modulo ──────────────────────────────────────────────────────
app.MapSeguridadEndpoints();
app.MapCatalogoEndpoints();
app.MapPersonasEndpoints();
app.MapInventarioEndpoints();
app.MapAlmacenEndpoints();
app.MapComprasEndpoints();
app.MapMaquinariaEndpoints();
app.MapCombustibleEndpoints();

// ── Lookups ───────────────────────────────────────────────────────────────────
app.MapGet("/api/v1/lookups/productos-activos", async (
    Almacen.Infrastructure.Common.Persistence.AppDbContext db, CancellationToken ct) =>
{
    var items = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
        .ToListAsync(
            db.Set<Catalogo.Domain.Entities.Producto>()
              .Where(p => p.Activo)
              .OrderBy(p => p.Nombre)
              .Select(p => new { p.Id, p.Codigo, p.Nombre }),
            ct);
    return Results.Ok(items);
}).RequireAuthorization();

app.MapGet("/api/v1/config/empresa", async (
    Almacen.Infrastructure.Common.Persistence.AppDbContext db, CancellationToken ct) =>
{
    var nombre = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
        .FirstOrDefaultAsync(
            db.Set<Seguridad.Infrastructure.Persistence.Entities.ParametroEntity>()
              .Where(p => p.Clave == "empresa_nombre"),
            ct);
    return Results.Ok(new { nombre = nombre?.Valor ?? "ADONAI" });
}).RequireAuthorization();

// ── Health ────────────────────────────────────────────────────────────────────
app.MapHealthChecks("/health");

app.Run();
'@

Write-Host "Host files done"
