using Almacen.Domain.Solicitudes;
using Almacen.Application.Solicitudes;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Persistence;

internal sealed class SolicitudRepository : ISolicitudRepository
{
    private readonly AppDbContext _db;
    public SolicitudRepository(AppDbContext db) => _db = db;

    public Task<Solicitud?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<Solicitud>()
              .Include(s => s.Detalles)
              .Include(s => s.Historial)
              .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AgregarAsync(Solicitud s, CancellationToken ct)
        => await _db.Set<Solicitud>().AddAsync(s, ct);
}
