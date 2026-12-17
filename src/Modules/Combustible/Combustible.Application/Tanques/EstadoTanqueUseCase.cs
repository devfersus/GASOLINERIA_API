using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Combustible.Application.Tanques;

public sealed class EstadoTanqueUseCase : IUseCase<bool, IReadOnlyList<EstadoTanqueDto>>
{
    private readonly IEstadoTanqueQueryService _query;
    public EstadoTanqueUseCase(IEstadoTanqueQueryService query) => _query = query;

    public async Task<Result<IReadOnlyList<EstadoTanqueDto>>> ExecuteAsync(bool _, CancellationToken ct = default)
    {
        return Result.Ok(await _query.ObtenerEstadoAsync(ct));
    }

    public Task<EstadoTanqueDto?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => _query.ObtenerEstadoAsync(id, ct);
}
