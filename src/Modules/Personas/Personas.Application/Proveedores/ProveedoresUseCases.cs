using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Personas.Domain.Entities;

namespace Personas.Application.Proveedores;

// ── Repository ────────────────────────────────────────────────────────────────
public interface IProveedorRepository
{
    Task<Proveedor?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Proveedor>> ListarAsync(CancellationToken ct);
    Task AgregarAsync(Proveedor p, CancellationToken ct);
}

// ── Listar ────────────────────────────────────────────────────────────────────
public sealed record ProveedorDto(int Id, int PersonaId, string Nombre, string? Ruc,
    string? Correo, string? Telefono, bool Activo);

public sealed record ListarProveedoresQuery(string? Search = null);

public sealed class ListarProveedoresUseCase : IUseCase<ListarProveedoresQuery, IReadOnlyList<ProveedorDto>>
{
    private readonly IProveedorRepository _repo;
    private readonly IPersonaQueryService _personas;
    public ListarProveedoresUseCase(IProveedorRepository repo, IPersonaQueryService personas)
    { _repo = repo; _personas = personas; }

    public async Task<Result<IReadOnlyList<ProveedorDto>>> ExecuteAsync(
        ListarProveedoresQuery q, CancellationToken ct = default)
    {
        var proveedores = await _repo.ListarAsync(ct);
        var dtos = new List<ProveedorDto>();
        foreach (var prov in proveedores)
        {
            var info = await _personas.ObtenerAsync(prov.PersonaId, ct);
            dtos.Add(new ProveedorDto(prov.Id, prov.PersonaId,
                info?.Nombre ?? "", info?.Ruc, info?.Correo, info?.Telefono, prov.Activo));
        }
        if (!string.IsNullOrWhiteSpace(q.Search))
            dtos = dtos.Where(d => d.Nombre.Contains(q.Search, StringComparison.OrdinalIgnoreCase)).ToList();
        return Result<IReadOnlyList<ProveedorDto>>.Ok(dtos);
    }
}

// ── Crear ─────────────────────────────────────────────────────────────────────
public sealed record CrearProveedorCommand(string Nombre, string? Ruc, string? Correo, string? Telefono);
public sealed record CrearProveedorResponse(int Id);

public sealed class CrearProveedorUseCase : IUseCase<CrearProveedorCommand, CrearProveedorResponse>
{
    private readonly IProveedorRepository _repo;
    private readonly IPersonaRepository _personas;
    private readonly IIdGenerator _ids;
    private readonly IUnitOfWork _uow;
    public CrearProveedorUseCase(IProveedorRepository repo, IPersonaRepository personas,
        IIdGenerator ids, IUnitOfWork uow)
    { _repo = repo; _personas = personas; _ids = ids; _uow = uow; }

    public async Task<Result<CrearProveedorResponse>> ExecuteAsync(
        CrearProveedorCommand cmd, CancellationToken ct = default)
    {
        var ruc = cmd.Ruc?.Trim();
        if (!string.IsNullOrEmpty(ruc))
        {
            var error = await RucProveedor.ValidarAsync(_personas, ruc, null, ct);
            if (error is not null) return Result<CrearProveedorResponse>.Fail(error);
        }

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var personaId = await _ids.NextIntAsync("persona", "id", ct);
            var persona = Persona.Crear(personaId, 2, cmd.Nombre, cmd.Correo, cmd.Telefono);
            await _personas.AgregarAsync(persona, ct);
            if (!string.IsNullOrEmpty(ruc))
                await _personas.AgregarDocumentoAsync(PersonaDocumento.CrearRuc(personaId, ruc), ct);

            var provId = await _ids.NextIntAsync("proveedor", "id_interno", ct);
            var proveedor = Proveedor.Crear(provId, personaId);
            await _repo.AgregarAsync(proveedor, ct);

            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return Result<CrearProveedorResponse>.Ok(new CrearProveedorResponse(provId));
        }
        catch { await _uow.RollbackTransactionAsync(ct); throw; }
    }
}

// ── Actualizar ───────────────────────────────────────────────────────────────
public sealed record ActualizarProveedorCommand(int Id, string Nombre, string? Ruc, string? Correo, string? Telefono, bool? Activo);

public sealed class ActualizarProveedorUseCase : ICommandUseCase<ActualizarProveedorCommand>
{
    private readonly IProveedorRepository _repo;
    private readonly IPersonaRepository _personas;
    private readonly IUnitOfWork _uow;
    public ActualizarProveedorUseCase(IProveedorRepository repo, IPersonaRepository personas, IUnitOfWork uow)
    { _repo = repo; _personas = personas; _uow = uow; }

    public async Task<Result> ExecuteAsync(
        ActualizarProveedorCommand cmd, CancellationToken ct = default)
    {
        var proveedor = await _repo.ObtenerPorIdAsync(cmd.Id, ct);
        if (proveedor is null)
            return Result.Fail(new Error("Personas.ProveedorNoEncontrado", "Proveedor no encontrado."));

        var persona = await _personas.ObtenerPorIdAsync(proveedor.PersonaId, ct);
        if (persona is null)
            return Result.Fail(new Error("Personas.PersonaNoEncontrada", "Persona asociada no encontrada."));

        // null = no cambiar el RUC; vacio = quitarlo
        if (cmd.Ruc is not null)
        {
            var ruc = cmd.Ruc.Trim();
            var documento = await _personas.ObtenerRucAsync(persona.Id, ct);
            if (ruc.Length == 0)
            {
                if (documento is not null) _personas.QuitarDocumento(documento);
            }
            else if (documento?.Numero != ruc)
            {
                var error = await RucProveedor.ValidarAsync(_personas, ruc, persona.Id, ct);
                if (error is not null) return Result.Fail(error);

                if (documento is null)
                    await _personas.AgregarDocumentoAsync(PersonaDocumento.CrearRuc(persona.Id, ruc), ct);
                else
                    documento.CambiarNumero(ruc);
            }
        }

        persona.Actualizar(cmd.Nombre, cmd.Correo, cmd.Telefono);
        proveedor.Actualizar(cmd.Activo ?? true);

        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}

// ── Ports ─────────────────────────────────────────────────────────────────────
public interface IPersonaRepository
{
    Task<Persona?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task AgregarAsync(Persona p, CancellationToken ct);
    Task<PersonaDocumento?> ObtenerRucAsync(int personaId, CancellationToken ct);
    Task<string?> ObtenerNombrePorRucAsync(string ruc, int? exceptoPersonaId, CancellationToken ct);
    Task AgregarDocumentoAsync(PersonaDocumento d, CancellationToken ct);
    void QuitarDocumento(PersonaDocumento d);
}

internal static class RucProveedor
{
    public static async Task<Error?> ValidarAsync(
        IPersonaRepository personas, string ruc, int? personaId, CancellationToken ct)
    {
        if (!PersonaDocumento.EsRucValido(ruc))
            return new Error("Personas.RucInvalido", "El RUC debe tener 11 digitos.");
        var duenio = await personas.ObtenerNombrePorRucAsync(ruc, personaId, ct);
        return duenio is null
            ? null
            : new Error("Personas.RucDuplicado", $"El RUC {ruc} ya esta registrado a nombre de {duenio}.");
    }
}

public sealed record PersonaInfoDto(string Nombre, string? Ruc, string? Correo, string? Telefono);

public interface IPersonaQueryService
{
    Task<PersonaInfoDto?> ObtenerAsync(int personaId, CancellationToken ct);
}
