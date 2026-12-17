using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;
using Seguridad.Application.Auth.Login;
using Seguridad.Application.Auth.CambiarPassword;
using Seguridad.Application.Perfiles;
using Seguridad.Application.Usuarios.ActualizarUsuario;
using Seguridad.Application.Usuarios.CrearUsuario;
using Seguridad.Application.Usuarios.ListarUsuarios;

namespace Seguridad.Api;

public static class SeguridadEndpoints
{
    public static IEndpointRouteBuilder MapSeguridadEndpoints(this IEndpointRouteBuilder app)
    {
        // ── Auth ──────────────────────────────────────────────────────────────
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
            var idStr   = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var alias   = ctx.User.FindFirst(ClaimTypes.Name)?.Value;
            var perfStr = ctx.User.FindFirst("perfil_id")?.Value;
            var rol     = ctx.User.FindFirst(ClaimTypes.Role)?.Value;
            return Results.Ok(new {
                id        = int.TryParse(idStr,   out var uid) ? uid : 0,
                alias,
                perfilId  = int.TryParse(perfStr, out var pid) ? pid : 0,
                rolFuncional = rol
            });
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

        // ── Usuarios ──────────────────────────────────────────────────────────
        var usuarios = app.MapGroup("/api/v1/seguridad/usuarios").WithTags("Seguridad").RequireAuthorization();

        usuarios.MapGet("/", async (
            [FromQuery] string? search,
            [FromServices] ListarUsuariosUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarUsuariosQuery(search), ct);
            return Results.Ok(new { items = r.Value, total = r.Value!.Count });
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

        usuarios.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarUsuarioCommand body,
            [FromServices] ActualizarUsuarioUseCase uc, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.NoContent()
                : Results.Problem(detail: r.Error!.Description, statusCode: 422,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        // ── Perfiles ──────────────────────────────────────────────────────────
        var perfiles = app.MapGroup("/api/v1/seguridad/perfiles").WithTags("Seguridad").RequireAuthorization();

        perfiles.MapGet("/", async ([FromServices] ListarPerfilesUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarPerfilesQuery(), ct);
            return Results.Ok(new { items = r.Value, total = r.Value!.Count });
        });

        perfiles.MapPost("/", async (
            [FromBody] CrearPerfilCommand cmd,
            [FromServices] CrearPerfilUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess
                ? Results.Created($"/api/v1/seguridad/perfiles/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 422);
        });

        perfiles.MapPut("/{id:int}", async (
            int id, [FromBody] ActualizarPerfilCommand body,
            [FromServices] ActualizarPerfilUseCase uc, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.NoContent()
                : Results.Problem(detail: r.Error!.Description, statusCode: 422);
        });

        return app;
    }
}

public sealed record LoginRequest(string Alias, string Password);
public sealed record CambiarPasswordRequest(string PasswordActual, string PasswordNuevo);
