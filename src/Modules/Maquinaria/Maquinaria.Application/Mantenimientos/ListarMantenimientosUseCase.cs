using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Mantenimientos;

public sealed record ListarMantenimientosQuery();

public sealed record MantenimientoResumenDto(
    int Id, int EquipoId, string? EquipoNombre, decimal LecturaAlMantener,
    string? Descripcion, DateTime FechaRealizacion, int UsuarioId,
    string Tipo, string? Medida, string? Repuestos);

public sealed class ListarMantenimientosUseCase : IUseCase<ListarMantenimientosQuery, IReadOnlyList<MantenimientoResumenDto>>
{
    private readonly IMantenimientoRepository _repo;
    public ListarMantenimientosUseCase(IMantenimientoRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<MantenimientoResumenDto>>> ExecuteAsync(
        ListarMantenimientosQuery q, CancellationToken ct = default)
    {
        var list = await _repo.ListarAsync(ct);
        var nombres = await _repo.ObtenerNombresEquiposAsync(list.Select(m => m.EquipoId).ToList(), ct);
        var medidas = await _repo.ObtenerMedidasEquiposAsync(list.Select(m => m.EquipoId).ToList(), ct);
        var repuestos = await _repo.ObtenerRepuestosAsync(list.Select(m => m.Id).ToList(), ct);
        return Result<IReadOnlyList<MantenimientoResumenDto>>.Ok(
            list.Select(m => new MantenimientoResumenDto(
                m.Id, m.EquipoId, nombres.GetValueOrDefault(m.EquipoId), m.LecturaAlMantener, m.Descripcion, m.FechaRealizacion, m.UsuarioId,
                m.Tipo, medidas.GetValueOrDefault(m.EquipoId), repuestos.GetValueOrDefault(m.Id)))
                .ToList());
    }
}
