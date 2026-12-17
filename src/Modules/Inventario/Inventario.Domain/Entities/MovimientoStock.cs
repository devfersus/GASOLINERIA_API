using Almacen.SharedKernel;

namespace Inventario.Domain.Entities;

public enum TipoMovimiento
{
    ENTRADA,
    SALIDA,
    AJUSTE_ENTRADA,
    AJUSTE_SALIDA,
    DEVOLUCION,
    COMPRA,
    SALIDA_ANULADA,
    COMPRA_ANULADA,
    MANTENIMIENTO,
    ABASTECIMIENTO
}

public sealed class MovimientoStock : Entity<int>
{
    public int ProductoId { get; private set; }
    public TipoMovimiento Tipo { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal CostoUnitario { get; private set; }
    public string? Referencia { get; private set; }
    public string? Observacion { get; private set; }
    public int UsuarioId { get; private set; }
    public DateTime FechaMovimiento { get; private set; }
    public int? CompraId { get; private set; }
    public decimal? StockAnterior { get; private set; }
    public decimal? StockActual { get; private set; }

    private MovimientoStock() { }

    public static MovimientoStock Crear(
        int productoId, TipoMovimiento tipo, decimal cantidad,
        decimal costoUnitario, string? referencia, string? observacion,
        int usuarioId, DateTime fecha, int? compraId = null,
        decimal? stockAnterior = null, decimal? stockActual = null)
    {
        Guard.Positive(cantidad, nameof(cantidad));
        Guard.NonNegative(costoUnitario, nameof(costoUnitario));
        return new MovimientoStock
        {
            ProductoId    = productoId,
            Tipo          = tipo,
            Cantidad      = cantidad,
            CostoUnitario = costoUnitario,
            Referencia    = referencia,
            Observacion   = observacion,
            UsuarioId     = usuarioId,
            FechaMovimiento = fecha,
            CompraId      = compraId,
            StockAnterior = stockAnterior,
            StockActual   = stockActual
        };
    }

    public void SetId(int id) { Id = id; }
}
