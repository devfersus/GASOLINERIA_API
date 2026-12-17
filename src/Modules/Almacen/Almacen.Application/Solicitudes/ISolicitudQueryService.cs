using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;

namespace Almacen.Application.Solicitudes;

public sealed record ListarSolicitudesQuery(
    int Page = 1, int PageSize = 20,
    EstadoSolicitud? Estado = null,
    int? CarpetaId = null);

public sealed record SolicitudResumenDto(
    int Id, string Estado, int CarpetaId, string? NombreCarpeta,
    int TrabajadorId, string? NombreTrabajador, DateTime FechaCreacion,
    string? Observacion);

public interface ISolicitudQueryService
{
    Task<PagedResult<SolicitudResumenDto>> ListarAsync(ListarSolicitudesQuery q, CancellationToken ct);
}
