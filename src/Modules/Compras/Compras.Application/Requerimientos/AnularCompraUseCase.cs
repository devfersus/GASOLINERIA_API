using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record AnularCompraCommand(int CompraId, int UsuarioId = 0);

public sealed class AnularCompraUseCase : ICommandUseCase<AnularCompraCommand>
{
    private readonly ICompraRepository _repo;
    private readonly IStockService _stock;
    private readonly IUnitOfWork _uow;

    public AnularCompraUseCase(ICompraRepository repo, IStockService stock, IUnitOfWork uow)
    { _repo = repo; _stock = stock; _uow = uow; }

    public async Task<Result> ExecuteAsync(AnularCompraCommand cmd, CancellationToken ct = default)
    {
        var compra = await _repo.ObtenerConDetallesAsync(cmd.CompraId, ct);
        if (compra is null) return Result.Fail(ComprasErrors.CompraNoEncontrada);
        var r = compra.Anular();
        if (r.IsFailure) return r;

        // Reverse stock: get the original purchase movements and discount them
        var movimientos = await _repo.ObtenerMovimientosCompraAsync(cmd.CompraId, ct);

        // Compras registradas antes de guardar compra_id: no se sabe que stock revertir
        if (movimientos.Count == 0)
            return Result.Fail(new Error("Compras.SinMovimientos",
                "La compra no tiene movimientos de stock vinculados; no se puede anular sin descuadrar el stock."));

        await _uow.BeginTransactionAsync(ct);
        try
        {
            foreach (var mov in movimientos)
            {
                var descResult = await _stock.DescontarAsync(
                    mov.ProductoId, mov.Cantidad,
                    TipoMovimiento.COMPRA_ANULADA,
                    null, $"Anulacion CMP-{cmd.CompraId}",
                    cmd.UsuarioId, ct);
                if (descResult.IsFailure)
                {
                    await _uow.RollbackTransactionAsync(ct);
                    return Result.Fail(descResult.Error!);
                }
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
