using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Inventario.Application.Stock;

public sealed record AjustarStockCommand(
    int ProductoId,
    decimal NuevaCantidad,
    string? Observacion,
    int UsuarioId);

public sealed class AjustarStockUseCase : ICommandUseCase<AjustarStockCommand>
{
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _uow;

    public AjustarStockUseCase(IStockService stockService, IUnitOfWork uow)
    {
        _stockService = stockService;
        _uow = uow;
    }

    public async Task<Result> ExecuteAsync(AjustarStockCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var result = await _stockService.AjustarAsync(
                cmd.ProductoId, cmd.NuevaCantidad, cmd.Observacion, cmd.UsuarioId, ct);

            if (result.IsFailure)
            {
                await _uow.RollbackTransactionAsync(ct);
                return Result.Fail(result.Error);
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
