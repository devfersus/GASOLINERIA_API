using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Almacen.Application.Solicitudes;

public sealed class ListarSolicitudesUseCase : IUseCase<ListarSolicitudesQuery, PagedResult<SolicitudResumenDto>>
{
    private readonly ISolicitudQueryService _query;
    public ListarSolicitudesUseCase(ISolicitudQueryService query) => _query = query;

    public async Task<Result<PagedResult<SolicitudResumenDto>>> ExecuteAsync(
        ListarSolicitudesQuery q, CancellationToken ct = default)
    {
        return Result.Ok(await _query.ListarAsync(q, ct));
    }
}
