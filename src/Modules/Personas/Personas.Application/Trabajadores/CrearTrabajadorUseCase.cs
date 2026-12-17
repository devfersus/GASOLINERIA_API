using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Trabajadores;

public sealed record CrearTrabajadorCommand(
    string Nombre, string? Dni, string? Cargo,
    string? Telefono, int? UsuarioId, int? CarpetaId);

public sealed record CrearTrabajadorResponse(int Id);

public interface ITrabajadorRepository
{
    Task<Trabajador?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Trabajador>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Trabajador t, CancellationToken ct);
}

public sealed class CrearTrabajadorUseCase : IUseCase<CrearTrabajadorCommand, CrearTrabajadorResponse>
{
    private readonly ITrabajadorRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;

    public CrearTrabajadorUseCase(ITrabajadorRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearTrabajadorResponse>> ExecuteAsync(
        CrearTrabajadorCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id = await _ids.NextIntAsync("trabajador", "id", ct);
            var t = Trabajador.Crear(id, cmd.Nombre, cmd.Dni, cmd.Cargo,
                cmd.Telefono, cmd.UsuarioId, cmd.CarpetaId);
            await _repo.AgregarAsync(t, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearTrabajadorResponse>.Ok(new CrearTrabajadorResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
