using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Seguridad.Application.Ports;
using Seguridad.Domain;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Auth.CambiarPassword;

public sealed record CambiarPasswordCommand(int UsuarioId, string PasswordActual, string PasswordNuevo);

public sealed class CambiarPasswordUseCase : ICommandUseCase<CambiarPasswordCommand>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public CambiarPasswordUseCase(IUsuarioRepository usuarios, IPasswordHasher hasher, IUnitOfWork uow)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _uow = uow;
    }

    public async Task<Result> ExecuteAsync(CambiarPasswordCommand cmd, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObtenerPorIdAsync(cmd.UsuarioId, ct);
        if (usuario is null) return Result.Fail(SeguridadErrors.UsuarioNoEncontrado(cmd.UsuarioId));

        if (!string.IsNullOrEmpty(usuario.PasswordHash) &&
            !_hasher.Verify(cmd.PasswordActual, usuario.PasswordHash))
            return Result.Fail(SeguridadErrors.CredencialesInvalidas);

        usuario.EstablecerPassword(_hasher.Hash(cmd.PasswordNuevo));
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
