using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Seguridad.Application.Ports;
using Seguridad.Domain.Perfiles;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Perfiles;

// ── Listar ────────────────────────────────────────────────────────────────────
public sealed record PerfilDto(int Id, string Nombre, int TotalUsuarios, bool EsAprobador);
public sealed record ListarPerfilesQuery();

public sealed class ListarPerfilesUseCase : IUseCase<ListarPerfilesQuery, IReadOnlyList<PerfilDto>>
{
    private readonly IPerfilRepository _repo;
    private readonly IUsuarioRepository _usuarios;
    private readonly IParametroRepository _parametros;
    public ListarPerfilesUseCase(IPerfilRepository repo, IUsuarioRepository usuarios, IParametroRepository parametros)
    { _repo = repo; _usuarios = usuarios; _parametros = parametros; }

    public async Task<Result<IReadOnlyList<PerfilDto>>> ExecuteAsync(
        ListarPerfilesQuery q, CancellationToken ct = default)
    {
        var list = await _repo.ListarAsync(ct);
        var usuarios = await _usuarios.ListarAsync(ct);
        var aprobadores = await RolesPorPerfil.ObtenerAprobadoresAsync(_parametros, ct);
        return Result<IReadOnlyList<PerfilDto>>.Ok(
            list.Select(p => new PerfilDto(p.Id, p.Nombre,
                usuarios.Count(u => u.PerfilId == p.Id), aprobadores.Contains(p.Id))).ToList());
    }
}

// ── Crear ─────────────────────────────────────────────────────────────────────
public sealed record CrearPerfilCommand(string Nombre);
public sealed record CrearPerfilResponse(int Id);

public sealed class CrearPerfilUseCase : IUseCase<CrearPerfilCommand, CrearPerfilResponse>
{
    private readonly IPerfilRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;
    public CrearPerfilUseCase(IPerfilRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearPerfilResponse>> ExecuteAsync(
        CrearPerfilCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id       = await _ids.NextIntAsync("perfil", "id", ct);
            var idInterno = await _ids.NextIntAsync("perfil", "id_interno", ct);
            var perfil = Perfil.Crear(id, idInterno, cmd.Nombre);
            await _repo.AgregarAsync(perfil, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearPerfilResponse>.Ok(new CrearPerfilResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

// ── Actualizar ────────────────────────────────────────────────────────────────
public sealed record ActualizarPerfilCommand(int Id, string Nombre);

public sealed class ActualizarPerfilUseCase : ICommandUseCase<ActualizarPerfilCommand>
{
    private readonly IPerfilRepository _repo;
    private readonly IUnitOfWork _uow;
    public ActualizarPerfilUseCase(IPerfilRepository repo, IUnitOfWork uow)
    { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(ActualizarPerfilCommand cmd, CancellationToken ct = default)
    {
        var perfil = await _repo.ObtenerPorIdAsync(cmd.Id, ct);
        if (perfil is null) return Result.Fail(new Error("Seguridad.PerfilNoEncontrado", "Perfil no encontrado."));
        perfil.Actualizar(cmd.Nombre);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
