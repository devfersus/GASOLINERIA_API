using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public sealed class MantenimientoRepuesto : Entity<int>
{
    public int MantenimientoId { get; private set; }
    public int ProductoId      { get; private set; }
    public decimal Cantidad    { get; private set; }
    public decimal CostoUnitario { get; private set; }

    private MantenimientoRepuesto() { }

    public static MantenimientoRepuesto Crear(int mantId, int productoId, decimal cantidad, decimal costo)
        => new() { MantenimientoId = mantId, ProductoId = productoId, Cantidad = cantidad, CostoUnitario = costo };
}
