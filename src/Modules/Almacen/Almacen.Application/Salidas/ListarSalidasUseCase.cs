using Almacen.Application.Abstractions;
using Almacen.Domain.Salidas;
using Almacen.SharedKernel;

namespace Almacen.Application.Salidas;

public sealed record ListarSalidasQuery(DateTime? Fecha = null);

public sealed record SalidaResumenDto(
    int Id, int? CarpetaId, string? CarpetaNombre,
    int? TrabajadorId, string? TrabajadorNombre,
    string Estado, string? Observacion, DateTime FechaSalida,
    int? UsuarioId, decimal Importe);

public interface ISalidaQueryService
{
    Task<IReadOnlyList<SalidaResumenDto>> ListarAsync(DateTime? fecha, CancellationToken ct);
}

public sealed class ListarSalidasUseCase : IUseCase<ListarSalidasQuery, IReadOnlyList<SalidaResumenDto>>
{
    private readonly ISalidaQueryService _query;
    public ListarSalidasUseCase(ISalidaQueryService query) => _query = query;

    public async Task<Result<IReadOnlyList<SalidaResumenDto>>> ExecuteAsync(
        ListarSalidasQuery q, CancellationToken ct = default)
    {
        var list = await _query.ListarAsync(q.Fecha, ct);
        return Result<IReadOnlyList<SalidaResumenDto>>.Ok(list);
    }
}
