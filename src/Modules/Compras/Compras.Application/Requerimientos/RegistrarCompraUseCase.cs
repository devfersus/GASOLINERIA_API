using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Compras.Domain.Entities;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed record DetalleCompraInput(int ProductoId, decimal Cantidad, decimal CostoUnitario);
public sealed record RegistrarCompraCommand(
    int? ProveedorId, int? RequerimientoId, string? NumeroFactura,
    string? Observacion, IReadOnlyList<DetalleCompraInput> Detalles, int UsuarioId);

public sealed class RegistrarCompraUseCase : ICommandUseCase<RegistrarCompraCommand>
{
    private readonly ICompraRepository _repo;
    private readonly IRequerimientoRepository _reqRepo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarCompraUseCase(ICompraRepository repo, IRequerimientoRepository reqRepo,
        IStockService stock, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _reqRepo = reqRepo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(RegistrarCompraCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Compras.SinDetalles", "La compra debe tener al menos un detalle."));

        // Normalize 0 to null for nullable FKs
        int? proveedorId = cmd.ProveedorId is null or 0 ? null : cmd.ProveedorId;
        int? requerimientoId = cmd.RequerimientoId is null or 0 ? null : cmd.RequerimientoId;

        // Validate requerimiento exists when provided
        if (requerimientoId.HasValue)
        {
            var reqExist = await _reqRepo.ObtenerConDetallesAsync(requerimientoId.Value, ct);
            if (reqExist is null)
                return Result.Fail(new Error("Compras.RequerimientoNoEncontrado",
                    $"El requerimiento con id {requerimientoId.Value} no existe."));
        }

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var compra = Compra.Crear(proveedorId, requerimientoId,
                cmd.NumeroFactura, cmd.Observacion, _clock.UtcNow, cmd.UsuarioId);
            var id = await _idGen.NextIntAsync("compra", "id_interno", ct);
            compra.SetId(id);

            foreach (var d in cmd.Detalles)
            {
                compra.AgregarDetalle(d.ProductoId, d.Cantidad, d.CostoUnitario);
                var r = await _stock.IncrementarAsync(
                    d.ProductoId, d.Cantidad, d.CostoUnitario,
                    TipoMovimiento.COMPRA, $"CMP-{id}", cmd.NumeroFactura, cmd.UsuarioId, ct,
                    compraId: id);
                if (r.IsFailure)
                {
                    await _uow.RollbackTransactionAsync(ct);
                    return Result.Fail(r.Error!);
                }
            }

            // Actualizar cantidades no ingresadas si hay requerimiento
            if (requerimientoId.HasValue)
            {
                var req = await _reqRepo.ObtenerConDetallesAsync(requerimientoId.Value, ct);
                if (req is not null)
                    foreach (var d in cmd.Detalles)
                    {
                        var det = req.Detalles.FirstOrDefault(x => x.ProductoId == d.ProductoId);
                        det?.RegistrarIngreso(d.Cantidad);
                    }
            }

            await _repo.AgregarAsync(compra, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

