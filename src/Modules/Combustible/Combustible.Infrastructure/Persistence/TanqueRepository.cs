using Almacen.Infrastructure.Common.Persistence;
using Combustible.Application.Tanques;
using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Combustible.Infrastructure.Persistence;

internal sealed class TanqueRepository : ITanqueRepository
{
    private readonly AppDbContext _db;
    public TanqueRepository(AppDbContext db) => _db = db;

    public Task<Tanque?> ObtenerAsync(int id, CancellationToken ct)
        => _db.Set<Tanque>().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task AgregarAsync(Tanque t, CancellationToken ct) => await _db.Set<Tanque>().AddAsync(t, ct);

    public Task<bool> ExisteNombreAsync(string nombre, int excluirId, CancellationToken ct)
        => _db.Set<Tanque>().AnyAsync(t => t.Id != excluirId && t.Nombre.ToLower() == nombre.ToLower(), ct);

    public async Task<bool> ProductoActivoAsync(int productoId, CancellationToken ct)
        => await _db.Database.SqlQueryRaw<int>(
            "SELECT COUNT(*)::int AS \"Value\" FROM producto WHERE id = {0} AND activo", productoId).SingleAsync(ct) > 0;

    public Task<bool> ProductoEnOtroTanqueAsync(int productoId, int excluirId, CancellationToken ct)
        => _db.Set<Tanque>().AnyAsync(t => t.Id != excluirId && t.ProductoId == productoId, ct);

    public Task<bool> TieneEntregasAsync(int id, CancellationToken ct)
        => _db.Set<Abastecimiento>().AnyAsync(a => a.TanqueId == id, ct);

    public async Task<bool> EliminarAsync(int id, CancellationToken ct)
    {
        try
        {
            await _db.Set<Tanque>().Where(t => t.Id == id).ExecuteDeleteAsync(ct);
            return true;
        }
        catch (DbException ex) when (ex.SqlState == "23503") { return false; } // lo usa otra tabla
    }
}
