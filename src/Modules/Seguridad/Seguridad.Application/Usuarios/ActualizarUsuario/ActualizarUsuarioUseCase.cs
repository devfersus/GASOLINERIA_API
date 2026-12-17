using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Seguridad.Domain;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Usuarios.ActualizarUsuario;

public sealed record ActualizarUsuarioCommand(
    int Id, string Alias, int PerfilId, bool Activo);

public sealed class ActualizarUsuarioUseCase : ICommandUseCase<ActualizarUsuarioCommand>
{
    private readonly IUsuarioRepository _repo;
    private readonly IUnitOfWork _uow;
    public ActualizarUsuarioUseCase(IUsuarioRepository repo, IUnitOfWork uow)
    { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(ActualizarUsuarioCommand cmd, CancellationToken ct = default)
    {
        var usuario = await _repo.ObtenerPorIdAsync(cmd.Id, ct);
        if (usuario is null) return Result.Fail(SeguridadErrors.UsuarioNoEncontrado(cmd.Id));

        if (await _repo.ExisteAliasAsync(cmd.Alias, cmd.Id, ct))
            return Result.Fail(SeguridadErrors.AliasYaExiste(cmd.Alias));

        // Preserve existing name/contact fields; only update auth/access fields
        usuario.Actualizar(cmd.Alias, cmd.PerfilId, usuario.Nombre,
            usuario.ApellidoPaterno, usuario.ApellidoMaterno,
            usuario.Correo, usuario.Telefono, usuario.CodigoPais, cmd.Activo);

        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
