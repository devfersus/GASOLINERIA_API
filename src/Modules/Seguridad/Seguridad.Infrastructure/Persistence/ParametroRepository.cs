using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Seguridad.Application.Ports;
using Seguridad.Domain.Perfiles;
using Seguridad.Infrastructure.Persistence.Entities;

namespace Seguridad.Infrastructure.Persistence;

public sealed class ParametroRepository : IParametroRepository
{
    private readonly AppDbContext _context;
    public ParametroRepository(AppDbContext context) => _context = context;

    public async Task<string?> ObtenerValorAsync(string clave, CancellationToken ct = default)
        => await _context.Set<ParametroEntity>()
            .Where(p => p.Clave == clave)
            .Select(p => p.Valor)
            .FirstOrDefaultAsync(ct);

    public async Task ActualizarAsync(string clave, string valor, CancellationToken ct = default)
    {
        var param = await _context.Set<ParametroEntity>().FindAsync([clave], ct);
        if (param is not null)
            param.Valor = valor;
    }

    public async Task<string?> ObtenerNombrePerfilAsync(int perfilId, CancellationToken ct = default)
        => await _context.Set<Perfil>()
            .Where(p => p.Id == perfilId)
            .Select(p => p.Nombre)
            .FirstOrDefaultAsync(ct);
}
