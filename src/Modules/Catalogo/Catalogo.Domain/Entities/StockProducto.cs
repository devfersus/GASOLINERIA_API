using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class StockProducto : Entity<int>
{
    public int ProductoId { get; private set; }
    public decimal Stock { get; private set; }
    public decimal StockMinimo { get; private set; }

    private StockProducto() { }

    public static StockProducto Crear(int productoId, decimal stock = 0, decimal stockMinimo = 0)
        => new() { Id = productoId, ProductoId = productoId, Stock = stock, StockMinimo = stockMinimo };

    public void ActualizarStockMinimo(decimal nuevoMinimo)
        => StockMinimo = Guard.NonNegative(nuevoMinimo, nameof(nuevoMinimo));

    public void AplicarMovimiento(decimal cantidad) => Stock += cantidad;
}
