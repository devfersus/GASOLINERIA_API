using Combustible.Domain.Entities;

namespace Combustible.Application.Tanques;

public interface ITanqueRepository
{
    Task<Tanque?> ObtenerAsync(int id, CancellationToken ct);
    Task AgregarAsync(Tanque t, CancellationToken ct);
    Task<bool> ExisteNombreAsync(string nombre, int excluirId, CancellationToken ct);
    Task<bool> ProductoActivoAsync(int productoId, CancellationToken ct);
    Task<bool> ProductoEnOtroTanqueAsync(int productoId, int excluirId, CancellationToken ct);
    Task<bool> TieneEntregasAsync(int id, CancellationToken ct);
    /// <summary>Devuelve false si otros registros todavia usan el tanque.</summary>
    Task<bool> EliminarAsync(int id, CancellationToken ct);
}
