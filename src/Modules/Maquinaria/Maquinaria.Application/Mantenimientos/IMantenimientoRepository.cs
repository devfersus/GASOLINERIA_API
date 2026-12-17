using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Mantenimientos;

public interface IMantenimientoRepository
{
    Task<Mantenimiento?> ObtenerConRepuestosAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Mantenimiento>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Mantenimiento m, CancellationToken ct);
    Task<IReadOnlyDictionary<int, string>> ObtenerNombresEquiposAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task<IReadOnlyDictionary<int, string>> ObtenerMedidasEquiposAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task<IReadOnlyDictionary<int, string>> ObtenerRepuestosAsync(IReadOnlyCollection<int> mantenimientoIds, CancellationToken ct);
}
