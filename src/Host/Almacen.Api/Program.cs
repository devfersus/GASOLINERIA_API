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

// ── JSON: enums como texto ────────────────────────────────────────────────────
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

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
var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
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
builder.Services.AddSeguridadModule();
builder.Services.AddCatalogoModule();
builder.Services.AddPersonasModule();
builder.Services.AddInventarioModule();
builder.Services.AddAlmacenModule();
builder.Services.AddComprasModule();
builder.Services.AddMaquinariaModule();
builder.Services.AddCombustibleModule();

// ── Health Checks ─────────────────────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);

// ── Build ─────────────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler();
}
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
app.MapDetalleEndpoints();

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

app.MapGet("/api/v1/catalogos/unidades", async (
    Almacen.Infrastructure.Common.Persistence.AppDbContext db, CancellationToken ct) =>
{
    var items = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
        .ToListAsync(
            db.Set<Catalogo.Domain.Entities.UnidadMedida>()
              .OrderBy(u => u.Nombre)
              .Select(u => new { u.Id, u.Nombre, u.Abreviatura }),
            ct);
    return Results.Ok(items);
}).RequireAuthorization();

app.MapGet("/api/v1/catalogos/marcas", async (
    Almacen.Infrastructure.Common.Persistence.AppDbContext db, CancellationToken ct) =>
{
    var items = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
        .ToListAsync(
            db.Set<Catalogo.Domain.Entities.Marca>()
              .OrderBy(m => m.Nombre)
              .Select(m => new { m.Id, m.Nombre }),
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

