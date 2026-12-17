using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Seguridad.Application.Ports;
using Seguridad.Domain;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Usuarios.CrearUsuario;

// Frontend sends: { alias, perfilId, password }
public sealed record CrearUsuarioCommand(
    string Alias, int PerfilId, string? Password);

public sealed record CrearUsuarioResponse(int Id);

public sealed class CrearUsuarioUseCase : IUseCase<CrearUsuarioCommand, CrearUsuarioResponse>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;

    public CrearUsuarioUseCase(
        IUsuarioRepository usuarios, IPasswordHasher hasher,
        IIdGenerator ids, IUnitOfWork uow)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _ids = ids;
        _uow = uow;
    }

    public async Task<Result<CrearUsuarioResponse>> ExecuteAsync(
        CrearUsuarioCommand cmd, CancellationToken ct = default)
    {
        if (await _usuarios.ExisteAliasAsync(cmd.Alias, null, ct))
            return Result<CrearUsuarioResponse>.Fail(SeguridadErrors.AliasYaExiste(cmd.Alias));

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id = await _ids.NextIntAsync("usuario", "id", ct);
            // Use alias as default nombre when no full name is provided
            var usuario = Usuario.Crear(id, id, cmd.Alias, cmd.PerfilId,
                cmd.Alias, null, null, null, null, null);

            if (!string.IsNullOrWhiteSpace(cmd.Password))
                usuario.EstablecerPassword(_hasher.Hash(cmd.Password));

            await _usuarios.AgregarAsync(usuario, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearUsuarioResponse>.Ok(new CrearUsuarioResponse(usuario.Id));
        }
        catch
        {
            await _uow.RollbackTransactionAsync(ct);
            throw;
        }
    }
}
