using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record AnularRequerimientoCommand(int RequerimientoId);

public sealed class AnularRequerimientoUseCase : ICommandUseCase<AnularRequerimientoCommand>
{
    private readonly IRequerimientoRepository _repo;
    private readonly IUnitOfWork _uow;
    public AnularRequerimientoUseCase(IRequerimientoRepository repo, IUnitOfWork uow)
    { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(AnularRequerimientoCommand cmd, CancellationToken ct = default)
    {
        var req = await _repo.ObtenerConDetallesAsync(cmd.RequerimientoId, ct);
        if (req is null) return Result.Fail(ComprasErrors.RequerimientoNoEncontrado);
        var r = req.Anular();
        if (r.IsFailure) return r;
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
