using Almacen.Application.Salidas;
using Almacen.Application.Solicitudes;
using Almacen.Domain.Solicitudes;
using Almacen.Infrastructure.Common.Persistence;
using Catalogo.Domain.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Personas.Domain.Entities;
using System.Security.Claims;

namespace Almacen.Api;

public static class AlmacenEndpoints
{
    public static IEndpointRouteBuilder MapAlmacenEndpoints(this IEndpointRouteBuilder app)
    {
        var sol = app.MapGroup("/api/v1/solicitudes").RequireAuthorization();
        var sal = app.MapGroup("/api/v1/salidas").RequireAuthorization();

        // ── Solicitudes ───────────────────────────────────────────────────────
        sol.MapGet("/", async (int? page, int? pageSize, string? estado,
            ListarSolicitudesUseCase uc, CancellationToken ct) =>
        {
            var p = page ?? 1;
            var ps = pageSize ?? 20;
            EstadoSolicitud? e = Enum.TryParse<EstadoSolicitud>(estado, true, out var v) ? v : null;
            var r = await uc.ExecuteAsync(new ListarSolicitudesQuery(p < 1 ? 1 : p, ps < 1 ? 20 : ps, e), ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sol.MapGet("/{id:int}", async (int id, ISolicitudRepository repo,
            AppDbContext db, CancellationToken ct) =>
        {
            var s = await repo.ObtenerConDetallesAsync(id, ct);
            if (s is null) return Results.NotFound();

            // Resolve carpeta and trabajador names
            var carpetaNombre = await db.Set<Carpeta>().AsNoTracking()
                .Where(c => c.Id == s.CarpetaId).Select(c => c.Nombre).FirstOrDefaultAsync(ct);
            var trabajadorNombre = await db.Set<Trabajador>().AsNoTracking()
                .Where(t => t.Id == s.TrabajadorId).Select(t => t.Nombre).FirstOrDefaultAsync(ct);

            // Resolve product names for detalles
            var productoIds = s.Detalles.Select(d => d.ProductoId).Distinct().ToList();
            var productos = await db.Set<Producto>().AsNoTracking()
                .Where(p => productoIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => new { p.Nombre, p.UnidadMedidaId }, ct);
            var unidades = await db.Set<UnidadMedida>().AsNoTracking()
                .ToDictionaryAsync(u => u.Id, u => u.Nombre, ct);

            var usuarioIds = s.Historial.Where(h => h.UsuarioId != null).Select(h => h.UsuarioId!.Value).Distinct().ToArray();
            var usuarios = (await db.Database.SqlQueryRaw<UsuarioNombreRow>(
                    "SELECT id, COALESCE(NULLIF(nombre, ''), alias) AS nombre FROM usuario WHERE id = ANY({0})", usuarioIds)
                .ToListAsync(ct)).ToDictionary(u => u.Id, u => u.Nombre);

            return Results.Ok(new {
                s.Id, s.CarpetaId, CarpetaNombre = carpetaNombre,
                s.TrabajadorId, TrabajadorNombre = trabajadorNombre,
                Estado = s.Estado.ToString(),
                s.Observacion, s.FechaCreacion,
                Detalles = s.Detalles.Select(d => new {
                    d.Linea, d.ProductoId,
                    ProductoNombre = productos.GetValueOrDefault(d.ProductoId)?.Nombre,
                    UnidadMedida = productos.TryGetValue(d.ProductoId, out var pr) ? unidades.GetValueOrDefault(pr.UnidadMedidaId) : null,
                    d.Cantidad, d.CantidadEntregada, d.CantidadDevuelta
                }),
                Historial = s.Historial.OrderBy(h => h.Fecha).ThenBy(h => h.Id).Select(h => new {
                    Estado = h.Estado.ToString(), h.Fecha,
                    UsuarioNombre = h.UsuarioId is { } uid ? usuarios.GetValueOrDefault(uid) : null
                })
            });
        });

        sol.MapPost("/", async (CrearSolicitudCommand cmd, CrearSolicitudUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sol.MapPost("/{id:int}/transicion", async (
            int id, TransicionarSolicitudRequest req,
            TransicionarSolicitudUseCase uc,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            CancellationToken ct) =>
        {
            int userId = int.TryParse(
                ctx.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var cmd = new TransicionarSolicitudCommand(id, req.Accion, userId);
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        // ── Salidas ───────────────────────────────────────────────────────────
        sal.MapGet("/", async (string? fecha, ListarSalidasUseCase uc, CancellationToken ct) =>
        {
            DateTime? f = DateTime.TryParse(fecha, out var d) ? DateTime.SpecifyKind(d, DateTimeKind.Utc) : null;
            var r = await uc.ExecuteAsync(new ListarSalidasQuery(f), ct);
            return r.IsSuccess
                ? Results.Ok(new { items = r.Value, total = r.Value!.Count })
                : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sal.MapPost("/", async (RegistrarSalidaCommand cmd, RegistrarSalidaUseCase uc,
            HttpContext ctx, CancellationToken ct) =>
        {
            int userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var safeCmd = cmd with { UsuarioId = userId };
            var r = await uc.ExecuteAsync(safeCmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sal.MapDelete("/{id:int}", async (int id,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            AnularSalidaUseCase uc, CancellationToken ct) =>
        {
            int userId = int.TryParse(
                ctx.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var r = await uc.ExecuteAsync(new AnularSalidaCommand(id, userId), ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}

internal sealed class UsuarioNombreRow
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

internal sealed record TransicionarSolicitudRequest(AccionSolicitud Accion);
