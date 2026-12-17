using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Seguridad.Application.Ports;
using Seguridad.Domain.Usuarios;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Seguridad.Infrastructure.Services;

public sealed class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config) => _config = config;

    public Task<(string Token, DateTime Expira)> GenerarTokenAsync(
        Usuario usuario, string rolFuncional, CancellationToken ct = default)
    {
        var jwtKey = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key not configured.");
        var issuer   = _config["Jwt:Issuer"]   ?? "almacen-api";
        var audience = _config["Jwt:Audience"] ?? "almacen-frontend";
        var minutes  = int.TryParse(_config["Jwt:DuracionMinutos"], out var m) ? m : 480;

        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expira = DateTime.UtcNow.AddMinutes(minutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Alias),
            new Claim("perfil_id", usuario.PerfilId.ToString()),
            new Claim(ClaimTypes.Role, rolFuncional),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expira,
            signingCredentials: creds);

        return Task.FromResult((new JwtSecurityTokenHandler().WriteToken(token), expira));
    }
}
