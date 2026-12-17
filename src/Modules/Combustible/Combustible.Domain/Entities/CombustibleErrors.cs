using Almacen.SharedKernel;

namespace Combustible.Domain.Entities;

public static class CombustibleErrors
{
    public static readonly Error TanqueNoEncontrado   = new("Combustible.TanqueNoEncontrado",   "El tanque no existe.");
    public static readonly Error StockInsuficiente    = new("Combustible.StockInsuficiente",    "Stock de combustible insuficiente.");
}
