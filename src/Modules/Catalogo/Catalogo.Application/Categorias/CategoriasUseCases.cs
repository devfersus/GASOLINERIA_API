using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Categorias;

// ── Repository ────────────────────────────────────────────────────────────────
public interface ICategoriaRepository
{
    Task<Categoria?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Categoria c, CancellationToken ct);
    Task<IReadOnlyDictionary<int, int>> ContarProductosAsync(CancellationToken ct);
}

// ── Listar ────────────────────────────────────────────────────────────────────
public sealed record CategoriaDto(int Id, string Nombre, string? Icono, int? AmbienteId, int? PadreId, int TotalProductos);
public sealed record ListarCategoriasQuery(string? Search = null);

public sealed class ListarCategoriasUseCase : IUseCase<ListarCategoriasQuery, IReadOnlyList<CategoriaDto>>
{
    private readonly ICategoriaRepository _repo;
    public ListarCategoriasUseCase(ICategoriaRepository repo) => _repo = repo;

    public async Task<Result<IReadOnlyList<CategoriaDto>>> ExecuteAsync(
        ListarCategoriasQuery q, CancellationToken ct = default)
    {
        var list = await _repo.ListarAsync(ct);
        var totales = await _repo.ContarProductosAsync(ct);
        IEnumerable<Categoria> filtered = list;
        if (!string.IsNullOrWhiteSpace(q.Search))
            filtered = filtered.Where(c => c.Nombre.Contains(q.Search, StringComparison.OrdinalIgnoreCase));
        return Result<IReadOnlyList<CategoriaDto>>.Ok(
            filtered.Select(c => new CategoriaDto(c.Id, c.Nombre, c.Icono, c.AmbienteId, c.PadreId, totales.GetValueOrDefault(c.Id)))
                .ToList());
    }
}

// ── Crear ─────────────────────────────────────────────────────────────────────
public sealed record CrearCategoriaCommand(string Nombre, string? Icono, int? AmbienteId, int? PadreId);
public sealed record CrearCategoriaResponse(int Id);

public sealed class CrearCategoriaUseCase : IUseCase<CrearCategoriaCommand, CrearCategoriaResponse>
{
    private readonly ICategoriaRepository _repo;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;
    public CrearCategoriaUseCase(ICategoriaRepository repo, IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _ids = ids; _uow = uow; }

    public async Task<Result<CrearCategoriaResponse>> ExecuteAsync(
        CrearCategoriaCommand cmd, CancellationToken ct = default)
    {
        await _uow.BeginTransactionAsync(ct);
        try
        {
            var id       = await _ids.NextIntAsync("categoria_producto", "id", ct);
            var idInterno = await _ids.NextIntAsync("categoria_producto", "id_interno", ct);
            var cat = Categoria.Crear(id, idInterno, cmd.Nombre, cmd.Icono, cmd.AmbienteId, cmd.PadreId);
            await _repo.AgregarAsync(cat, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearCategoriaResponse>.Ok(new CrearCategoriaResponse(id));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

// ── Actualizar ────────────────────────────────────────────────────────────────
public sealed record ActualizarCategoriaCommand(int Id, string Nombre, string? Icono);

public sealed class ActualizarCategoriaUseCase : ICommandUseCase<ActualizarCategoriaCommand>
{
    private readonly ICategoriaRepository _repo;
    private readonly IUnitOfWork _uow;
    public ActualizarCategoriaUseCase(ICategoriaRepository repo, IUnitOfWork uow)
    { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(ActualizarCategoriaCommand cmd, CancellationToken ct = default)
    {
        var cat = await _repo.ObtenerPorIdAsync(cmd.Id, ct);
        if (cat is null) return Result.Fail(new Error("Catalogo.CategoriaNoEncontrada", "Categoría no encontrada."));
        cat.Actualizar(cmd.Nombre, cmd.Icono);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
