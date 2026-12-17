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
