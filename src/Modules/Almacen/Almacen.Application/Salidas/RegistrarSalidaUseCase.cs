using Almacen.Application.Abstractions;
using Almacen.Domain.Salidas;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Almacen.Application.Salidas;

public sealed record DetalleSalidaInput(int ProductoId, decimal Cantidad, decimal CostoUnitario);

public sealed record RegistrarSalidaCommand(
    int? CarpetaId,
    int TrabajadorId,
    string? Observacion,
    IReadOnlyList<DetalleSalidaInput> Detalles,
    int UsuarioId);

public sealed class RegistrarSalidaUseCase : ICommandUseCase<RegistrarSalidaCommand>
{
    private readonly ISalidaRepository _repo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarSalidaUseCase(ISalidaRepository repo, IStockService stock,
        IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(RegistrarSalidaCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Almacen.SinDetalles", "La salida debe tener al menos un detalle."));

        if (cmd.Detalles.Any(d => d.Cantidad <= 0))
            return Result.Fail(new Error("Almacen.CantidadInvalida", "La cantidad debe ser mayor a cero."));

        // Un producto repetido en varias filas se registra como una sola linea
        var detalles = cmd.Detalles
            .GroupBy(d => d.ProductoId)
            .Select(g => new DetalleSalidaInput(g.Key, g.Sum(d => d.Cantidad),
                g.Sum(d => d.Cantidad * d.CostoUnitario) / g.Sum(d => d.Cantidad)))
            .OrderBy(d => d.ProductoId)
            .ToList();

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var salida = Salida.Crear(cmd.CarpetaId, cmd.TrabajadorId,
                cmd.Observacion, _clock.UtcNow, cmd.UsuarioId);
            var id = await _idGen.NextIntAsync("salida", "id", ct);
            salida.SetId(id);

            foreach (var d in detalles)
            {
                var r = await _stock.DescontarAsync(
                    d.ProductoId, d.Cantidad, TipoMovimiento.SALIDA,
                    $"SAL-{id}", cmd.Observacion, cmd.UsuarioId, ct);
                if (r.IsFailure)
                {
                    await _uow.RollbackTransactionAsync(ct);
                    return Result.Fail(r.Error!);
                }
                salida.AgregarDetalle(d.ProductoId, d.Cantidad, d.CostoUnitario);
            }

            await _repo.AgregarAsync(salida, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
