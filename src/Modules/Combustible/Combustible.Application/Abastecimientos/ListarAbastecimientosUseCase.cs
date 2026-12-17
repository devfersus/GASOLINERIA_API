using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Combustible.Domain.Entities;

namespace Combustible.Application.Abastecimientos;

public sealed record ListarAbastecimientosQuery(DateTime? Fecha = null);

public sealed record AbastecimientoDto(
    int Id, int EquipoId, string? EquipoNombre, int TanqueId, string? TanqueNombre, int ProductoId, decimal Galones,
    decimal HorasTrabajadas, string? Observacion,
    DateTime FechaAbastecimiento, int UsuarioId);

public sealed class ListarAbastecimientosUseCase : IUseCase<ListarAbastecimientosQuery, IReadOnlyList<AbastecimientoDto>>
{
    private readonly IAbastecimientoRepository _repo;
    public ListarAbastecimientosUseCase(IAbastecimientoRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<AbastecimientoDto>>> ExecuteAsync(
        ListarAbastecimientosQuery q, CancellationToken ct = default)
    {
        var list = q.Fecha is { } fecha
            ? await _repo.ListarPorFechaAsync(fecha, ct)
            : await _repo.ListarRecientesAsync(200, ct);
        var equipos = await _repo.ObtenerNombresEquiposAsync(list.Select(a => a.EquipoId).ToList(), ct);
        var tanques = await _repo.ObtenerNombresTanquesAsync(list.Select(a => a.TanqueId).ToList(), ct);
        return Result<IReadOnlyList<AbastecimientoDto>>.Ok(
            list.Select(a => new AbastecimientoDto(
                a.Id, a.EquipoId, equipos.GetValueOrDefault(a.EquipoId),
                a.TanqueId, tanques.GetValueOrDefault(a.TanqueId), a.ProductoId, a.Galones,
                a.HorasTrabajadas, a.Observacion,
                a.FechaAbastecimiento, a.UsuarioId))
                .ToList());
    }
}
