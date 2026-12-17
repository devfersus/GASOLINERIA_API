using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Domain;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Productos.ActualizarProducto;

public sealed record ActualizarProductoCommand(
    int Id, string? Codigo, string Nombre, string? Descripcion,
    decimal Costo, decimal Precio, decimal PrecioMinimo,
    int UnidadMedidaId, int CategoriaId, int? SubcategoriaId, int? MarcaId,
    string AfectacionIgv, bool ControlStock, bool Activo,
    decimal? StockMinimo = null);

public sealed class ActualizarProductoUseCase : ICommandUseCase<ActualizarProductoCommand>
{
    private readonly IProductoRepository _repo;
    private readonly IUnitOfWork _uow;
    public ActualizarProductoUseCase(IProductoRepository repo, IUnitOfWork uow)
    { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(ActualizarProductoCommand cmd, CancellationToken ct = default)
    {
        var p = await _repo.ObtenerPorIdAsync(cmd.Id, ct);
        if (p is null) return Result.Fail(CatalogoErrors.ProductoNoEncontrado(cmd.Id));

        if (!string.IsNullOrWhiteSpace(cmd.Codigo) &&
            await _repo.ExisteCodigoAsync(cmd.Codigo, cmd.Id, ct))
            return Result.Fail(CatalogoErrors.CodigoDuplicado(cmd.Codigo));

        if (cmd.StockMinimo < 0)
            return Result.Fail(CatalogoErrors.StockMinimoNegativo);

        p.Actualizar(cmd.Codigo, cmd.Nombre, cmd.Descripcion,
            cmd.Costo, cmd.Precio, cmd.PrecioMinimo,
            cmd.UnidadMedidaId, cmd.CategoriaId, cmd.SubcategoriaId, cmd.MarcaId,
            cmd.AfectacionIgv, cmd.ControlStock, cmd.Activo);

        if (cmd.ControlStock)
        {
            var stock = await _repo.ObtenerStockAsync(cmd.Id, ct);
            if (stock is null)
                // El producto se creo sin control de stock: aun no tiene fila en stock_producto
                await _repo.AgregarStockAsync(StockProducto.Crear(cmd.Id, stockMinimo: cmd.StockMinimo ?? 0m), ct);
            else if (cmd.StockMinimo.HasValue)
                stock.ActualizarStockMinimo(cmd.StockMinimo.Value);
        }

        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
