using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Catalogo.Domain;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Productos.CrearProducto;

public sealed record CrearProductoCommand(
    string? Codigo, string Nombre, string? Descripcion,
    decimal Costo, decimal Precio, decimal PrecioMinimo,
    int UnidadMedidaId, int CategoriaId, int? SubcategoriaId, int? MarcaId,
    string AfectacionIgv, bool ControlStock, decimal? StockMinimo = null);

public sealed record CrearProductoResponse(int Id);

public interface IProductoRepository
{
    Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId, CancellationToken ct);
    Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task AgregarAsync(Producto producto, CancellationToken ct);
    Task AgregarStockAsync(StockProducto stock, CancellationToken ct);
    Task<StockProducto?> ObtenerStockAsync(int productoId, CancellationToken ct);
}

public sealed class CrearProductoUseCase : IUseCase<CrearProductoCommand, CrearProductoResponse>
{
    private readonly IProductoRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;

    public CrearProductoUseCase(IProductoRepository repo, IIdGenerator ids, IUnitOfWork uow)
    {
        _repo = repo; _ids = ids; _uow = uow;
    }

    public async Task<Result<CrearProductoResponse>> ExecuteAsync(
        CrearProductoCommand cmd, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(cmd.Codigo) &&
            await _repo.ExisteCodigoAsync(cmd.Codigo, null, ct))
            return Result<CrearProductoResponse>.Fail(CatalogoErrors.CodigoDuplicado(cmd.Codigo));

        if (cmd.StockMinimo < 0)
            return Result<CrearProductoResponse>.Fail(CatalogoErrors.StockMinimoNegativo);

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id = await _ids.NextIntAsync("producto", "id", ct);
            var idInterno = await _ids.NextIntAsync("producto", "id_interno", ct);
            var producto = Producto.Crear(id, idInterno, cmd.Codigo, cmd.Nombre,
                cmd.Costo, cmd.Precio, cmd.PrecioMinimo,
                cmd.UnidadMedidaId, cmd.CategoriaId, cmd.SubcategoriaId, cmd.MarcaId,
                cmd.AfectacionIgv, cmd.ControlStock, cmd.Descripcion);

            await _repo.AgregarAsync(producto, ct);

            if (cmd.ControlStock)
            {
                var stock = StockProducto.Crear(id, stockMinimo: cmd.StockMinimo ?? 0m);
                await _repo.AgregarStockAsync(stock, ct);
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearProductoResponse>.Ok(new CrearProductoResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
