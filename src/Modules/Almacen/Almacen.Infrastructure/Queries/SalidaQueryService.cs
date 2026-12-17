using Almacen.Application.Salidas;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Queries;

internal sealed class SalidaQueryService : ISalidaQueryService
{
    private readonly AppDbContext _db;
    public SalidaQueryService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<SalidaResumenDto>> ListarAsync(DateTime? fecha, CancellationToken ct)
    {
        var sql = @"
            SELECT s.id            AS id,
                   s.carpeta_id    AS carpeta_id,
                   c.nombre        AS carpeta_nombre,
                   s.trabajador_id AS trabajador_id,
                   t.nombre        AS trabajador_nombre,
                   CASE WHEN s.anulada THEN 'ANULADA' ELSE 'ACTIVA' END AS estado,
                   s.comentario    AS observacion,
                   s.fecha         AS fecha_salida,
                   s.usuario_id    AS usuario_id,
                   s.importe       AS importe
            FROM salida s
            LEFT JOIN carpeta    c ON c.id = s.carpeta_id
            LEFT JOIN trabajador t ON t.id = s.trabajador_id";

        if (fecha.HasValue)
        {
            sql += @"
            WHERE s.fecha::date = {0}";

            return await _db.Database
                .SqlQueryRaw<SalidaResumenDto>(sql, DateOnly.FromDateTime(fecha.Value))
                .OrderByDescending(x => x.FechaSalida)
                .ToListAsync(ct);
        }

        sql += @"
            ORDER BY s.fecha DESC";

        return await _db.Database
            .SqlQueryRaw<SalidaResumenDto>(sql)
            .ToListAsync(ct);
    }
}
