using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public sealed class RequerimientoDetalle : Entity<int>
{
    public int RequerimientoId        { get; private set; }
    public int ProductoId             { get; private set; }
    public decimal Cantidad           { get; private set; }
    public decimal CostoTotalEstimado { get; private set; }
    public decimal CantidadNoIngresada{ get; private set; }
    public string Descripcion         { get; private set; } = "";

    private RequerimientoDetalle() { }

    public static RequerimientoDetalle Crear(int reqId, int productoId, decimal cantidad, string? descripcion)
        => new()
        {
            RequerimientoId    = reqId,
            ProductoId         = productoId,
            Cantidad           = cantidad,
            CostoTotalEstimado = 0m,
            CantidadNoIngresada = cantidad,
            Descripcion        = descripcion ?? "Material solicitado"
        };

    public void RegistrarIngreso(decimal cantidad)
    {
        CantidadNoIngresada = Math.Max(0, CantidadNoIngresada - cantidad);
    }

    public void SetId(int id) { Id = id; }
}
