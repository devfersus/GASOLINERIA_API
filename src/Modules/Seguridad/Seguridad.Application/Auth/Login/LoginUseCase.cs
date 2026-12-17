using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Seguridad.Application.Ports;
using Seguridad.Domain;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Auth.Login;

public sealed class LoginUseCase : IUseCase<LoginCommand, LoginResponse>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;
    private readonly IParametroRepository _parametros;
    private readonly IClock _clock;

    public LoginUseCase(
        IUsuarioRepository usuarios,
        IPasswordHasher hasher,
        IJwtService jwt,
        IParametroRepository parametros,
        IClock clock)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _jwt = jwt;
        _parametros = parametros;
        _clock = clock;
    }

    public async Task<Result<LoginResponse>> ExecuteAsync(LoginCommand cmd, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObtenerPorAliasAsync(cmd.Alias, ct);
        if (usuario is null)
            return Result<LoginResponse>.Fail(SeguridadErrors.CredencialesInvalidas);

        if (!usuario.Activo)
            return Result<LoginResponse>.Fail(SeguridadErrors.UsuarioInactivo);

        if (string.IsNullOrEmpty(usuario.PasswordHash))
            return Result<LoginResponse>.Fail(SeguridadErrors.SinPassword);

        if (!_hasher.Verify(cmd.Password, usuario.PasswordHash))
            return Result<LoginResponse>.Fail(SeguridadErrors.CredencialesInvalidas);

        // Determinar rol funcional
        var aprobadoresParam = await _parametros.ObtenerValorAsync("perfiles_aprobadores", ct) ?? "";
        var idsAprobadores = aprobadoresParam
            .Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out var pid) ? pid : 0)
            .ToHashSet();

        var rolFuncional = idsAprobadores.Contains(usuario.PerfilId) ? "Aprobador" : "Almacenero";

        var perfilNombre = await _parametros.ObtenerNombrePerfilAsync(usuario.PerfilId, ct) ?? "Sin perfil";
        var (token, expira) = await _jwt.GenerarTokenAsync(usuario, rolFuncional, ct);

        return Result<LoginResponse>.Ok(new LoginResponse(
            token,
            usuario.Id,
            usuario.Alias,
            usuario.NombreCompleto,
            usuario.PerfilId,
            perfilNombre,
            rolFuncional,
            expira));
    }
}
