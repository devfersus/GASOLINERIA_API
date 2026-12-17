namespace Almacen.Domain.Salidas;

public sealed class SalidaDetalle
{
    public int SalidaId     { get; private set; }
    public int ProductoId   { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal CostoUnitario { get; private set; }

    private SalidaDetalle() { }

    public static SalidaDetalle Crear(int salidaId, int productoId, decimal cantidad, decimal costoUnitario)
        => new() { SalidaId = salidaId, ProductoId = productoId, Cantidad = cantidad, CostoUnitario = costoUnitario };
}
