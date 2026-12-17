namespace Seguridad.Application.Auth.Login;

public sealed record LoginCommand(string Alias, string Password);

public sealed record LoginResponse(
    string Token,
    int UsuarioId,
    string Alias,
    string NombreCompleto,
    int PerfilId,
    string NombrePerfil,
    string RolFuncional,
    DateTime Expira);
