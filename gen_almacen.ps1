$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API\src'
function W($rel, $content) {
    $full = "$BASE\$rel"
    $dir  = Split-Path $full
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $full -Value $content -Encoding UTF8
    Write-Host "  -> $(Split-Path $full -Leaf)"
}

# ─── DOMAIN ───────────────────────────────────────────────────────────────────
W 'Modules\Almacen\Almacen.Domain\Solicitudes\EstadoSolicitud.cs' @'
namespace Almacen.Domain.Solicitudes;

public enum EstadoSolicitud
{
    PENDIENTE,
    ACEPTADO,
    APROBADO,
    ENTREGADO,
    DEVUELTO,
    RECHAZADO,
    ANULADO
}
'@

W 'Modules\Almacen\Almacen.Domain\Solicitudes\Solicitud.cs' @'
using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public sealed class Solicitud : AggregateRoot<int>
{
    private readonly List<SolicitudDetalle>   _detalles   = new();
    private readonly List<SolicitudHistorial> _historial  = new();

    public int    CarpetaId   { get; private set; }
    public int    TrabajadorId{ get; private set; }
    public EstadoSolicitud Estado { get; private set; }
    public string? Observacion{ get; private set; }
    public DateTime FechaCreacion { get; private set; }

    public IReadOnlyList<SolicitudDetalle>   Detalles  => _detalles.AsReadOnly();
    public IReadOnlyList<SolicitudHistorial> Historial => _historial.AsReadOnly();

    private Solicitud() { }

    public static Solicitud Crear(int carpetaId, int trabajadorId, string? obs, DateTime ahora)
    {
        Guard.Positive(carpetaId,    nameof(carpetaId));
        Guard.Positive(trabajadorId, nameof(trabajadorId));
        var s = new Solicitud
        {
            CarpetaId    = carpetaId,
            TrabajadorId = trabajadorId,
            Estado       = EstadoSolicitud.PENDIENTE,
            Observacion  = obs,
            FechaCreacion= ahora
        };
        s._historial.Add(SolicitudHistorial.Crear(0, EstadoSolicitud.PENDIENTE, 0, ahora));
        return s;
    }

    public Result Aceptar(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.PENDIENTE)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.ACEPTADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.ACEPTADO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Aprobar(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.ACEPTADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.APROBADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.APROBADO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Entregar(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.APROBADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.ENTREGADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.ENTREGADO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Devolver(int usuarioId, DateTime ahora)
    {
        if (Estado != EstadoSolicitud.ENTREGADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.DEVUELTO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.DEVUELTO, usuarioId, ahora));
        return Result.Ok();
    }

    public Result Rechazar(int usuarioId, DateTime ahora)
    {
        if (Estado is EstadoSolicitud.ENTREGADO or EstadoSolicitud.DEVUELTO or EstadoSolicitud.RECHAZADO)
            return Result.Fail(AlmacenErrors.TransicionInvalida);
        Estado = EstadoSolicitud.RECHAZADO;
        _historial.Add(SolicitudHistorial.Crear(Id, EstadoSolicitud.RECHAZADO, usuarioId, ahora));
        return Result.Ok();
    }

    public void AgregarDetalle(int productoId, decimal cantidad, string? observacion)
    {
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(cantidad, nameof(cantidad));
        _detalles.Add(SolicitudDetalle.Crear(Id, productoId, cantidad, observacion));
    }

    public void SetId(int id) { Id = id; }
}
'@

W 'Modules\Almacen\Almacen.Domain\Solicitudes\SolicitudDetalle.cs' @'
using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public sealed class SolicitudDetalle : Entity<int>
{
    public int SolicitudId { get; private set; }
    public int ProductoId  { get; private set; }
    public decimal Cantidad{ get; private set; }
    public string? Observacion { get; private set; }

    private SolicitudDetalle() { }

    public static SolicitudDetalle Crear(int solicitudId, int productoId, decimal cantidad, string? obs)
        => new() { SolicitudId = solicitudId, ProductoId = productoId, Cantidad = cantidad, Observacion = obs };
}
'@

W 'Modules\Almacen\Almacen.Domain\Solicitudes\SolicitudHistorial.cs' @'
using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public sealed class SolicitudHistorial : Entity<int>
{
    public int SolicitudId { get; private set; }
    public EstadoSolicitud Estado { get; private set; }
    public int UsuarioId   { get; private set; }
    public DateTime Fecha  { get; private set; }

    private SolicitudHistorial() { }

    public static SolicitudHistorial Crear(int solicitudId, EstadoSolicitud estado, int usuarioId, DateTime fecha)
        => new() { SolicitudId = solicitudId, Estado = estado, UsuarioId = usuarioId, Fecha = fecha };
}
'@

W 'Modules\Almacen\Almacen.Domain\Salidas\Salida.cs' @'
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

W 'Modules\Almacen\Almacen.Domain\Salidas\SalidaDetalle.cs' @'
using Almacen.SharedKernel;

namespace Almacen.Domain.Salidas;

public sealed class SalidaDetalle : Entity<int>
{
    public int SalidaId     { get; private set; }
    public int ProductoId   { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal CostoUnitario { get; private set; }

    private SalidaDetalle() { }

    public static SalidaDetalle Crear(int salidaId, int productoId, decimal cantidad, decimal costoUnitario)
        => new() { SalidaId = salidaId, ProductoId = productoId, Cantidad = cantidad, CostoUnitario = costoUnitario };
}
'@

W 'Modules\Almacen\Almacen.Domain\Solicitudes\AlmacenErrors.cs' @'
using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public static class AlmacenErrors
{
    public static readonly Error SolicitudNoEncontrada = new("Almacen.SolicitudNoEncontrada", "La solicitud no existe.");
    public static readonly Error TransicionInvalida    = new("Almacen.TransicionInvalida",    "Transicion de estado no permitida.");
    public static readonly Error SalidaNoEncontrada    = new("Almacen.SalidaNoEncontrada",    "La salida no existe.");
    public static readonly Error SalidaYaAnulada       = new("Almacen.SalidaYaAnulada",       "La salida ya fue anulada.");
}
'@

# ─── APPLICATION ──────────────────────────────────────────────────────────────
W 'Modules\Almacen\Almacen.Application\Solicitudes\ISolicitudRepository.cs' @'
using Almacen.Domain.Solicitudes;

namespace Almacen.Application.Solicitudes;

public interface ISolicitudRepository
{
    Task<Solicitud?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task AgregarAsync(Solicitud s, CancellationToken ct);
}
'@

W 'Modules\Almacen\Almacen.Application\Solicitudes\CrearSolicitudUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;

namespace Almacen.Application.Solicitudes;

public sealed record DetalleSolicitudInput(int ProductoId, decimal Cantidad, string? Observacion);

public sealed record CrearSolicitudCommand(
    int CarpetaId,
    int TrabajadorId,
    string? Observacion,
    IReadOnlyList<DetalleSolicitudInput> Detalles);

public sealed class CrearSolicitudUseCase : ICommandUseCase<CrearSolicitudCommand>
{
    private readonly ISolicitudRepository _repo;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public CrearSolicitudUseCase(ISolicitudRepository repo, IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _idGen = idGen; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(CrearSolicitudCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Almacen.SinDetalles", "La solicitud debe tener al menos un detalle."));

        var solicitud = Solicitud.Crear(cmd.CarpetaId, cmd.TrabajadorId, cmd.Observacion, _clock.UtcNow);
        var id = await _idGen.NextIntAsync("solicitud", "id", ct);
        solicitud.SetId(id);

        foreach (var d in cmd.Detalles)
            solicitud.AgregarDetalle(d.ProductoId, d.Cantidad, d.Observacion);

        await _repo.AgregarAsync(solicitud, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Almacen\Almacen.Application\Solicitudes\TransicionarSolicitudUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Almacen.Application.Solicitudes;

public enum AccionSolicitud { Aceptar, Aprobar, Entregar, Devolver, Rechazar }

public sealed record TransicionarSolicitudCommand(int SolicitudId, AccionSolicitud Accion, int UsuarioId);

public sealed class TransicionarSolicitudUseCase : ICommandUseCase<TransicionarSolicitudCommand>
{
    private readonly ISolicitudRepository _repo;
    private readonly IStockService _stock;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public TransicionarSolicitudUseCase(
        ISolicitudRepository repo, IStockService stock, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _stock = stock; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(TransicionarSolicitudCommand cmd, CancellationToken ct = default)
    {
        var s = await _repo.ObtenerConDetallesAsync(cmd.SolicitudId, ct);
        if (s is null) return Result.Fail(AlmacenErrors.SolicitudNoEncontrada);

        var ahora = _clock.UtcNow;

        Result r = cmd.Accion switch
        {
            AccionSolicitud.Aceptar  => s.Aceptar(cmd.UsuarioId, ahora),
            AccionSolicitud.Aprobar  => s.Aprobar(cmd.UsuarioId, ahora),
            AccionSolicitud.Devolver => s.Devolver(cmd.UsuarioId, ahora),
            AccionSolicitud.Rechazar => s.Rechazar(cmd.UsuarioId, ahora),
            AccionSolicitud.Entregar => await EntregarAsync(s, cmd.UsuarioId, ahora, ct),
            _ => Result.Fail(new Error("Almacen.AccionInvalida", "Accion desconocida."))
        };

        if (r.IsFailure) return r;
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    private async Task<Result> EntregarAsync(Solicitud s, int usuarioId, DateTime ahora, CancellationToken ct)
    {
        // Descontar stock de cada detalle
        foreach (var d in s.Detalles.OrderBy(x => x.ProductoId))
        {
            var r = await _stock.DescontarAsync(
                d.ProductoId, d.Cantidad, TipoMovimiento.SALIDA,
                $"SOL-{s.Id}", d.Observacion, usuarioId, ct);
            if (r.IsFailure) return r;
        }
        return s.Entregar(usuarioId, ahora);
    }
}
'@

W 'Modules\Almacen\Almacen.Application\Solicitudes\ListarSolicitudesUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Application.Solicitudes;

public sealed record ListarSolicitudesQuery(
    int Page = 1, int PageSize = 20,
    EstadoSolicitud? Estado = null,
    int? CarpetaId = null);

public sealed record SolicitudResumenDto(
    int Id, string Estado, int CarpetaId, string? NombreCarpeta,
    int TrabajadorId, string? NombreTrabajador, DateTime FechaCreacion);

public sealed class ListarSolicitudesUseCase : IUseCase<ListarSolicitudesQuery, PagedResult<SolicitudResumenDto>>
{
    private readonly AppDbContext _db;
    public ListarSolicitudesUseCase(AppDbContext db) => _db = db;

    public async Task<Result<PagedResult<SolicitudResumenDto>>> ExecuteAsync(
        ListarSolicitudesQuery q, CancellationToken ct = default)
    {
        var query = _db.Set<Solicitud>().AsNoTracking();

        if (q.Estado.HasValue)
            query = query.Where(s => s.Estado == q.Estado.Value);
        if (q.CarpetaId.HasValue)
            query = query.Where(s => s.CarpetaId == q.CarpetaId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.FechaCreacion)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(s => new SolicitudResumenDto(
                s.Id, s.Estado.ToString(), s.CarpetaId, null,
                s.TrabajadorId, null, s.FechaCreacion))
            .ToListAsync(ct);

        return Result.Ok(new PagedResult<SolicitudResumenDto>(items, total, q.Page, q.PageSize));
    }
}
'@

W 'Modules\Almacen\Almacen.Application\Salidas\ISalidaRepository.cs' @'
using Almacen.Domain.Salidas;

namespace Almacen.Application.Salidas;

public interface ISalidaRepository
{
    Task<Salida?> ObtenerConDetallesAsync(int id, CancellationToken ct);
    Task AgregarAsync(Salida s, CancellationToken ct);
}
'@

W 'Modules\Almacen\Almacen.Application\Salidas\RegistrarSalidaUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Domain.Salidas;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;

namespace Almacen.Application.Salidas;

public sealed record DetalleSalidaInput(int ProductoId, decimal Cantidad, decimal CostoUnitario);

public sealed record RegistrarSalidaCommand(
    int CarpetaId,
    int TrabajadorId,
    int? SolicitudId,
    string? Observacion,
    IReadOnlyList<DetalleSalidaInput> Detalles,
    int UsuarioId);

public sealed class RegistrarSalidaUseCase : ICommandUseCase<RegistrarSalidaCommand>
{
    private readonly ISalidaRepository _repo;
    private readonly IStockService _stock;
    private readonly IIdGenerator _idGen;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public RegistrarSalidaUseCase(ISalidaRepository repo, IStockService stock,
        IIdGenerator idGen, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _stock = stock; _idGen = idGen; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(RegistrarSalidaCommand cmd, CancellationToken ct = default)
    {
        if (cmd.Detalles is null || cmd.Detalles.Count == 0)
            return Result.Fail(new Error("Almacen.SinDetalles", "La salida debe tener al menos un detalle."));

        var salida = Salida.Crear(cmd.CarpetaId, cmd.TrabajadorId, cmd.SolicitudId,
            cmd.Observacion, _clock.UtcNow, cmd.UsuarioId);
        var id = await _idGen.NextIntAsync("salida", "id", ct);
        salida.SetId(id);

        foreach (var d in cmd.Detalles.OrderBy(x => x.ProductoId))
        {
            var r = await _stock.DescontarAsync(
                d.ProductoId, d.Cantidad, TipoMovimiento.SALIDA,
                $"SAL-{id}", cmd.Observacion, cmd.UsuarioId, ct);
            if (r.IsFailure) return r;
            salida.AgregarDetalle(d.ProductoId, d.Cantidad, d.CostoUnitario);
        }

        await _repo.AgregarAsync(salida, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

W 'Modules\Almacen\Almacen.Application\Salidas\AnularSalidaUseCase.cs' @'
using Almacen.Application.Abstractions;
using Almacen.Domain.Salidas;
using Almacen.SharedKernel;
using Inventario.Application;
using Inventario.Domain.Entities;
using Almacen.Domain.Solicitudes;

namespace Almacen.Application.Salidas;

public sealed record AnularSalidaCommand(int SalidaId, int UsuarioId);

public sealed class AnularSalidaUseCase : ICommandUseCase<AnularSalidaCommand>
{
    private readonly ISalidaRepository _repo;
    private readonly IStockService _stock;
    private readonly IClock _clock;
    private readonly IUnitOfWork _uow;

    public AnularSalidaUseCase(ISalidaRepository repo, IStockService stock, IClock clock, IUnitOfWork uow)
    {
        _repo = repo; _stock = stock; _clock = clock; _uow = uow;
    }

    public async Task<Result> ExecuteAsync(AnularSalidaCommand cmd, CancellationToken ct = default)
    {
        var salida = await _repo.ObtenerConDetallesAsync(cmd.SalidaId, ct);
        if (salida is null) return Result.Fail(AlmacenErrors.SalidaNoEncontrada);

        var r = salida.Anular();
        if (r.IsFailure) return r;

        // Devolver stock
        foreach (var d in salida.Detalles.OrderBy(x => x.ProductoId))
        {
            var ri = await _stock.IncrementarAsync(
                d.ProductoId, d.Cantidad, d.CostoUnitario,
                TipoMovimiento.SALIDA_ANULADA,
                $"ANULA-SAL-{salida.Id}", null, cmd.UsuarioId, ct);
            if (ri.IsFailure) return ri;
        }

        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
'@

# ─── INFRASTRUCTURE ──────────────────────────────────────────────────────────
W 'Modules\Almacen\Almacen.Infrastructure\Persistence\Configurations\SolicitudConfiguration.cs' @'
using Almacen.Domain.Solicitudes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Almacen.Infrastructure.Persistence.Configurations;

public sealed class SolicitudConfiguration : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(EntityTypeBuilder<Solicitud> b)
    {
        b.ToTable("solicitud");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.CarpetaId).HasColumnName("carpeta_id").IsRequired();
        b.Property(x => x.TrabajadorId).HasColumnName("trabajador_id").IsRequired();
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>().IsRequired();
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(500);
        b.Property(x => x.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.SolicitudId);
        b.HasMany(x => x.Historial).WithOne().HasForeignKey(h => h.SolicitudId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
        b.Navigation(x => x.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class SolicitudDetalleConfiguration : IEntityTypeConfiguration<SolicitudDetalle>
{
    public void Configure(EntityTypeBuilder<SolicitudDetalle> b)
    {
        b.ToTable("solicitud_detalle");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SolicitudId).HasColumnName("solicitud_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)");
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(300);
    }
}

public sealed class SolicitudHistorialConfiguration : IEntityTypeConfiguration<SolicitudHistorial>
{
    public void Configure(EntityTypeBuilder<SolicitudHistorial> b)
    {
        b.ToTable("solicitud_historial");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SolicitudId).HasColumnName("solicitud_id");
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>();
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.Property(x => x.Fecha).HasColumnName("fecha");
    }
}
'@

W 'Modules\Almacen\Almacen.Infrastructure\Persistence\Configurations\SalidaConfiguration.cs' @'
using Almacen.Domain.Salidas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Almacen.Infrastructure.Persistence.Configurations;

public sealed class SalidaConfiguration : IEntityTypeConfiguration<Salida>
{
    public void Configure(EntityTypeBuilder<Salida> b)
    {
        b.ToTable("salida");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.CarpetaId).HasColumnName("carpeta_id").IsRequired();
        b.Property(x => x.TrabajadorId).HasColumnName("trabajador_id").IsRequired();
        b.Property(x => x.SolicitudId).HasColumnName("solicitud_id");
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>();
        b.Property(x => x.Observacion).HasColumnName("observacion").HasMaxLength(500);
        b.Property(x => x.FechaSalida).HasColumnName("fecha_salida").IsRequired();
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id").IsRequired();
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.SalidaId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class SalidaDetalleConfiguration : IEntityTypeConfiguration<SalidaDetalle>
{
    public void Configure(EntityTypeBuilder<SalidaDetalle> b)
    {
        b.ToTable("salida_detalle");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SalidaId).HasColumnName("salida_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)");
        b.Property(x => x.CostoUnitario).HasColumnName("costo_unitario").HasColumnType("numeric(12,2)");
    }
}
'@

W 'Modules\Almacen\Almacen.Infrastructure\Persistence\SolicitudRepository.cs' @'
using Almacen.Domain.Solicitudes;
using Almacen.Application.Solicitudes;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Persistence;

internal sealed class SolicitudRepository : ISolicitudRepository
{
    private readonly AppDbContext _db;
    public SolicitudRepository(AppDbContext db) => _db = db;

    public Task<Solicitud?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<Solicitud>()
              .Include(s => s.Detalles)
              .Include(s => s.Historial)
              .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AgregarAsync(Solicitud s, CancellationToken ct)
        => await _db.Set<Solicitud>().AddAsync(s, ct);
}
'@

W 'Modules\Almacen\Almacen.Infrastructure\Persistence\SalidaRepository.cs' @'
using Almacen.Domain.Salidas;
using Almacen.Application.Salidas;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Persistence;

internal sealed class SalidaRepository : ISalidaRepository
{
    private readonly AppDbContext _db;
    public SalidaRepository(AppDbContext db) => _db = db;

    public Task<Salida?> ObtenerConDetallesAsync(int id, CancellationToken ct)
        => _db.Set<Salida>()
              .Include(s => s.Detalles)
              .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AgregarAsync(Salida s, CancellationToken ct)
        => await _db.Set<Salida>().AddAsync(s, ct);
}
'@

W 'Modules\Almacen\Almacen.Infrastructure\DependencyInjection.cs' @'
using Almacen.Application.Salidas;
using Almacen.Application.Solicitudes;
using Almacen.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Almacen.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAlmacenModule(this IServiceCollection services)
    {
        services.AddScoped<ISolicitudRepository, SolicitudRepository>();
        services.AddScoped<ISalidaRepository, SalidaRepository>();
        services.AddScoped<CrearSolicitudUseCase>();
        services.AddScoped<TransicionarSolicitudUseCase>();
        services.AddScoped<ListarSolicitudesUseCase>();
        services.AddScoped<RegistrarSalidaUseCase>();
        services.AddScoped<AnularSalidaUseCase>();
        return services;
    }
}
'@

W 'Modules\Almacen\Almacen.Api\AlmacenEndpoints.cs' @'
using Almacen.Application.Salidas;
using Almacen.Application.Solicitudes;
using Almacen.Domain.Solicitudes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Almacen.Api;

public static class AlmacenEndpoints
{
    public static IEndpointRouteBuilder MapAlmacenEndpoints(this IEndpointRouteBuilder app)
    {
        var sol = app.MapGroup("/api/v1/solicitudes").RequireAuthorization();
        var sal = app.MapGroup("/api/v1/salidas").RequireAuthorization();

        // Solicitudes
        sol.MapGet("/", async (int page, int pageSize, string? estado,
            ListarSolicitudesUseCase uc, CancellationToken ct) =>
        {
            EstadoSolicitud? e = Enum.TryParse<EstadoSolicitud>(estado, true, out var v) ? v : null;
            var r = await uc.ExecuteAsync(new ListarSolicitudesQuery(page < 1 ? 1 : page, pageSize < 1 ? 20 : pageSize, e), ct);
            return r.IsSuccess ? Results.Ok(r.Value) : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sol.MapPost("/", async (CrearSolicitudCommand cmd, CrearSolicitudUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sol.MapPost("/{id:int}/transicion", async (
            int id, TransicionarSolicitudRequest req,
            TransicionarSolicitudUseCase uc,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            CancellationToken ct) =>
        {
            int userId = int.TryParse(
                ctx.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var cmd = new TransicionarSolicitudCommand(id, req.Accion, userId);
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        // Salidas
        sal.MapPost("/", async (RegistrarSalidaCommand cmd, RegistrarSalidaUseCase uc, CancellationToken ct) =>
        {
            var r = await uc.ExecuteAsync(cmd, ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        sal.MapDelete("/{id:int}", async (int id,
            Microsoft.AspNetCore.Http.IHttpContextAccessor ctx,
            AnularSalidaUseCase uc, CancellationToken ct) =>
        {
            int userId = int.TryParse(
                ctx.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
            var r = await uc.ExecuteAsync(new AnularSalidaCommand(id, userId), ct);
            return r.IsSuccess ? Results.Ok() : Results.Problem(r.Error.Description, statusCode: 422);
        });

        return app;
    }
}

internal sealed record TransicionarSolicitudRequest(AccionSolicitud Accion);
'@

Write-Host "Almacen files done"
