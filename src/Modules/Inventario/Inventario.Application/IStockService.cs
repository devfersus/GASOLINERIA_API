using Almacen.SharedKernel;
using Inventario.Domain.Entities;

namespace Inventario.Application;

public interface IStockService
{
    /// <summary>
    /// Descuenta stock del producto (SELECT FOR UPDATE).
    /// Lanza StockInsuficiente si control_stock y no alcanza.
    /// </summary>
    Task<Result<decimal>> DescontarAsync(
        int productoId, decimal cantidad, TipoMovimiento tipo,
        string? referencia, string? observacion, int usuarioId,
        CancellationToken ct = default);

    /// <summary>
    /// Incrementa stock del producto.
    /// </summary>
    Task<Result<decimal>> IncrementarAsync(
        int productoId, decimal cantidad, decimal costoUnitario,
        TipoMovimiento tipo, string? referencia, string? observacion,
        int usuarioId, CancellationToken ct = default,
        int? compraId = null);

    /// <summary>
    /// Establece el stock a un valor exacto (ajuste inventario).
    /// Calcula el delta y registra AJUSTE_ENTRADA o AJUSTE_SALIDA según corresponda.
    /// </summary>
    Task<Result<decimal>> AjustarAsync(
        int productoId, decimal nuevaCantidad, string? observacion,
        int usuarioId, CancellationToken ct = default);
}
