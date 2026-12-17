using Almacen.SharedKernel;

namespace Catalogo.Domain;

public static class CatalogoErrors
{
    public static Error ProductoNoEncontrado(int id) =>
        new("producto.no_encontrado", $"No existe el producto con id {id}.");
    public static readonly Error StockMinimoNegativo =
        new("producto.stock_minimo_negativo", "El stock minimo no puede ser negativo.");

    public static Error CodigoDuplicado(string codigo) =>
        new("producto.codigo_duplicado", $"Ya existe un producto con codigo {codigo}.");
}
