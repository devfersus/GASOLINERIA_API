using Almacen.Application.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Almacen.Infrastructure.Common.Services;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public bool IsAuthenticated
        => Principal?.Identity?.IsAuthenticated ?? false;

    public int UsuarioId
        => int.TryParse(Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

    public int PerfilId
        => int.TryParse(Principal?.FindFirst("perfil_id")?.Value, out var id) ? id : 0;

    public string Alias
        => Principal?.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
}
