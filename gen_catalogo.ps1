$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'
function W($rel, $content) {
    $path = "$BASE\$rel"
    New-Item -ItemType Directory -Force -Path (Split-Path $path) | Out-Null
    Set-Content -Path $path -Value $content -Encoding UTF8
    Write-Host "  -> $([System.IO.Path]::GetFileName($rel))"
}

# ==================== CATALOGO.DOMAIN ====================
W 'src\Modules\Catalogo\Catalogo.Domain\Entities\Producto.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Producto : Entity<int>
{
    public int IdInterno { get; private set; }
    public string? Codigo { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string? Descripcion { get; private set; }
    public string? Observacion { get; private set; }
    public decimal Costo { get; private set; }
    public decimal Precio { get; private set; }
    public decimal PrecioMinimo { get; private set; }
    public int UnidadMedidaId { get; private set; }
    public int CategoriaId { get; private set; }
    public int? SubcategoriaId { get; private set; }
    public int? MarcaId { get; private set; }
    public char AfectacionIgv { get; private set; }
    public bool ControlStock { get; private set; }
    public bool Favorito { get; private set; }
    public bool EsMenu { get; private set; }
    public bool Seriado { get; private set; }
    public bool UsaLote { get; private set; }
    public bool Icbper { get; private set; }
    public int DiasVencimiento { get; private set; }
    public int Tipo { get; private set; }
    public bool MostrarWeb { get; private set; }
    public string? RutaImagen { get; private set; }
    public bool Habilitado { get; private set; }
    public bool Activo { get; private set; }

    private Producto() { }

    public static Producto Crear(int id, int idInterno, string? codigo, string nombre,
        decimal costo, decimal precio, decimal precioMinimo,
        int unidadMedidaId, int categoriaId, int? subcategoriaId, int? marcaId,
        char afectacionIgv, bool controlStock, string? descripcion = null)
    {
        return new Producto
        {
            Id = id, IdInterno = idInterno, Codigo = codigo,
            Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
            Descripcion = descripcion,
            Costo = Guard.NonNegative(costo, nameof(costo)),
            Precio = Guard.NonNegative(precio, nameof(precio)),
            PrecioMinimo = Guard.NonNegative(precioMinimo, nameof(precioMinimo)),
            UnidadMedidaId = unidadMedidaId, CategoriaId = categoriaId,
            SubcategoriaId = subcategoriaId, MarcaId = marcaId,
            AfectacionIgv = afectacionIgv, ControlStock = controlStock,
            Favorito = false, EsMenu = false, Seriado = false, UsaLote = false,
            Icbper = false, DiasVencimiento = 0, Tipo = 0,
            MostrarWeb = false, Habilitado = true, Activo = true,
        };
    }

    public void ActualizarCosto(decimal nuevoCosto)
        => Costo = Guard.NonNegative(nuevoCosto, nameof(nuevoCosto));

    public void ActualizarImagen(string ruta) => RutaImagen = ruta;

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
'@

W 'src\Modules\Catalogo\Catalogo.Domain\Entities\StockProducto.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class StockProducto : Entity<int>
{
    public int ProductoId { get; private set; }
    public decimal Stock { get; private set; }
    public decimal StockMinimo { get; private set; }

    private StockProducto() { }

    public static StockProducto Crear(int productoId, decimal stock = 0, decimal stockMinimo = 0)
        => new() { Id = productoId, ProductoId = productoId, Stock = stock, StockMinimo = stockMinimo };

    public void ActualizarStockMinimo(decimal nuevoMinimo)
        => StockMinimo = Guard.NonNegative(nuevoMinimo, nameof(nuevoMinimo));

    public void AplicarMovimiento(decimal cantidad) => Stock += cantidad;
}
'@

W 'src\Modules\Catalogo\Catalogo.Domain\Entities\Categoria.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Categoria : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string? Icono { get; private set; }
    public int? AmbienteId { get; private set; }
    public int? PadreId { get; private set; }

    private Categoria() { }

    public static Categoria Crear(int id, int idInterno, string nombre, string? icono, int? ambienteId, int? padreId)
        => new() { Id = id, IdInterno = idInterno, Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
                   Icono = icono, AmbienteId = ambienteId, PadreId = padreId };

    public void Actualizar(string nombre, string? icono) { Nombre = nombre; Icono = icono; }
}
'@

W 'src\Modules\Catalogo\Catalogo.Domain\Entities\UnidadMedida.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class UnidadMedida : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string Abreviatura { get; private set; } = default!;

    private UnidadMedida() { }
    public static UnidadMedida Crear(int id, int idInterno, string nombre, string abreviatura)
        => new() { Id = id, IdInterno = idInterno, Nombre = nombre, Abreviatura = abreviatura };
}
'@

W 'src\Modules\Catalogo\Catalogo.Domain\Entities\Marca.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Marca : Entity<int>
{
    public string Nombre { get; private set; } = default!;
    private Marca() { }
    public static Marca Crear(int id, string nombre) => new() { Id = id, Nombre = nombre };
}
'@

W 'src\Modules\Catalogo\Catalogo.Domain\Entities\Ambiente.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Ambiente : Entity<int>
{
    public int IdInterno { get; private set; }
    public string Nombre { get; private set; } = default!;
    private Ambiente() { }
    public static Ambiente Crear(int id, int idInterno, string nombre)
        => new() { Id = id, IdInterno = idInterno, Nombre = nombre };
}
'@

W 'src\Modules\Catalogo\Catalogo.Domain\CatalogoErrors.cs' @'
using Almacen.SharedKernel;

namespace Catalogo.Domain;

public static class CatalogoErrors
{
    public static Error ProductoNoEncontrado(int id) =>
        new("producto.no_encontrado", $"No existe el producto con id {id}.");
    public static Error CodigoDuplicado(string codigo) =>
        new("producto.codigo_duplicado", $"Ya existe un producto con codigo {codigo}.");
}
'@

# ==================== CATALOGO.APPLICATION ====================
W 'src\Modules\Catalogo\Catalogo.Application\Productos\ListarProductos\ListarProductosUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Catalogo.Application.Productos.ListarProductos;

public sealed record ListarProductosQuery(
    int Page = 1, int PageSize = 50,
    string? Search = null,
    string? Filtro = null);  // todos | control_stock | stock_bajo | agotados | inactivos

public sealed record ProductoListDto(
    int Id, string? Codigo, string Nombre,
    decimal Costo, decimal Precio, decimal? Stock,
    bool ControlStock, bool Activo);

public interface IProductoQueryService
{
    Task<PagedResult<ProductoListDto>> ListarAsync(ListarProductosQuery query, CancellationToken ct);
}

public sealed class ListarProductosUseCase : IUseCase<ListarProductosQuery, PagedResult<ProductoListDto>>
{
    private readonly IProductoQueryService _queries;
    public ListarProductosUseCase(IProductoQueryService queries) => _queries = queries;

    public async Task<Result<PagedResult<ProductoListDto>>> ExecuteAsync(
        ListarProductosQuery query, CancellationToken ct = default)
    {
        var result = await _queries.ListarAsync(query, ct);
        return Result<PagedResult<ProductoListDto>>.Ok(result);
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Application\Productos\ObtenerProducto\ObtenerProductoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Catalogo.Domain;

namespace Catalogo.Application.Productos.ObtenerProducto;

public sealed record ObtenerProductoQuery(int Id);

public sealed record ProductoFichaDto(
    int Id, string? Codigo, string Nombre, string? Descripcion,
    decimal Costo, decimal Precio, decimal PrecioMinimo,
    int UnidadMedidaId, string? UnidadMedidaNombre,
    int CategoriaId, string? CategoriaNombre,
    bool ControlStock, decimal? Stock, decimal? StockMinimo,
    string? RutaImagen, bool Activo,
    IReadOnlyList<MovimientoResumenDto> UltimosMovimientos);

public sealed record MovimientoResumenDto(
    string Tipo, decimal Cantidad, decimal? StockActual,
    DateTime Fecha, string? Comentario);

public interface IProductoFichaQueryService
{
    Task<ProductoFichaDto?> ObtenerAsync(int id, CancellationToken ct);
}

public sealed class ObtenerProductoUseCase : IUseCase<ObtenerProductoQuery, ProductoFichaDto>
{
    private readonly IProductoFichaQueryService _queries;
    public ObtenerProductoUseCase(IProductoFichaQueryService queries) => _queries = queries;

    public async Task<Result<ProductoFichaDto>> ExecuteAsync(ObtenerProductoQuery query, CancellationToken ct = default)
    {
        var dto = await _queries.ObtenerAsync(query.Id, ct);
        return dto is not null
            ? Result<ProductoFichaDto>.Ok(dto)
            : Result<ProductoFichaDto>.Fail(CatalogoErrors.ProductoNoEncontrado(query.Id));
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Application\Productos\CrearProducto\CrearProductoUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Catalogo.Domain;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Productos.CrearProducto;

public sealed record CrearProductoCommand(
    string? Codigo, string Nombre, string? Descripcion,
    decimal Costo, decimal Precio, decimal PrecioMinimo,
    int UnidadMedidaId, int CategoriaId, int? SubcategoriaId, int? MarcaId,
    char AfectacionIgv, bool ControlStock);

public sealed record CrearProductoResponse(int Id);

public interface IProductoRepository
{
    Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId, CancellationToken ct);
    Task AgregarAsync(Producto producto, CancellationToken ct);
    Task AgregarStockAsync(StockProducto stock, CancellationToken ct);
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
                var stock = StockProducto.Crear(id);
                await _repo.AgregarStockAsync(stock, ct);
            }

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearProductoResponse>.Ok(new CrearProductoResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}
'@

# ==================== CATALOGO.INFRASTRUCTURE ====================
W 'src\Modules\Catalogo\Catalogo.Infrastructure\Persistence\Configurations\ProductoConfiguration.cs' @'
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogo.Infrastructure.Persistence.Configurations;

public sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.IdInterno).HasColumnName("id_interno");
        builder.Property(p => p.Codigo).HasColumnName("codigo").HasMaxLength(30);
        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(200);
        builder.Property(p => p.Descripcion).HasColumnName("descripcion");
        builder.Property(p => p.Observacion).HasColumnName("observacion");
        builder.Property(p => p.Costo).HasColumnName("costo").HasPrecision(14, 4);
        builder.Property(p => p.Precio).HasColumnName("precio").HasPrecision(14, 4);
        builder.Property(p => p.PrecioMinimo).HasColumnName("precio_minimo").HasPrecision(14, 4);
        builder.Property(p => p.UnidadMedidaId).HasColumnName("unidad_medida_id");
        builder.Property(p => p.CategoriaId).HasColumnName("categoria_id");
        builder.Property(p => p.SubcategoriaId).HasColumnName("subcategoria_id");
        builder.Property(p => p.MarcaId).HasColumnName("marca_id");
        builder.Property(p => p.AfectacionIgv).HasColumnName("afectacion_igv").HasMaxLength(1);
        builder.Property(p => p.ControlStock).HasColumnName("control_stock");
        builder.Property(p => p.Favorito).HasColumnName("favorito");
        builder.Property(p => p.EsMenu).HasColumnName("es_menu");
        builder.Property(p => p.Seriado).HasColumnName("seriado");
        builder.Property(p => p.UsaLote).HasColumnName("usa_lote");
        builder.Property(p => p.Icbper).HasColumnName("icbper");
        builder.Property(p => p.DiasVencimiento).HasColumnName("dias_vencimiento");
        builder.Property(p => p.Tipo).HasColumnName("tipo");
        builder.Property(p => p.MostrarWeb).HasColumnName("mostrar_web");
        builder.Property(p => p.RutaImagen).HasColumnName("ruta_imagen").HasMaxLength(300);
        builder.Property(p => p.Habilitado).HasColumnName("habilitado");
        builder.Property(p => p.Activo).HasColumnName("activo");
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Infrastructure\Persistence\Configurations\StockProductoConfiguration.cs' @'
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogo.Infrastructure.Persistence.Configurations;

public sealed class StockProductoConfiguration : IEntityTypeConfiguration<StockProducto>
{
    public void Configure(EntityTypeBuilder<StockProducto> builder)
    {
        builder.ToTable("stock_producto");
        builder.HasKey(s => s.ProductoId);
        builder.Property(s => s.ProductoId).HasColumnName("producto_id");
        builder.Property(s => s.Stock).HasColumnName("stock").HasPrecision(14, 4);
        builder.Property(s => s.StockMinimo).HasColumnName("stock_minimo").HasPrecision(14, 4);
        builder.Ignore(s => s.Id);
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Infrastructure\Persistence\Configurations\CategoriaConfiguration.cs' @'
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogo.Infrastructure.Persistence.Configurations;

public sealed class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("categoria_producto");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.IdInterno).HasColumnName("id_interno");
        builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(100);
        builder.Property(c => c.Icono).HasColumnName("icono").HasMaxLength(50);
        builder.Property(c => c.AmbienteId).HasColumnName("ambiente_id");
        builder.Property(c => c.PadreId).HasColumnName("padre_id");
    }
}

public sealed class AmbienteConfiguration : IEntityTypeConfiguration<Ambiente>
{
    public void Configure(EntityTypeBuilder<Ambiente> builder)
    {
        builder.ToTable("ambiente");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.IdInterno).HasColumnName("id_interno");
        builder.Property(a => a.Nombre).HasColumnName("nombre").HasMaxLength(100);
    }
}

public sealed class UnidadMedidaConfiguration : IEntityTypeConfiguration<UnidadMedida>
{
    public void Configure(EntityTypeBuilder<UnidadMedida> builder)
    {
        builder.ToTable("unidad_medida");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.IdInterno).HasColumnName("id_interno");
        builder.Property(u => u.Nombre).HasColumnName("nombre").HasMaxLength(60);
        builder.Property(u => u.Abreviatura).HasColumnName("abreviatura").HasMaxLength(10);
    }
}

public sealed class MarcaConfiguration : IEntityTypeConfiguration<Marca>
{
    public void Configure(EntityTypeBuilder<Marca> builder)
    {
        builder.ToTable("marca");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.Nombre).HasColumnName("nombre").HasMaxLength(100);
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Infrastructure\Queries\ProductoQueryService.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Catalogo.Application.Productos.ListarProductos;
using Catalogo.Application.Productos.ObtenerProducto;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Infrastructure.Queries;

public sealed class ProductoQueryService : IProductoQueryService, IProductoFichaQueryService
{
    private readonly AppDbContext _db;
    public ProductoQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<ProductoListDto>> ListarAsync(ListarProductosQuery q, CancellationToken ct)
    {
        var query = _db.Set<Producto>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(p => p.Nombre.Contains(q.Search) ||
                (p.Codigo != null && p.Codigo.Contains(q.Search)));

        query = q.Filtro switch
        {
            "control_stock" => query.Where(p => p.ControlStock && p.Activo),
            "inactivos"     => query.Where(p => !p.Activo),
            _               => query.Where(p => p.Activo),
        };

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.Nombre)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Join(_db.Set<StockProducto>().AsNoTracking(),
                p => p.Id, s => s.ProductoId,
                (p, s) => new ProductoListDto(p.Id, p.Codigo, p.Nombre,
                    p.Costo, p.Precio, s.Stock, p.ControlStock, p.Activo))
            .ToListAsync(ct);

        return new PagedResult<ProductoListDto>(items, total, q.Page, q.PageSize);
    }

    public async Task<ProductoFichaDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        var p = await _db.Set<Producto>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return null;

        var stock = await _db.Set<StockProducto>().AsNoTracking()
            .FirstOrDefaultAsync(s => s.ProductoId == id, ct);

        return new ProductoFichaDto(
            p.Id, p.Codigo, p.Nombre, p.Descripcion,
            p.Costo, p.Precio, p.PrecioMinimo,
            p.UnidadMedidaId, null,
            p.CategoriaId, null,
            p.ControlStock, stock?.Stock, stock?.StockMinimo,
            p.RutaImagen, p.Activo,
            Array.Empty<MovimientoResumenDto>());
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Infrastructure\Persistence\ProductoRepository.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Infrastructure.Persistence;

public sealed class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _db;
    public ProductoRepository(AppDbContext db) => _db = db;

    public async Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId, CancellationToken ct)
        => await _db.Set<Producto>().AnyAsync(p =>
            p.Codigo == codigo && (exceptoId == null || p.Id != exceptoId), ct);

    public async Task AgregarAsync(Producto producto, CancellationToken ct)
        => await _db.Set<Producto>().AddAsync(producto, ct);

    public async Task AgregarStockAsync(StockProducto stock, CancellationToken ct)
        => await _db.Set<StockProducto>().AddAsync(stock, ct);
}
'@

W 'src\Modules\Catalogo\Catalogo.Infrastructure\DependencyInjection.cs' @'
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Application.Productos.ListarProductos;
using Catalogo.Application.Productos.ObtenerProducto;
using Catalogo.Infrastructure.Persistence;
using Catalogo.Infrastructure.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogoModule(this IServiceCollection services)
    {
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IProductoQueryService, ProductoQueryService>();
        services.AddScoped<IProductoFichaQueryService, ProductoQueryService>();
        services.AddScoped<ListarProductosUseCase>();
        services.AddScoped<ObtenerProductoUseCase>();
        services.AddScoped<CrearProductoUseCase>();
        return services;
    }
}
'@

W 'src\Modules\Catalogo\Catalogo.Api\CatalogoEndpoints.cs' @'
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Application.Productos.ListarProductos;
using Catalogo.Application.Productos.ObtenerProducto;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Catalogo.Api;

public static class CatalogoEndpoints
{
    public static IEndpointRouteBuilder MapCatalogoEndpoints(this IEndpointRouteBuilder app)
    {
        var productos = app.MapGroup("/api/v1/productos").WithTags("Productos").RequireAuthorization();

        productos.MapGet("/", async (
            [FromQuery] int page, [FromQuery] int pageSize,
            [FromQuery] string? search, [FromQuery] string? filtro,
            [FromServices] ListarProductosUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ListarProductosQuery(
                page > 0 ? page : 1,
                pageSize > 0 ? pageSize : 50,
                search, filtro), ct);
            return Results.Ok(r.Value);
        });

        productos.MapGet("/{id:int}", async (
            int id,
            [FromServices] ObtenerProductoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(new ObtenerProductoQuery(id), ct);
            return r.IsSuccess ? Results.Ok(r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 404,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        productos.MapPost("/", async (
            [FromBody] CrearProductoCommand cmd,
            [FromServices] CrearProductoUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess
                ? Results.Created($"/api/v1/productos/{r.Value!.Id}", r.Value)
                : Results.Problem(detail: r.Error!.Description, statusCode: 409,
                    extensions: new Dictionary<string, object?> { ["code"] = r.Error.Code });
        });

        return app;
    }
}
'@

Write-Host "Catalogo files done"
