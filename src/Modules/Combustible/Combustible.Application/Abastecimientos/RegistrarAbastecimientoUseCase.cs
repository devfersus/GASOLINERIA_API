using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Combustible.Application.Tanques;
using Combustible.Domain.Entities;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Combustible.Application.Abastecimientos;

public sealed record RegistrarAbastecimientoCommand(
    int EquipoId,
    int TanqueId,
    decimal Galones,
    decimal HorasTrabajadas,
    string? Observacion,
    int UsuarioId);

public sealed class RegistrarAbastecimientoUseCase : ICommandUseCase<RegistrarAbastecimientoCommand>
{
    private readonly IAbastecimientoRepository _repo;
    private readonly ITanqueRepository _tanqueRepo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarAbastecimientoUseCase(IAbastecimientoRepository repo, ITanqueRepository tanqueRepo,
        IStockService stock, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _tanqueRepo = tanqueRepo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(RegistrarAbastecimientoCommand cmd, CancellationToken ct = default)
    {
        // Buscar el tanque para obtener el productoId
        var tanque = await _tanqueRepo.ObtenerAsync(cmd.TanqueId, ct);
        if (tanque is null)
            return Result.Fail(new Error("Combustible.TanqueNoEncontrado",
                $"El tanque con id {cmd.TanqueId} no existe."));

        int productoId = tanque.ProductoId;

        await _uow.BeginTransactionAsync(ct);
        try
        {
            // Descontar stock del producto combustible
            var sr = await _stock.DescontarAsync(
                productoId, cmd.Galones, TipoMovimiento.ABASTECIMIENTO,
                $"ABAST-EQ{cmd.EquipoId}", cmd.Observacion, cmd.UsuarioId, ct);
            if (sr.IsFailure)
            {
                await _uow.RollbackTransactionAsync(ct);
                return Result.Fail(sr.Error!);
            }

            var ab = Abastecimiento.Crear(cmd.EquipoId, cmd.TanqueId, productoId, cmd.Galones,
                cmd.HorasTrabajadas, cmd.Observacion, _clock.UtcNow, cmd.UsuarioId);
            var id = await _idGen.NextIntAsync("abastecimiento", "id", ct);
            ab.SetId(id);

            await _repo.AgregarAsync(ab, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

