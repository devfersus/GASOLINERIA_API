using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Ports;

public interface IJwtService
{
    Task<(string Token, DateTime Expira)> GenerarTokenAsync(
        Usuario usuario, string rolFuncional, CancellationToken ct = default);
}
