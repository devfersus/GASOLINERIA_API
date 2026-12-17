using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public enum EstadoCompra { ACTIVA, ANULADA }

public sealed class Compra : AggregateRoot<int>
{
    private readonly List<CompraDetalle> _detalles = new();

    public int?   ProveedorId   { get; private set; }
    public int?   RequerimientoId { get; private set; }
    public string? NumeroFactura { get; private set; }
    public bool   Anulada       { get; private set; }
    public string? Observacion  { get; private set; }
    public DateTime FechaCompra { get; private set; }
    public decimal Importe      { get; private set; }

    public EstadoCompra Estado => Anulada ? EstadoCompra.ANULADA : EstadoCompra.ACTIVA;

    public IReadOnlyList<CompraDetalle> Detalles => _detalles.AsReadOnly();

    private Compra() { }

    public static Compra Crear(int? proveedorId, int? requerimientoId,
        string? factura, string? obs, DateTime fecha, int usuarioId)
    {
        return new Compra
        {
            ProveedorId     = proveedorId,
            RequerimientoId = requerimientoId,
            NumeroFactura   = factura,
            Anulada         = false,
            Observacion     = obs,
            FechaCompra     = fecha,
            Importe         = 0m
        };
    }

    public Result Anular()
    {
        if (Anulada)
            return Result.Fail(ComprasErrors.CompraYaAnulada);
        Anulada = true;
        return Result.Ok();
    }

    public void AgregarDetalle(int productoId, decimal cantidad, decimal costoUnitario)
    {
        _detalles.Add(CompraDetalle.Crear(Id, productoId, cantidad, costoUnitario));
        Importe += cantidad * costoUnitario;
    }

    public void SetId(int id) { Id = id; }
}
