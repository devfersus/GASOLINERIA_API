using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application.Stock;

public sealed record ListarMovimientosQuery(
    int? ProductoId = null,
    string? Tipo = null,
    int Page = 1,
    int PageSize = 50);

public sealed record MovimientoDto(
    int Id, string Tipo, decimal Cantidad, decimal CostoUnitario,
    string? Referencia, string? Observacion, DateTime Fecha, int UsuarioId,
    int ProductoId, string? ProductoNombre,
    decimal? StockAnterior, decimal? StockNuevo, string? NumeroGuia);

public sealed class ListarMovimientosUseCase : IUseCase<ListarMovimientosQuery, PagedResult<MovimientoDto>>
{
    private readonly IMovimientoRepository _repo;
    public ListarMovimientosUseCase(IMovimientoRepository repo) => _repo = repo;

    public async Task<Result<PagedResult<MovimientoDto>>> ExecuteAsync(
        ListarMovimientosQuery q, CancellationToken ct = default)
    {
        var items = await _repo.ListarAsync(q.ProductoId, q.Tipo, q.Page, q.PageSize, ct);
        var total = await _repo.ContarAsync(q.ProductoId, q.Tipo, ct);
        var nombres = await _repo.ObtenerNombresProductosAsync(items.Select(m => m.ProductoId).ToList(), ct);
        var dtos = items.Select(m =>
        {
            var (guia, observacion) = m.Tipo == TipoMovimiento.ENTRADA
                ? ComentarioGuia.Separar(m.Observacion)
                : (null, m.Observacion);
            return new MovimientoDto(
                m.Id, m.Tipo.ToString(), m.Cantidad, m.CostoUnitario,
                m.Referencia, observacion, m.FechaMovimiento, m.UsuarioId,
                m.ProductoId, nombres.GetValueOrDefault(m.ProductoId),
                m.StockAnterior, m.StockActual, guia);
        }).ToList();
        return Result.Ok(new PagedResult<MovimientoDto>(dtos, total, q.Page, q.PageSize));
    }
}
