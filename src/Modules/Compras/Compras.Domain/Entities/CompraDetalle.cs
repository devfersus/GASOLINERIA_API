using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public sealed class CompraDetalle : Entity<int>
{
    public int CompraId        { get; private set; }
    public int ProductoId      { get; private set; }
    public decimal Cantidad    { get; private set; }
    public decimal CostoUnitario { get; private set; }

    private CompraDetalle() { }

    public static CompraDetalle Crear(int compraId, int productoId, decimal cantidad, decimal costo)
        => new() { CompraId = compraId, ProductoId = productoId, Cantidad = cantidad, CostoUnitario = costo };
}
