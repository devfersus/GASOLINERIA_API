using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Personas.Application.Carpetas;
using Personas.Application.Proveedores;
using Personas.Application.Trabajadores;

namespace Personas.Api;

public static class PersonasEndpoints
{
    public static IEndpointRouteBuilder MapPersonasEndpoints(this IEndpointRouteBuilder app)
    {
        // ── Trabajadores ──────────────────────────────────────────────────────
        var trabajadores = app.MapGroup("/api/v1/personas/trabajadores")
            .WithTags("Personas").RequireAuthorization();

        trabajadores.MapGet("/", async (
            [FromQuery] string? search,
            [FromServices] ListarTrabajadoresUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarTrabajadoresQuery(search), ct);
            return Results.Ok(new { items = r.Value, total = r.Value!.Count });
        });

        trabajadores.MapPost("/", async (
            [FromBody] CrearTrabajadorCommand cmd,
            [FromServices] CrearTrabajadorUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Created($"/api/v1/personas/trabajadores/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 400);
        });

        trabajadores.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarTrabajadorRequest req,
            [FromServices] ITrabajadorRepository repo,
            [FromServices] Almacen.Application.Abstractions.IUnitOfWork uow,
            CancellationToken ct) =>
        {
            var t = await repo.ObtenerPorIdAsync(id, ct);
            if (t is null) return Results.NotFound();
            t.Actualizar(req.Nombre, req.Dni, req.Cargo, req.Telefono,
                req.UsuarioId, req.CarpetaId, req.Activo ?? true);
            await uow.SaveChangesAsync(ct);
            return Results.NoContent();
        });

        // ── Carpetas ──────────────────────────────────────────────────────────
        var carpetas = app.MapGroup("/api/v1/personas/carpetas")
            .WithTags("Personas").RequireAuthorization();

        carpetas.MapGet("/", async (
            [FromQuery] string? search,
            [FromServices] ICarpetaRepository repo, CancellationToken ct) =>
        {
            var list = await repo.ListarAsync(ct);
            var salidasHoy = await repo.ContarSalidasDeHoyAsync(ct);
            IEnumerable<Personas.Domain.Entities.Carpeta> filtered = list;
            if (!string.IsNullOrWhiteSpace(search))
                filtered = filtered.Where(c => c.Nombre.Contains(search, StringComparison.OrdinalIgnoreCase));
            var items = filtered.Select(c => new { c.Id, c.Nombre, c.ResponsableId, c.ClienteId, c.Activo,
                SalidasHoy = salidasHoy.GetValueOrDefault(c.Id) }).ToList();
            return Results.Ok(new { items, total = items.Count });
        });

        carpetas.MapPost("/", async (
            [FromBody] CrearCarpetaCommand cmd,
            [FromServices] CrearCarpetaUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Created($"/api/v1/personas/carpetas/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 400);
        });

        carpetas.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarCarpetaRequest req,
            [FromServices] ICarpetaRepository repo,
            [FromServices] Almacen.Application.Abstractions.IUnitOfWork uow,
            CancellationToken ct) =>
        {
            var c = await repo.ObtenerPorIdAsync(id, ct);
            if (c is null) return Results.NotFound();
            c.Actualizar(req.Nombre, req.ResponsableId, req.Activo ?? true);
            await uow.SaveChangesAsync(ct);
            return Results.NoContent();
        });

        // ── Proveedores ───────────────────────────────────────────────────────
        var proveedores = app.MapGroup("/api/v1/personas/proveedores")
            .WithTags("Personas").RequireAuthorization();

        proveedores.MapGet("/", async (
            [FromQuery] string? search,
            [FromServices] ListarProveedoresUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarProveedoresQuery(search), ct);
            return Results.Ok(new { items = r.Value, total = r.Value!.Count });
        });

        proveedores.MapPost("/", async (
            [FromBody] CrearProveedorCommand cmd,
            [FromServices] CrearProveedorUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Created($"/api/v1/personas/proveedores/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 400);
        });

        proveedores.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarProveedorRequest req,
            [FromServices] ActualizarProveedorUseCase uc,
            CancellationToken ct) =>
        {
            var cmd = new ActualizarProveedorCommand(id, req.Nombre, req.Ruc, req.Correo, req.Telefono, req.Activo);
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.NoContent()
                : Results.Problem(detail: r.Error!.Description, statusCode: 400);
        });

        return app;
    }
}

internal sealed record ActualizarTrabajadorRequest(
    string Nombre, string? Dni, string? Cargo, string? Telefono,
    int? UsuarioId, int? CarpetaId, bool? Activo);

internal sealed record ActualizarCarpetaRequest(
    string Nombre, int? ResponsableId, bool? Activo);

internal sealed record ActualizarProveedorRequest(
    string Nombre, string? Ruc, string? Correo, string? Telefono, bool? Activo);
