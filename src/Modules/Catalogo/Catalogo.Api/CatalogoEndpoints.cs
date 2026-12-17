using Catalogo.Application.Categorias;
using Catalogo.Application.Productos.ActualizarProducto;
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Application.Productos.ListarProductos;
using Catalogo.Application.Productos.ObtenerProducto;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Catalogo.Api;

public static class CatalogoEndpoints
{
    public static IEndpointRouteBuilder MapCatalogoEndpoints(this IEndpointRouteBuilder app)
    {
        // ── Productos ─────────────────────────────────────────────────────────
        var productos = app.MapGroup("/api/v1/productos").WithTags("Productos").RequireAuthorization();

        productos.MapGet("/", async (
            [FromQuery] int? page, [FromQuery] int? pageSize,
            [FromQuery] string? search, [FromQuery] string? filtro,
            [FromQuery] int? categoriaId,
            [FromServices] ListarProductosUseCase uc, CancellationToken ct) =>
        {
            var p = page ?? 1;
            var ps = pageSize ?? 50;
            var r = await uc.ExecuteAsync(new ListarProductosQuery(
                p > 0 ? p : 1,
                ps > 0 ? ps : 50,
                search, filtro,
                categoriaId is null or 0 ? null : categoriaId), ct);
            return Results.Ok(r.Value);
        });

        productos.MapGet("/{id:int}", async (
            int id,
            [FromServices] ObtenerProductoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ObtenerProductoQuery(id), ct);
            return r.IsSuccess ? Results.Ok(r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 404,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        productos.MapPost("/", async (
            [FromBody] CrearProductoCommand cmd,
            [FromServices] CrearProductoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess
                ? Results.Created($"/api/v1/productos/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 409,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        productos.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarProductoCommand body,
            [FromServices] ActualizarProductoUseCase uc, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.NoContent()
                : Results.Problem(detail: r.Error!.Description, statusCode: 422,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        // ── Categorías ────────────────────────────────────────────────────────
        var categorias = app.MapGroup("/api/v1/categorias").WithTags("Catálogo").RequireAuthorization();

        categorias.MapGet("/", async (
            [FromQuery] string? search,
            [FromServices] ListarCategoriasUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarCategoriasQuery(search), ct);
            return Results.Ok(new { items = r.Value, total = r.Value!.Count });
        });

        categorias.MapPost("/", async (
            [FromBody] CrearCategoriaCommand cmd,
            [FromServices] CrearCategoriaUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess
                ? Results.Created($"/api/v1/categorias/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 422);
        });

        categorias.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarCategoriaCommand body,
            [FromServices] ActualizarCategoriaUseCase uc, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.NoContent()
                : Results.Problem(detail: r.Error!.Description, statusCode: 422);
        });

        return app;
    }
}
