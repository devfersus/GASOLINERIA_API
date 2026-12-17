using Almacen.Application.Abstractions;
using Almacen.Domain.Salidas;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;
using Almacen.Domain.Solicitudes;

namespace Almacen.Application.Salidas;

public sealed record AnularSalidaCommand(int SalidaId, int UsuarioId);

public sealed class AnularSalidaUseCase : ICommandUseCase<AnularSalidaCommand>
{
    private readonly ISalidaRepository _repo;
    private readonly IStockService _stock;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public AnularSalidaUseCase(ISalidaRepository repo, IStockService stock, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _stock = stock; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(AnularSalidaCommand cmd, CancellationToken ct = default)
    {
        var salida = await _repo.ObtenerConDetallesAsync(cmd.SalidaId, ct);
        if (salida is null) return Result.Fail(AlmacenErrors.SalidaNoEncontrada);

        var r = salida.Anular();
        if (r.IsFailure) return Result.Fail(r.Error!);

        await _uow.BeginTransactionAsync(ct);
        try
        {
            // Devolver stock
            foreach (var d in salida.Detalles.OrderBy(x => x.ProductoId))
            {
                var ri = await _stock.IncrementarAsync(
                    d.ProductoId, d.Cantidad, d.CostoUnitario,
                    TipoMovimiento.SALIDA_ANULADA,
                    $"ANULA-SAL-{salida.Id}", null, cmd.UsuarioId, ct);
                if (ri.IsFailure)
                {
                    await _uow.RollbackTransactionAsync(ct);
                    return Result.Fail(ri.Error!);
                }
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

