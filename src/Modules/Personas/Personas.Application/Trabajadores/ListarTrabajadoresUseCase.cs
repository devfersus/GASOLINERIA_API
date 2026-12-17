using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Trabajadores;

public sealed record ListarTrabajadoresQuery(string? Search = null);
public sealed record TrabajadorDto(int Id, string Nombre, string? Dni, string? Cargo, string? Telefono, int? UsuarioId, int? CarpetaId, bool Activo);

public sealed class ListarTrabajadoresUseCase : IUseCase<ListarTrabajadoresQuery, IReadOnlyList<TrabajadorDto>>
{
    private readonly ITrabajadorRepository _repo;
    public ListarTrabajadoresUseCase(ITrabajadorRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<TrabajadorDto>>> ExecuteAsync(
        ListarTrabajadoresQuery q, CancellationToken ct = default)
    {
        var list = await _repo.ListarAsync(ct);
        IEnumerable<Personas.Domain.Entities.Trabajador> filtered = list;
        if (!string.IsNullOrWhiteSpace(q.Search))
            filtered = filtered.Where(t =>
                t.Nombre.Contains(q.Search, StringComparison.OrdinalIgnoreCase) ||
                (t.Dni != null && t.Dni.Contains(q.Search, StringComparison.OrdinalIgnoreCase)));
        return Result<IReadOnlyList<TrabajadorDto>>.Ok(
            filtered.Select(t => new TrabajadorDto(t.Id, t.Nombre, t.Dni, t.Cargo, t.Telefono, t.UsuarioId, t.CarpetaId, t.Activo))
                .ToList());
    }
}
