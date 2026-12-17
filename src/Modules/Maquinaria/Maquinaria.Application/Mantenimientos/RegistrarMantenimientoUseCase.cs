using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;
using Maquinaria.Application.Equipos;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Mantenimientos;

public sealed record RepuestoInput(int ProductoId, decimal Cantidad, decimal CostoUnitario);

public sealed record RegistrarMantenimientoCommand(
    int EquipoId, decimal LecturaNueva, string? Descripcion,
    IReadOnlyList<RepuestoInput> Repuestos, int UsuarioId, string? Tipo = null);

public sealed class RegistrarMantenimientoUseCase : ICommandUseCase<RegistrarMantenimientoCommand>
{
    private readonly IMantenimientoRepository _repo;
    private readonly IEquipoRepository _equipoRepo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarMantenimientoUseCase(IMantenimientoRepository repo, IEquipoRepository equipoRepo,
        IStockService stock, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    { _repo = repo; _equipoRepo = equipoRepo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow; }

    public async Task<Result> ExecuteAsync(RegistrarMantenimientoCommand cmd, CancellationToken ct = default)
    {
        var equipo = await _equipoRepo.ObtenerAsync(cmd.EquipoId, ct);
        if (equipo is null) return Result.Fail(MaquinariaErrors.EquipoNoEncontrado);

        var solicitados = cmd.Repuestos ?? [];
        if (solicitados.Any(r => r.Cantidad <= 0))
            return Result.Fail(new Error("Maquinaria.CantidadInvalida", "La cantidad de cada repuesto debe ser mayor a cero."));

        // Un repuesto repetido en varias filas se registra como una sola linea
        var repuestos = solicitados
            .GroupBy(r => r.ProductoId)
            .Select(g => new RepuestoInput(g.Key, g.Sum(r => r.Cantidad),
                g.Sum(r => r.Cantidad * r.CostoUnitario) / g.Sum(r => r.Cantidad)))
            .OrderBy(r => r.ProductoId)
            .ToList();

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var mant = Mantenimiento.Crear(cmd.EquipoId, cmd.LecturaNueva, cmd.Descripcion, _clock.UtcNow, cmd.UsuarioId,
                string.IsNullOrWhiteSpace(cmd.Tipo) ? "PREVENTIVO" : cmd.Tipo.Trim().ToUpperInvariant());
            var id = await _idGen.NextIntAsync("mantenimiento", "id", ct);
            mant.SetId(id);

            foreach (var r in repuestos)
            {
                mant.AgregarRepuesto(r.ProductoId, r.Cantidad, r.CostoUnitario);
                var sr = await _stock.DescontarAsync(
                    r.ProductoId, r.Cantidad, TipoMovimiento.MANTENIMIENTO,
                    $"MANT-{id}", cmd.Descripcion, cmd.UsuarioId, ct);
                if (sr.IsFailure)
                {
                    await _uow.RollbackTransactionAsync(ct);
                    return Result.Fail(sr.Error!);
                }
            }

            equipo.ActualizarLectura(cmd.LecturaNueva);
            await _repo.AgregarAsync(mant, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

