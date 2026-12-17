using Combustible.Domain.Entities;

namespace Combustible.Application.Abastecimientos;

public interface IAbastecimientoRepository
{
    Task AgregarAsync(Abastecimiento a, CancellationToken ct);
    Task<IReadOnlyList<Abastecimiento>> ListarPorFechaAsync(DateTime fecha, CancellationToken ct);
    Task<IReadOnlyList<Abastecimiento>> ListarRecientesAsync(int limite, CancellationToken ct);
    Task<IReadOnlyDictionary<int, string>> ObtenerNombresEquiposAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task<IReadOnlyDictionary<int, string>> ObtenerNombresTanquesAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
}
