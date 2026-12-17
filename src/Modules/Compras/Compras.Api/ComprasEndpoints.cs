using Almacen.Infrastructure.Common.Persistence;
using Compras.Application.Requerimientos;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Compras.Api;

public static class ComprasEndpoints
{
    public static IEndpointRouteBuilder MapComprasEndpoints(this IEndpointRouteBuilder app)
    {
        var req = app.MapGroup("/api/v1/requerimientos").RequireAuthorization();
        var cmp = app.MapGroup("/api/v1/compras").RequireAuthorization();

        // ── Requerimientos ────────────────────────────────────────────────────
        req.MapGet("/", async (int? page, int? pageSize, string? estado,
            AppDbContext db, CancellationToken ct) =>
        {
            var p = Math.Max(page ?? 1, 1);
            var ps = Math.Clamp(pageSize ?? 20, 1, 100);

            var sql = @"
                SELECT rc.id_interno       AS id,
                       rc.fecha_registro    AS fecha_creacion,
                       u.nombre            AS usuario_nombre,
                       rc.motivo           AS observacion,
                       CASE WHEN rc.anulado THEN 'ANULADO'
                            WHEN rc.aprobado THEN 'APROBADO'
                            ELSE 'PENDIENTE' END AS estado
                FROM requerimiento_compra rc
                LEFT JOIN usuario u ON u.id = rc.usuario_solicita_id
                {0}
                ORDER BY rc.fecha_registro DESC
                OFFSET {1} ROWS FETCH NEXT {2} ROWS ONLY";

            var countSql = @"
                SELECT COUNT(*)::int AS ""Value""
                FROM requerimiento_compra rc {0}";

            var where = "";
            if (!string.IsNullOrEmpty(estado))
            {
                where = estado.ToUpper() switch
                {
                    "ANULADO"   => "WHERE rc.anulado = true",
                    "APROBADO"  => "WHERE rc.anulado = false AND rc.aprobado = true",
                    "PENDIENTE" => "WHERE rc.anulado = false AND rc.aprobado = false",
                    _ => ""
                };
            }

            var items = await db.Database
                .SqlQueryRaw<RequerimientoRow>(string.Format(sql, where, (p - 1) * ps, ps))
                .ToListAsync(ct);
            var total = await db.Database
                .SqlQueryRaw<int>(string.Format(countSql, where))
                .FirstOrDefaultAsync(ct);

            return Results.Ok(new { items, total, page = p, pageSize = ps });
        });

        req.MapPost("/", async (CrearRequerimientoCommand cmd, CrearRequerimientoUseCase uc,
            HttpContext ctx, CancellationToken ct) =>
        {
            int userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var safeCmd = cmd with { SolicitanteId = userId };
            var r = await uc.ExecuteAsync(safeCmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        req.MapPost("/{id:int}/aprobar", async (int id,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            AprobarRequerimientoUseCase uc, CancellationToken ct) =>
        {
            int userId = int.TryParse(ctx.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var r = await uc.ExecuteAsync(new AprobarRequerimientoCommand(id, userId), ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        req.MapDelete("/{id:int}", async (int id, AnularRequerimientoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new AnularRequerimientoCommand(id), ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        // ── Compras ───────────────────────────────────────────────────────────
        cmp.MapGet("/", async (int? page, int? pageSize, AppDbContext db, CancellationToken ct) =>
        {
            var p = Math.Max(page ?? 1, 1);
            var ps = Math.Clamp(pageSize ?? 20, 1, 100);

            var items = await db.Database.SqlQueryRaw<CompraRow>(@"
                SELECT c.id_interno            AS id,
                       c.fecha                 AS fecha,
                       pe.nombre_razon_social  AS proveedor_nombre,
                       c.nro_comprobante       AS numero_factura,
                       (SELECT COUNT(*)::int FROM movimiento_stock ms
                        WHERE ms.compra_id = c.id_interno AND ms.tipo = 'COMPRA') AS total_items,
                       c.importe               AS costo_total,
                       CASE WHEN c.anulada THEN 'ANULADA' ELSE 'ACTIVA' END AS estado
                FROM compra c
                LEFT JOIN proveedor pv ON pv.id_interno = c.proveedor_id
                LEFT JOIN persona pe ON pe.id = pv.persona_id
                ORDER BY c.fecha DESC, c.id_interno DESC
                OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY", (p - 1) * ps, ps)
                .ToListAsync(ct);

            var total = await db.Database.SqlQueryRaw<int>(@"
                SELECT COUNT(*)::int AS ""Value"" FROM compra")
                .FirstOrDefaultAsync(ct);

            return Results.Ok(new { items, total, page = p, pageSize = ps });
        });

        cmp.MapPost("/", async (RegistrarCompraCommand cmd, RegistrarCompraUseCase uc,
            HttpContext ctx, CancellationToken ct) =>
        {
            int userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var safeCmd = cmd with { UsuarioId = userId };
            var r = await uc.ExecuteAsync(safeCmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        cmp.MapDelete("/{id:int}", async (int id,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            AnularCompraUseCase uc, CancellationToken ct) =>
        {
            int userId = int.TryParse(
                ctx.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var r = await uc.ExecuteAsync(new AnularCompraCommand(id, userId), ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}

// Row types for raw SQL queries (Npgsql snake_case convention maps these automatically)
internal sealed class CompraRow
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string? ProveedorNombre { get; set; }
    public string? NumeroFactura { get; set; }
    public int TotalItems { get; set; }
    public decimal? CostoTotal { get; set; }
    public string Estado { get; set; } = "";
}

internal sealed class RequerimientoRow
{
    public int Id { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string? UsuarioNombre { get; set; }
    public string? Observacion { get; set; }
    public string Estado { get; set; } = "";
}
