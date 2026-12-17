using Almacen.SharedKernel;

namespace Inventario.Domain.Entities;

public static class InventarioErrors
{
    public static readonly Error ProductoNoEncontrado  = new("Inventario.ProductoNoEncontrado",  "El producto no existe.");
    public static readonly Error StockInsuficiente     = new("Inventario.StockInsuficiente",     "Stock insuficiente para la operacion.");
    public static readonly Error StockNoNegativo       = new("Inventario.StockNoNegativo",       "El stock no puede quedar negativo.");
    public static readonly Error TipoMovimientoInvalido= new("Inventario.TipoInvalido",          "Tipo de movimiento no valido.");
}
