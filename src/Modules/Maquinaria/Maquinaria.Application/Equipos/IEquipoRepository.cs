using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public interface IEquipoRepository
{
    Task<Equipo?> ObtenerAsync(int id, CancellationToken ct);
    Task AgregarAsync(Equipo e, CancellationToken ct);
    Task<IReadOnlyList<Equipo>> ListarActivosAsync(CancellationToken ct);
    /// <summary>Lectura registrada en el ultimo mantenimiento de cada equipo.</summary>
    Task<IReadOnlyDictionary<int, decimal>> ObtenerUltimasLecturasMantenimientoAsync(CancellationToken ct);
}
