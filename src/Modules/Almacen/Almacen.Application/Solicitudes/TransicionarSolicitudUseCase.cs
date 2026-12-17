using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Almacen.Application.Solicitudes;

public enum AccionSolicitud { Aceptar, Aprobar, Entregar, Devolver, Rechazar }

public sealed record TransicionarSolicitudCommand(int SolicitudId, AccionSolicitud Accion, int UsuarioId);

public sealed class TransicionarSolicitudUseCase : ICommandUseCase<TransicionarSolicitudCommand>
{
    private readonly ISolicitudRepository _repo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public TransicionarSolicitudUseCase(
        ISolicitudRepository repo, IStockService stock, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(TransicionarSolicitudCommand cmd, CancellationToken ct = default)
    {
        var s = await _repo.ObtenerConDetallesAsync(cmd.SolicitudId, ct);
        if (s is null) return Result.Fail(AlmacenErrors.SolicitudNoEncontrada);

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var prevCount = s.Historial.Count;
            var ahora = _clock.UtcNow;

            Result r = cmd.Accion switch
            {
                AccionSolicitud.Aceptar  => s.Aceptar(cmd.UsuarioId, ahora),
                AccionSolicitud.Aprobar  => s.Aprobar(cmd.UsuarioId, ahora),
                AccionSolicitud.Devolver => await DevolverAsync(s, cmd.UsuarioId, ahora, ct),
                AccionSolicitud.Rechazar => s.Rechazar(cmd.UsuarioId, ahora),
                AccionSolicitud.Entregar => await EntregarAsync(s, cmd.UsuarioId, ahora, ct),
                _ => Result.Fail(new Error("Almacen.AccionInvalida", "Accion desconocida."))
            };

            if (r.IsFailure)
            {
                await _uow.RollbackTransactionAsync(ct);
                return Result.Fail(r.Error!);
            }

            // Generate IDs for new historial entries added by the transition
            for (int i = prevCount; i < s.Historial.Count; i++)
            {
                var hId = await _idGen.NextIntAsync("solicitud_historial", "id", ct);
                s.Historial[i].SetId(hId);
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result.Ok();
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }

    private async Task<Result> DevolverAsync(Solicitud s, int usuarioId, DateTime ahora, CancellationToken ct)
    {
        // Primero se valida la transicion: solo una solicitud ENTREGADA regresa stock
        var transicion = s.Devolver(usuarioId, ahora);
        if (transicion.IsFailure) return transicion;

        foreach (var d in s.Detalles.OrderBy(x => x.ProductoId))
        {
            var r = await _stock.IncrementarAsync(
                d.ProductoId, d.Cantidad, 0m, TipoMovimiento.DEVOLUCION,
                $"SOL-{s.Id}", $"Devolucion SOL-{s.Id}", usuarioId, ct);
            if (r.IsFailure) return Result.Fail(r.Error!);
        }
        return Result.Ok();
    }

    private async Task<Result> EntregarAsync(Solicitud s, int usuarioId, DateTime ahora, CancellationToken ct)
    {
        // Descontar stock de cada detalle
        foreach (var d in s.Detalles.OrderBy(x => x.ProductoId))
        {
            var r = await _stock.DescontarAsync(
                d.ProductoId, d.Cantidad, TipoMovimiento.SALIDA,
                $"SOL-{s.Id}", null, usuarioId, ct);
            if (r.IsFailure) return Result.Fail(r.Error!);
        }
        return s.Entregar(usuarioId, ahora);
    }
}
