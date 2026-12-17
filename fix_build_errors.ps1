$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'

function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── FIX 1: Add FrameworkReference to all module .Api .csproj files ───────────
$apiProjects = @(
    'Modules\Seguridad\Seguridad.Api\Seguridad.Api.csproj',
    'Modules\Catalogo\Catalogo.Api\Catalogo.Api.csproj',
    'Modules\Personas\Personas.Api\Personas.Api.csproj',
    'Modules\Inventario\Inventario.Api\Inventario.Api.csproj',
    'Modules\Almacen\Almacen.Api\Almacen.Api.csproj',
    'Modules\Compras\Compras.Api\Compras.Api.csproj',
    'Modules\Maquinaria\Maquinaria.Api\Maquinaria.Api.csproj',
    'Modules\Combustible\Combustible.Api\Combustible.Api.csproj'
)

$fwRef = '  <ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App" /></ItemGroup>'

foreach ($proj in $apiProjects) {
    $full = "$BASE\$proj"
    if (Test-Path $full) {
        $xml = Get-Content $full -Raw
        if ($xml -notmatch 'Microsoft.AspNetCore.App') {
            $xml = $xml -replace '</Project>', "$fwRef`n</Project>"
            Set-Content -Path $full -Value $xml -Encoding UTF8
            Write-Host "  -> FrameworkRef added to $(Split-Path $full -Leaf)"
        }
    }
}

# ─── FIX 2: Salida.cs – add using for AlmacenErrors namespace ─────────────────
W 'Modules\Almacen\Almacen.Domain\Salidas\Salida.cs' @'
using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;

namespace Almacen.Domain.Salidas;

public enum EstadoSalida { ACTIVA, ANULADA }

public sealed class Salida : AggregateRoot<int>
{
    private readonly List<SalidaDetalle> _detalles = new();

    public int    CarpetaId    { get; private set; }
    public int    TrabajadorId { get; private set; }
    public int?   SolicitudId  { get; private set; }
    public EstadoSalida Estado { get; private set; }
    public string? Observacion { get; private set; }
    public DateTime FechaSalida{ get; private set; }
    public int    UsuarioId    { get; private set; }

    public IReadOnlyList<SalidaDetalle> Detalles => _detalles.AsReadOnly();

    private Salida() { }

    public static Salida Crear(int carpetaId, int trabajadorId, int? solicitudId,
        string? obs, DateTime fecha, int usuarioId)
    {
        return new Salida
        {
            CarpetaId    = carpetaId,
            TrabajadorId = trabajadorId,
            SolicitudId  = solicitudId,
            Estado       = EstadoSalida.ACTIVA,
            Observacion  = obs,
            FechaSalida  = fecha,
            UsuarioId    = usuarioId
        };
    }

    public void AgregarDetalle(int productoId, decimal cantidad, decimal costoUnitario)
    {
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(cantidad, nameof(cantidad));
        _detalles.Add(SalidaDetalle.Crear(Id, productoId, cantidad, costoUnitario));
    }

    public Result Anular()
    {
        if (Estado == EstadoSalida.ANULADA)
            return Result.Fail(AlmacenErrors.SalidaYaAnulada);
        Estado = EstadoSalida.ANULADA;
        return Result.Ok();
    }

    public void SetId(int id) { Id = id; }
}
'@

# ─── FIX 3: Replace ListarStockUseCase – remove AppDbContext, use port ────────
W 'Modules\Inventario\Inventario.Application\Stock\IStockQueryService.cs' @'
namespace Inventario.Application.Stock;

public interface IStockQueryService
{
    Task<PagedResult<StockItemDto>> ListarAsync(ListarStockQuery q, CancellationToken ct);
}
'@

W 'Modules\Inventario\Inventario.Application\Stock\ListarStockUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Inventario.Application.Stock;

public sealed record ListarStockQuery(
    int Page = 1, int PageSize = 20,
    string? Buscar = null,
    bool? SoloBajosDeStock = null,
    bool? SoloAgotados = null);

public sealed record StockItemDto(
    int ProductoId, string Codigo, string Nombre,
    string UnidadMedida, decimal Stock, decimal StockMinimo,
    bool ControlStock, bool BajoStock);

public sealed class ListarStockUseCase : IUseCase<ListarStockQuery, PagedResult<StockItemDto>>
{
    private readonly IStockQueryService _query;
    public ListarStockUseCase(IStockQueryService query) => _query = query;

    public async Task<Result<PagedResult<StockItemDto>>> ExecuteAsync(
        ListarStockQuery q, CancellationToken ct = default)
    {
        var result = await _query.ListarAsync(q, ct);
        return Result.Ok(result);
    }
}
'@

# ─── FIX 4: Implement IStockQueryService in Infrastructure ───────────────────
W 'Modules\Inventario\Inventario.Infrastructure\Queries\StockQueryService.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Inventario.Application.Stock;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Infrastructure.Queries;

internal sealed class StockQueryService : IStockQueryService
{
    private readonly AppDbContext _db;
    public StockQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<StockItemDto>> ListarAsync(ListarStockQuery q, CancellationToken ct)
    {
        // Raw SQL projection to avoid domain model coupling
        var sql = @"
            SELECT sp.producto_id as ProductoId, p.codigo as Codigo, p.nombre as Nombre,
                   u.nombre as UnidadMedida, sp.stock as Stock, p.stock_minimo as StockMinimo,
                   p.control_stock as ControlStock, p.activo as Activo
            FROM stock_producto sp
            JOIN producto p ON p.id = sp.producto_id
            LEFT JOIN unidad_medida u ON u.id = p.unidad_medida_id
            WHERE p.activo = true";

        var rows = await _db.Database
            .SqlQueryRaw<StockRow>(sql)
            .ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(q.Buscar))
            rows = rows.Where(r => r.Codigo.Contains(q.Buscar, StringComparison.OrdinalIgnoreCase)
                                || r.Nombre.Contains(q.Buscar, StringComparison.OrdinalIgnoreCase)).ToList();

        if (q.SoloBajosDeStock == true)
            rows = rows.Where(r => r.ControlStock && r.Stock <= r.StockMinimo && r.Stock > 0).ToList();

        if (q.SoloAgotados == true)
            rows = rows.Where(r => r.ControlStock && r.Stock == 0).ToList();

        var total = rows.Count;
        var items = rows
            .OrderBy(r => r.Nombre)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(r => new StockItemDto(
                r.ProductoId, r.Codigo, r.Nombre, r.UnidadMedida ?? "",
                r.Stock, r.StockMinimo, r.ControlStock,
                r.ControlStock && r.Stock <= r.StockMinimo))
            .ToList();

        return new PagedResult<StockItemDto>(items, total, q.Page, q.PageSize);
    }

    private sealed class StockRow
    {
        public int ProductoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string? UnidadMedida { get; set; }
        public decimal Stock { get; set; }
        public decimal StockMinimo { get; set; }
        public bool ControlStock { get; set; }
        public bool Activo { get; set; }
    }
}
'@

# Register IStockQueryService in Inventario DI
W 'Modules\Inventario\Inventario.Infrastructure\DependencyInjection.cs' @'
using Inventario.Application;
using Inventario.Application.Entradas;
using Inventario.Application.Stock;
using Inventario.Infrastructure.Persistence;
using Inventario.Infrastructure.Queries;
using Inventario.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Inventario.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventarioModule(this IServiceCollection services)
    {
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IStockQueryService, StockQueryService>();
        services.AddScoped<IMovimientoRepository, MovimientoRepository>();
        services.AddScoped<ListarStockUseCase>();
        services.AddScoped<RegistrarEntradaUseCase>();
        services.AddScoped<AjustarStockUseCase>();
        services.AddScoped<ListarMovimientosUseCase>();
        return services;
    }
}
'@

# ─── FIX 5: Replace ListarSolicitudesUseCase – remove AppDbContext ────────────
W 'Modules\Almacen\Almacen.Application\Solicitudes\ISolicitudQueryService.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;

namespace Almacen.Application.Solicitudes;

public sealed record ListarSolicitudesQuery(
    int Page = 1, int PageSize = 20,
    EstadoSolicitud? Estado = null,
    int? CarpetaId = null);

public sealed record SolicitudResumenDto(
    int Id, string Estado, int CarpetaId, string? NombreCarpeta,
    int TrabajadorId, string? NombreTrabajador, DateTime FechaCreacion);

public interface ISolicitudQueryService
{
    Task<PagedResult<SolicitudResumenDto>> ListarAsync(ListarSolicitudesQuery q, CancellationToken ct);
}
'@

W 'Modules\Almacen\Almacen.Application\Solicitudes\ListarSolicitudesUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Almacen.Application.Solicitudes;

public sealed class ListarSolicitudesUseCase : IUseCase<ListarSolicitudesQuery, PagedResult<SolicitudResumenDto>>
{
    private readonly ISolicitudQueryService _query;
    public ListarSolicitudesUseCase(ISolicitudQueryService query) => _query = query;

    public async Task<Result<PagedResult<SolicitudResumenDto>>> ExecuteAsync(
        ListarSolicitudesQuery q, CancellationToken ct = default)
    {
        return Result.Ok(await _query.ListarAsync(q, ct));
    }
}
'@

W 'Modules\Almacen\Almacen.Infrastructure\Queries\SolicitudQueryService.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Application.Solicitudes;
using Almacen.Domain.Solicitudes;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Queries;

internal sealed class SolicitudQueryService : ISolicitudQueryService
{
    private readonly AppDbContext _db;
    public SolicitudQueryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<SolicitudResumenDto>> ListarAsync(ListarSolicitudesQuery q, CancellationToken ct)
    {
        var query = _db.Set<Solicitud>().AsNoTracking();
        if (q.Estado.HasValue)  query = query.Where(s => s.Estado == q.Estado.Value);
        if (q.CarpetaId.HasValue) query = query.Where(s => s.CarpetaId == q.CarpetaId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.FechaCreacion)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(s => new SolicitudResumenDto(
                s.Id, s.Estado.ToString(), s.CarpetaId, null,
                s.TrabajadorId, null, s.FechaCreacion))
            .ToListAsync(ct);

        return new PagedResult<SolicitudResumenDto>(items, total, q.Page, q.PageSize);
    }
}
'@

# Update Almacen.Infrastructure DI
W 'Modules\Almacen\Almacen.Infrastructure\DependencyInjection.cs' @'
using Almacen.Application.Salidas;
using Almacen.Application.Solicitudes;
using Almacen.Infrastructure.Persistence;
using Almacen.Infrastructure.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Almacen.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAlmacenModule(this IServiceCollection services)
    {
        services.AddScoped<ISolicitudRepository, SolicitudRepository>();
        services.AddScoped<ISalidaRepository, SalidaRepository>();
        services.AddScoped<ISolicitudQueryService, SolicitudQueryService>();
        services.AddScoped<CrearSolicitudUseCase>();
        services.AddScoped<TransicionarSolicitudUseCase>();
        services.AddScoped<ListarSolicitudesUseCase>();
        services.AddScoped<RegistrarSalidaUseCase>();
        services.AddScoped<AnularSalidaUseCase>();
        return services;
    }
}
'@

# ─── FIX 6: EstadoTanqueUseCase – remove AppDbContext, use port ───────────────
W 'Modules\Combustible\Combustible.Application\Tanques\IEstadoTanqueQueryService.cs' @'
namespace Combustible.Application.Tanques;

public interface IEstadoTanqueQueryService
{
    Task<IReadOnlyList<EstadoTanqueDto>> ObtenerEstadoAsync(CancellationToken ct);
}

public sealed record EstadoTanqueDto(
    int TanqueId, string Nombre, int ProductoId,
    decimal CapacidadTotal, decimal StockActual, decimal PorcentajeOcupado);
'@

W 'Modules\Combustible\Combustible.Application\Tanques\EstadoTanqueUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;

namespace Combustible.Application.Tanques;

public sealed class EstadoTanqueUseCase : IUseCase<bool, IReadOnlyList<EstadoTanqueDto>>
{
    private readonly IEstadoTanqueQueryService _query;
    public EstadoTanqueUseCase(IEstadoTanqueQueryService query) => _query = query;

    public async Task<Result<IReadOnlyList<EstadoTanqueDto>>> ExecuteAsync(bool _, CancellationToken ct = default)
    {
        return Result.Ok(await _query.ObtenerEstadoAsync(ct));
    }
}
'@

W 'Modules\Combustible\Combustible.Infrastructure\Queries\EstadoTanqueQueryService.cs' @'
using Almacen.Infrastructure.Common.Persistence;
using Combustible.Application.Tanques;
using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Combustible.Infrastructure.Queries;

internal sealed class EstadoTanqueQueryService : IEstadoTanqueQueryService
{
    private readonly AppDbContext _db;
    public EstadoTanqueQueryService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<EstadoTanqueDto>> ObtenerEstadoAsync(CancellationToken ct)
    {
        var tanques = await _db.Set<Tanque>().AsNoTracking().Where(t => t.Activo).ToListAsync(ct);
        var result  = new List<EstadoTanqueDto>();

        foreach (var t in tanques)
        {
            var stock = await _db.Database
                .SqlQueryRaw<decimal>("SELECT stock FROM stock_producto WHERE producto_id = {0}", t.ProductoId)
                .FirstOrDefaultAsync(ct);

            var pct = t.CapacidadTotal > 0 ? Math.Round(stock / t.CapacidadTotal * 100, 1) : 0m;
            result.Add(new EstadoTanqueDto(t.Id, t.Nombre, t.ProductoId, t.CapacidadTotal, stock, pct));
        }

        return result;
    }
}
'@

# Update Combustible.Infrastructure DI
W 'Modules\Combustible\Combustible.Infrastructure\DependencyInjection.cs' @'
using Combustible.Application.Abastecimientos;
using Combustible.Application.Tanques;
using Combustible.Infrastructure.Persistence;
using Combustible.Infrastructure.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Combustible.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCombustibleModule(this IServiceCollection services)
    {
        services.AddScoped<ITanqueRepository, TanqueRepository>();
        services.AddScoped<IAbastecimientoRepository, AbastecimientoRepository>();
        services.AddScoped<IEstadoTanqueQueryService, EstadoTanqueQueryService>();
        services.AddScoped<RegistrarAbastecimientoUseCase>();
        services.AddScoped<EstadoTanqueUseCase>();
        return services;
    }
}
'@

Write-Host "All build fixes applied"
