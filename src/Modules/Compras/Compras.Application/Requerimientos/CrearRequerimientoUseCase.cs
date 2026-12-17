using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record DetalleReqInput(int ProductoId, decimal Cantidad, string? Observacion);
public sealed record CrearRequerimientoCommand(int SolicitanteId, string? Observacion, IReadOnlyList<DetalleReqInput> Detalles);

public sealed class CrearRequerimientoUseCase : ICommandUseCase<CrearRequerimientoCommand>
{
    private readonly IRequerimientoRepository _repo;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public CrearRequerimientoUseCase(IRequerimientoRepository repo, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(CrearRequerimientoCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Compras.SinDetalles", "El requerimiento debe tener al menos un detalle."));

        var req = RequerimientoCompra.Crear(cmd.SolicitanteId, cmd.Observacion, _clock.UtcNow);
        var id = await _idGen.NextIntAsync("requerimiento_compra", "id_interno", ct);
        req.SetId(id);

        foreach (var d in cmd.Detalles)
        {
            req.AgregarDetalle(d.ProductoId, d.Cantidad, d.Observacion);
        }

        // Generate IDs for each detail
        foreach (var det in req.Detalles)
        {
            var detId = await _idGen.NextIntAsync("requerimiento_compra_detalle", "id", ct);
            det.SetId(detId);
        }

        await _repo.AgregarAsync(req, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
