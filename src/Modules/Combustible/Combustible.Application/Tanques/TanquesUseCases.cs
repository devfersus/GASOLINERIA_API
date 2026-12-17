using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Combustible.Domain.Entities;

namespace Combustible.Application.Tanques;

internal static class TanqueErrors
{
    public static readonly Error NoEncontrado = new("Combustible.TanqueNoEncontrado", "El tanque no existe.");
    public static readonly Error NombreInvalido = new("Combustible.TanqueNombre", "Escribe el nombre del tanque (máximo 80 letras).");
    public static readonly Error CapacidadInvalida = new("Combustible.TanqueCapacidad", "La capacidad debe ser mayor a cero.");
    public static readonly Error CapacidadExcesiva = new("Combustible.TanqueCapacidad", "La capacidad es demasiado grande.");
    public static readonly Error AlertaInvalida = new("Combustible.TanqueAlerta", "El aviso de nivel bajo debe estar entre 0 y 100 %.");
    public static readonly Error ProductoInvalido = new("Combustible.TanqueProducto", "Elige un producto que exista y esté activo.");
    public static readonly Error NombreRepetido = new("Combustible.TanqueNombreRepetido", "Ya existe un tanque con ese nombre.");
    public static readonly Error ProductoOcupado = new("Combustible.TanqueProductoOcupado",
        "Ese producto ya está en otro tanque. Cada tanque necesita su propio producto, porque el stock se lleva por producto.");
    public static readonly Error ProductoConEntregas = new("Combustible.TanqueProductoConEntregas",
        "No se puede cambiar el producto de un tanque que ya tiene entregas registradas.");
    public static readonly Error ConEntregas = new("Combustible.TanqueConEntregas",
        "No se puede eliminar el tanque porque ya tiene entregas de combustible registradas.");
}

/// <summary>Reglas comunes a crear y actualizar.</summary>
internal static class TanqueReglas
{
    public static async Task<Error?> ValidarAsync(ITanqueRepository repo, int id, string? nombre, int productoId,
        decimal capacidad, decimal alertaPct, bool validarProducto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 80) return TanqueErrors.NombreInvalido;
        if (Math.Round(capacidad, 1) <= 0) return TanqueErrors.CapacidadInvalida;
        if (capacidad >= 999_999_999m) return TanqueErrors.CapacidadExcesiva; // numeric(10,1)
        if (alertaPct is < 0 or > 100) return TanqueErrors.AlertaInvalida;
        if (await repo.ExisteNombreAsync(nombre.Trim(), id, ct)) return TanqueErrors.NombreRepetido;
        if (!validarProducto) return null;
        if (!await repo.ProductoActivoAsync(productoId, ct)) return TanqueErrors.ProductoInvalido;
        if (await repo.ProductoEnOtroTanqueAsync(productoId, id, ct)) return TanqueErrors.ProductoOcupado;
        return null;
    }
}

public sealed record CrearTanqueCommand(string? Nombre, int ProductoId, decimal CapacidadTotal, decimal? AlertaPct);
public sealed record CrearTanqueResponse(int Id);

public sealed class CrearTanqueUseCase : IUseCase<CrearTanqueCommand, CrearTanqueResponse>
{
    private const decimal AlertaPorDefecto = 25m;
    private readonly ITanqueRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;
    public CrearTanqueUseCase(ITanqueRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearTanqueResponse>> ExecuteAsync(CrearTanqueCommand cmd, CancellationToken ct = default)
    {
        var alerta = cmd.AlertaPct ?? AlertaPorDefecto;
        var error = await TanqueReglas.ValidarAsync(_repo, 0, cmd.Nombre, cmd.ProductoId, cmd.CapacidadTotal, alerta, true, ct);
        if (error is not null) return Result<CrearTanqueResponse>.Fail(error);

        var tanque = Tanque.Crear(cmd.Nombre!, cmd.ProductoId, cmd.CapacidadTotal, alerta);
        var id = await _ids.NextIntAsync("tanque", "id", ct);
        tanque.SetId(id);
        await _repo.AgregarAsync(tanque, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<CrearTanqueResponse>.Ok(new CrearTanqueResponse(id));
    }
}

public sealed record ActualizarTanqueCommand(int Id, string? Nombre, int ProductoId, decimal CapacidadTotal, decimal? AlertaPct);

public sealed class ActualizarTanqueUseCase : ICommandUseCase<ActualizarTanqueCommand>
{
    private readonly ITanqueRepository _repo;
    private readonly IUnitOfWork _uow;
    public ActualizarTanqueUseCase(ITanqueRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(ActualizarTanqueCommand cmd, CancellationToken ct = default)
    {
        var tanque = await _repo.ObtenerAsync(cmd.Id, ct);
        if (tanque is null) return Result.Fail(TanqueErrors.NoEncontrado);

        var cambiaProducto = cmd.ProductoId != tanque.ProductoId;
        var alerta = cmd.AlertaPct ?? tanque.AlertaPct;
        var error = await TanqueReglas.ValidarAsync(_repo, cmd.Id, cmd.Nombre, cmd.ProductoId, cmd.CapacidadTotal, alerta, cambiaProducto, ct);
        if (error is not null) return Result.Fail(error);
        if (cambiaProducto && await _repo.TieneEntregasAsync(cmd.Id, ct)) return Result.Fail(TanqueErrors.ProductoConEntregas);

        tanque.Actualizar(cmd.Nombre!, cmd.ProductoId, cmd.CapacidadTotal, alerta);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}

public sealed record EliminarTanqueCommand(int Id);

public sealed class EliminarTanqueUseCase : ICommandUseCase<EliminarTanqueCommand>
{
    private readonly ITanqueRepository _repo;
    public EliminarTanqueUseCase(ITanqueRepository repo) => _repo = repo;

    public async Task<Result> ExecuteAsync(EliminarTanqueCommand cmd, CancellationToken ct = default)
    {
        if (await _repo.ObtenerAsync(cmd.Id, ct) is null) return Result.Fail(TanqueErrors.NoEncontrado);
        if (await _repo.TieneEntregasAsync(cmd.Id, ct)) return Result.Fail(TanqueErrors.ConEntregas);
        return await _repo.EliminarAsync(cmd.Id, ct) ? Result.Ok() : Result.Fail(TanqueErrors.ConEntregas);
    }
}
