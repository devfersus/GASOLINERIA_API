using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application.Entradas;

public sealed record RegistrarEntradaCommand(
    int ProductoId,
    decimal Cantidad,
    decimal CostoUnitario,
    string? NumeroGuia,
    string? Observacion,
    int UsuarioId);

public sealed class RegistrarEntradaUseCase : ICommandUseCase<RegistrarEntradaCommand>
{
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _uow;

    public RegistrarEntradaUseCase(IStockService stockService, IUnitOfWork uow)
    {
        _stockService = stockService;
        _uow = uow;
    }

    public async Task<Result> ExecuteAsync(RegistrarEntradaCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var result = await _stockService.IncrementarAsync(
                cmd.ProductoId, cmd.Cantidad, cmd.CostoUnitario,
                TipoMovimiento.ENTRADA, cmd.NumeroGuia, ComentarioGuia.Componer(cmd.NumeroGuia, cmd.Observacion), cmd.UsuarioId, ct);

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
