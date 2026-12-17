using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Personas.Application.Proveedores;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence;

internal sealed class ProveedorRepository : IProveedorRepository
{
    private readonly AppDbContext _db;
    public ProveedorRepository(AppDbContext db) => _db = db;

    public async Task<Proveedor?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Proveedor>().FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Proveedor>> ListarAsync(CancellationToken ct)
        => await _db.Set<Proveedor>().AsNoTracking().Where(p => p.Activo).ToListAsync(ct);

    public async Task AgregarAsync(Proveedor p, CancellationToken ct)
        => await _db.Set<Proveedor>().AddAsync(p, ct);
}

internal sealed class PersonaRepository : IPersonaRepository
{
    private readonly AppDbContext _db;
    public PersonaRepository(AppDbContext db) => _db = db;

    public async Task<Persona?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _db.Set<Persona>().FindAsync(new object[] { id }, ct);

    public async Task AgregarAsync(Persona p, CancellationToken ct)
        => await _db.Set<Persona>().AddAsync(p, ct);

    public async Task<PersonaDocumento?> ObtenerRucAsync(int personaId, CancellationToken ct)
        => await _db.Set<PersonaDocumento>().FirstOrDefaultAsync(
            d => d.PersonaId == personaId && d.TipoDocumento == PersonaDocumento.TipoRuc, ct);

    public async Task<string?> ObtenerNombrePorRucAsync(string ruc, int? exceptoPersonaId, CancellationToken ct)
        => await _db.Set<PersonaDocumento>().AsNoTracking()
            .Where(d => d.TipoDocumento == PersonaDocumento.TipoRuc && d.Numero == ruc
                && (exceptoPersonaId == null || d.PersonaId != exceptoPersonaId))
            .Join(_db.Set<Persona>(), d => d.PersonaId, p => p.Id, (d, p) => p.NombreRazonSocial)
            .FirstOrDefaultAsync(ct);

    public async Task AgregarDocumentoAsync(PersonaDocumento d, CancellationToken ct)
        => await _db.Set<PersonaDocumento>().AddAsync(d, ct);

    public void QuitarDocumento(PersonaDocumento d) => _db.Set<PersonaDocumento>().Remove(d);
}

internal sealed class PersonaQueryService : IPersonaQueryService
{
    private readonly AppDbContext _db;
    public PersonaQueryService(AppDbContext db) => _db = db;

    public async Task<PersonaInfoDto?> ObtenerAsync(int personaId, CancellationToken ct)
    {
        var p = await _db.Set<Persona>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == personaId, ct);
        if (p is null) return null;
        var ruc = await _db.Set<PersonaDocumento>().AsNoTracking()
            .Where(d => d.PersonaId == personaId && d.TipoDocumento == PersonaDocumento.TipoRuc)
            .Select(d => d.Numero)
            .FirstOrDefaultAsync(ct);
        return new PersonaInfoDto(p.NombreRazonSocial, ruc, p.Correo, p.Telefono);
    }
}
