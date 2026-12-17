using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;

namespace Almacen.Application.Solicitudes;

public sealed record DetalleSolicitudInput(int ProductoId, decimal Cantidad, string? Observacion);

public sealed record CrearSolicitudCommand(
    int CarpetaId,
    int TrabajadorId,
    string? Observacion,
    IReadOnlyList<DetalleSolicitudInput> Detalles);

public sealed class CrearSolicitudUseCase : ICommandUseCase<CrearSolicitudCommand>
{
    private readonly ISolicitudRepository _repo;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public CrearSolicitudUseCase(ISolicitudRepository repo, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _idGen = idGen; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(CrearSolicitudCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Almacen.SinDetalles", "La solicitud debe tener al menos un detalle."));

        var solicitud = Solicitud.Crear(cmd.CarpetaId, cmd.TrabajadorId, cmd.Observacion, cmd.Observacion, _clock.UtcNow);
        var id = await _idGen.NextIntAsync("solicitud", "id", ct);
        solicitud.SetId(id);

        // Generate ID for the initial historial entry
        var historialId = await _idGen.NextIntAsync("solicitud_historial", "id", ct);
        solicitud.Historial[0].SetId(historialId);

        foreach (var d in cmd.Detalles)
            solicitud.AgregarDetalle(d.ProductoId, d.Cantidad);

        await _repo.AgregarAsync(solicitud, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
