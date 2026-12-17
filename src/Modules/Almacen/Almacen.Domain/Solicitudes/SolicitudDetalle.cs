namespace Almacen.Domain.Solicitudes;

public sealed class SolicitudDetalle
{
    public int SolicitudId          { get; private set; }
    public short Linea              { get; private set; }
    public int ProductoId           { get; private set; }
    public decimal Cantidad         { get; private set; }
    public decimal CantidadEntregada{ get; private set; }
    public decimal CantidadDevuelta { get; private set; }

    private SolicitudDetalle() { }

    public static SolicitudDetalle Crear(int solicitudId, short linea, int productoId, decimal cantidad)
        => new()
        {
            SolicitudId      = solicitudId,
            Linea            = linea,
            ProductoId       = productoId,
            Cantidad         = cantidad,
            CantidadEntregada = 0m,
            CantidadDevuelta  = 0m
        };
}
