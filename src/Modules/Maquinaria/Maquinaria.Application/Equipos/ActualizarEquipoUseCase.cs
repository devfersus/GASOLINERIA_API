using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public sealed record ActualizarEquipoCommand(
    int Id, string Nombre, string? Clase, string? Tipo,
    string MedidaControl, decimal IntervaloMantenimiento,
    decimal? ConsumoCombustibleRef, bool Activo, decimal? LecturaActual = null);

public sealed class ActualizarEquipoUseCase : ICommandUseCase<ActualizarEquipoCommand>
{
    private readonly IEquipoRepository _repo;
    private readonly IUnitOfWork _uow;
    public ActualizarEquipoUseCase(IEquipoRepository repo, IUnitOfWork uow)
    { _repo = repo; _uow = uow; }

    public async Task<Result> ExecuteAsync(ActualizarEquipoCommand cmd, CancellationToken ct = default)
    {
        var equipo = await _repo.ObtenerAsync(cmd.Id, ct);
        if (equipo is null) return Result.Fail(new Error("Maquinaria.EquipoNoEncontrado", "Equipo no encontrado."));
        equipo.Actualizar(cmd.Nombre, cmd.Clase, cmd.Tipo,
            cmd.MedidaControl, cmd.IntervaloMantenimiento, cmd.ConsumoCombustibleRef, cmd.Activo);
        if (cmd.LecturaActual is < 0)
            return Result.Fail(new Error("Maquinaria.LecturaInvalida", "La lectura actual no puede ser negativa."));
        if (cmd.LecturaActual is { } lectura) equipo.ActualizarLectura(lectura);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
