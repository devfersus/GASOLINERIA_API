using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Personas.Application.Trabajadores;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence;

public sealed class TrabajadorRepository : ITrabajadorRepository
{
    private readonly AppDbContext _db;
    public TrabajadorRepository(AppDbContext db) => _db = db;

    public async Task<Trabajador?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Trabajador>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Trabajador>> ListarAsync(CancellationToken ct)
        => await _db.Set<Trabajador>().AsNoTracking().Where(t => t.Activo).ToListAsync(ct);

    public async Task AgregarAsync(Trabajador t, CancellationToken ct)
        => await _db.Set<Trabajador>().AddAsync(t, ct);
}
