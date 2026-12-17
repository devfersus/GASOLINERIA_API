namespace Combustible.Application.Tanques;

public interface IEstadoTanqueQueryService
{
    Task<IReadOnlyList<EstadoTanqueDto>> ObtenerEstadoAsync(CancellationToken ct);
    Task<EstadoTanqueDto?> ObtenerEstadoAsync(int id, CancellationToken ct);
}

public sealed record EstadoTanqueDto(
    int TanqueId, string Nombre, int ProductoId,
    decimal CapacidadTotal, decimal StockActual, decimal PorcentajeOcupado,
    string? ProductoNombre, decimal AlertaPct, bool NivelBajo, int TotalEntregas);
