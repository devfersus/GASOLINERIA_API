using Almacen.Application.Abstractions;
using Almacen.Application.Solicitudes;
using Almacen.Domain.Solicitudes;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Queries;

internal sealed class SolicitudQueryService : ISolicitudQueryService
{
    private readonly AppDbContext _db;
    public SolicitudQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<SolicitudResumenDto>> ListarAsync(ListarSolicitudesQuery q, CancellationToken ct)
    {
        // Count using EF entity query
        var countQuery = _db.Set<Solicitud>().AsNoTracking();
        if (q.Estado.HasValue)    countQuery = countQuery.Where(s => s.Estado == q.Estado.Value);
        if (q.CarpetaId.HasValue) countQuery = countQuery.Where(s => s.CarpetaId == q.CarpetaId.Value);
        var total = await countQuery.CountAsync(ct);

        // Build raw SQL with JOINs for names
        var whereClauses = new List<string>();
        var parameters = new List<object>();
        int paramIndex = 0;

        if (q.Estado.HasValue)
        {
            whereClauses.Add($"s.estado = {{{paramIndex}}}");
            parameters.Add(q.Estado.Value.ToString());
            paramIndex++;
        }
        if (q.CarpetaId.HasValue)
        {
            whereClauses.Add($"s.carpeta_id = {{{paramIndex}}}");
            parameters.Add(q.CarpetaId.Value);
            paramIndex++;
        }

        var whereClause = whereClauses.Count > 0
            ? "WHERE " + string.Join(" AND ", whereClauses)
            : "";

        var offset = (q.Page - 1) * q.PageSize;
        var sql = $@"
            SELECT s.id            AS id,
                   s.estado        AS estado,
                   s.carpeta_id    AS carpeta_id,
                   c.nombre        AS nombre_carpeta,
                   s.trabajador_id AS trabajador_id,
                   t.nombre        AS nombre_trabajador,
                   s.fecha         AS fecha_creacion,
                   s.comentario    AS observacion
            FROM solicitud s
            LEFT JOIN carpeta    c ON c.id = s.carpeta_id
            LEFT JOIN trabajador t ON t.id = s.trabajador_id
            {whereClause}
            ORDER BY s.fecha DESC
            OFFSET {offset} LIMIT {q.PageSize}";

        var items = await _db.Database
            .SqlQueryRaw<SolicitudResumenDto>(sql, parameters.ToArray())
            .ToListAsync(ct);

        return new PagedResult<SolicitudResumenDto>(items, total, q.Page, q.PageSize);
    }
}
