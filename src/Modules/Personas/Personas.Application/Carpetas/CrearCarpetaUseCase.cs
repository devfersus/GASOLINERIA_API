using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Carpetas;

public sealed record CrearCarpetaCommand(string Nombre, int? ResponsableId, int? ClienteId);
public sealed record CrearCarpetaResponse(int Id);

public interface ICarpetaRepository
{
    Task<Carpeta?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Carpeta>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Carpeta c, CancellationToken ct);
    Task<IReadOnlyDictionary<int, int>> ContarSalidasDeHoyAsync(CancellationToken ct);
}

public sealed class CrearCarpetaUseCase : IUseCase<CrearCarpetaCommand, CrearCarpetaResponse>
{
    private readonly ICarpetaRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;

    public CrearCarpetaUseCase(ICarpetaRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearCarpetaResponse>> ExecuteAsync(
        CrearCarpetaCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id = await _ids.NextIntAsync("carpeta", "id", ct);
            var c = Carpeta.Crear(id, cmd.Nombre, cmd.ResponsableId, cmd.ClienteId);
            await _repo.AgregarAsync(c, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearCarpetaResponse>.Ok(new CrearCarpetaResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
