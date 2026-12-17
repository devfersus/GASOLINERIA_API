using Maquinaria.Application.Equipos;
using Maquinaria.Application.Mantenimientos;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Maquinaria.Api;

public static class MaquinariaEndpoints
{
    public static IEndpointRouteBuilder MapMaquinariaEndpoints(this IEndpointRouteBuilder app)
    {
        var eqp = app.MapGroup("/api/v1/equipos").RequireAuthorization();
        var mnt = app.MapGroup("/api/v1/mantenimientos").RequireAuthorization();

        // ── Equipos ───────────────────────────────────────────────────────────
        eqp.MapGet("/", async (
            int? page, int? pageSize, string? search,
            ListarEquiposUseCase uc, CancellationToken ct) =>
        {
            var p = page ?? 1;
            var ps = pageSize ?? 20;
            var q = new ListarEquiposQuery(p < 1 ? 1 : p, ps < 1 ? 20 : ps, search);
            var r = await uc.ExecuteAsync(q, ct);
            return r.IsSuccess
                ? Results.Ok(r.Value)
                : Results.Problem(r.Error.Description, statusCode: 422);
        });

        eqp.MapPost("/", async (CrearEquipoCommand cmd, CrearEquipoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        eqp.MapPut("/{id:int}", async (int id, ActualizarEquipoCommand body,
            ActualizarEquipoUseCase uc, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.NoContent() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        // ── Mantenimientos ────────────────────────────────────────────────────
        mnt.MapGet("/", async (ListarMantenimientosUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarMantenimientosQuery(), ct);
            return r.IsSuccess
                ? Results.Ok(new { items = r.Value, total = r.Value!.Count })
                : Results.Problem(r.Error.Description, statusCode: 422);
        });

        mnt.MapPost("/", async (RegistrarMantenimientoCommand cmd, RegistrarMantenimientoUseCase uc,
            HttpContext ctx, CancellationToken ct) =>
        {
            int userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var safeCmd = cmd with { UsuarioId = userId };
            var r = await uc.ExecuteAsync(safeCmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}
