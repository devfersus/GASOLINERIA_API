using Combustible.Application.Abastecimientos;
using Combustible.Application.Tanques;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Combustible.Api;

public static class CombustibleEndpoints
{
    public static IEndpointRouteBuilder MapCombustibleEndpoints(this IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("/api/v1/combustible").RequireAuthorization();

        grp.MapGet("/tanques", async (EstadoTanqueUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(true, ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapGet("/tanques/{id:int}", async (int id, EstadoTanqueUseCase uc, CancellationToken ct) =>
            await uc.ObtenerPorIdAsync(id, ct) is { } t
                ? Results.Ok(t)
                : Results.Problem("El tanque no existe.", statusCode: 404));

        grp.MapPost("/tanques", async (CrearTanqueCommand cmd, CrearTanqueUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess
                ? Results.Created($"/api/v1/combustible/tanques/{r.Value!.Id}", r.Value)
                : Results.Problem(r.Error!.Description, statusCode: 422);
        });

        grp.MapPut("/tanques/{id:int}", async (int id, ActualizarTanqueCommand body,
            ActualizarTanqueUseCase uc, CancellationToken ct) => Respuesta(await uc.ExecuteAsync(body with { Id = id }, ct)));

        grp.MapDelete("/tanques/{id:int}", async (int id, EliminarTanqueUseCase uc, CancellationToken ct) =>
            Respuesta(await uc.ExecuteAsync(new EliminarTanqueCommand(id), ct)));

        grp.MapGet("/abastecimientos", async (string? fecha,
            ListarAbastecimientosUseCase uc, CancellationToken ct) =>
        {
            DateTime? f = DateTime.TryParse(fecha, out var d) ? DateTime.SpecifyKind(d, DateTimeKind.Utc) : null;
            var r = await uc.ExecuteAsync(new ListarAbastecimientosQuery(f), ct);
            return r.IsSuccess
                ? Results.Ok(new { items = r.Value, total = r.Value!.Count })
                : Results.Problem(r.Error.Description, statusCode: 422);
        });

        grp.MapPost("/abastecimientos", async (
            RegistrarAbastecimientoCommand cmd,
            RegistrarAbastecimientoUseCase uc,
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

    private static IResult Respuesta(Almacen.SharedKernel.Result r)
        => r.IsSuccess ? Results.NoContent()
            : Results.Problem(r.Error!.Description, statusCode: r.Error.Code == "Combustible.TanqueNoEncontrado" ? 404 : 422);
}
