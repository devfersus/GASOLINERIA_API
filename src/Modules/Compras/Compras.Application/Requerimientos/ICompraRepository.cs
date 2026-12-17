using Compras.Domain.Entities;

namespace Compras.Application.Requerimientos;

public sealed class CompraMovimientoRow
{
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
}

public interface ICompraRepository
{
    Task<Compra?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<CompraMovimientoRow>> ObtenerMovimientosCompraAsync(int compraId, CancellationToken ct);
    Task<IReadOnlyList<Compra>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Compra c, CancellationToken ct);
}
