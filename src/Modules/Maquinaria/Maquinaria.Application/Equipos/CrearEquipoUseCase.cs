using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public sealed record CrearEquipoCommand(
    string? Codigo, string Nombre, string? Clase, string? Tipo,
    string MedidaControl, decimal LecturaActual,
    decimal IntervaloMantenimiento, decimal? ConsumoCombustibleRef);

public sealed class CrearEquipoUseCase : ICommandUseCase<CrearEquipoCommand>
{
    private readonly IEquipoRepository _repo;
    private readonly IIdGenerator _idGen;
    private readonly IUnitOfWork _uow;

    public CrearEquipoUseCase(IEquipoRepository repo, IIdGenerator idGen, IUnitOfWork uow)
    { _repo = repo; _idGen = idGen; _uow = uow; }

    public async Task<Result> ExecuteAsync(CrearEquipoCommand cmd, CancellationToken ct = default)
    {
        var e = Equipo.Crear(cmd.Codigo, cmd.Nombre, cmd.Clase, cmd.Tipo,
            cmd.MedidaControl, cmd.LecturaActual, cmd.IntervaloMantenimiento, cmd.ConsumoCombustibleRef);
        var id = await _idGen.NextIntAsync("equipo", "id", ct);
        e.SetId(id);
        await _repo.AgregarAsync(e, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
