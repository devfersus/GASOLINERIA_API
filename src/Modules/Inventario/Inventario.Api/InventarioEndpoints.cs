using Almacen.SharedKernel;
using Inventario.Application.Entradas;
using Inventario.Application.Stock;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Inventario.Api;

public static class InventarioEndpoints
{
    public static IEndpointRouteBuilder MapInventarioEndpoints(this IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("/api/v1/inventario").RequireAuthorization();

        grp.MapGet("/stock", async (
            int? page, int? pageSize, string? buscar,
            bool? bajosDeStock, bool? agotados,
            ListarStockUseCase uc, CancellationToken ct) =>
        {
            var p = page ?? 1;
            var ps = pageSize ?? 20;
            var q = new ListarStockQuery(p < 1 ? 1 : p, ps < 1 ? 20 : ps,
                buscar, bajosDeStock, agotados);
            var r = await uc.ExecuteAsync(q, ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapGet("/movimientos", async (
            int? productoId, int? page, int? pageSize, string? tipo,
            ListarMovimientosUseCase uc, CancellationToken ct) =>
        {
            var p = page ?? 1;
            var ps = pageSize ?? 50;
            var q = new ListarMovimientosQuery(
                productoId is null or 0 ? null : productoId,
                tipo,
                p < 1 ? 1 : p,
                ps < 1 ? 50 : ps);
            var r = await uc.ExecuteAsync(q, ct);
            return r.IsSuccess
                ? Results.Ok(r.Value)
                : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapPost("/entradas", async (
            RegistrarEntradaCommand cmd,
            RegistrarEntradaUseCase uc,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            int userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var safeCmd = cmd with { UsuarioId = userId };
            var r = await uc.ExecuteAsync(safeCmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapPost("/ajustes", async (
            AjustarStockCommand cmd,
            AjustarStockUseCase uc,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            int userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var safeCmd = cmd with { UsuarioId = userId };
            var r = await uc.ExecuteAsync(safeCmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}
