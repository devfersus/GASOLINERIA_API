using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Maquinaria.Domain.Entities;

namespace Maquinaria.Application.Equipos;

public sealed record EquipoDto(
    int Id, string Codigo, string Nombre, string? Clase, string? Tipo,
    string MedidaControl, decimal LecturaActual, decimal IntervaloMantenimiento,
    bool Activo, decimal? ConsumoCombustibleRef,
    decimal? ProximoMantenimiento, string EstadoMantenimiento);

public sealed record ListarEquiposQuery(
    int Page = 1, int PageSize = 20, string? Search = null);

public sealed class ListarEquiposUseCase : IUseCase<ListarEquiposQuery, PagedResult<EquipoDto>>
{
    private readonly IEquipoRepository _repo;
    public ListarEquiposUseCase(IEquipoRepository repo) => _repo = repo;

    public async Task<Result<PagedResult<EquipoDto>>> ExecuteAsync(
        ListarEquiposQuery q, CancellationToken ct = default)
    {
        var equipos = await _repo.ListarActivosAsync(ct);

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(q.Search))
            equipos = equipos.Where(e =>
                e.Nombre.Contains(q.Search, StringComparison.OrdinalIgnoreCase) ||
                e.Codigo.Contains(q.Search, StringComparison.OrdinalIgnoreCase))
                .ToList();

        var ultimas = await _repo.ObtenerUltimasLecturasMantenimientoAsync(ct);
        var total = equipos.Count;
        var items = equipos
            .OrderBy(e => e.Nombre)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(e =>
            {
                var (proximo, estado) = Programar(e, ultimas);
                return new EquipoDto(
                    e.Id, e.Codigo, e.Nombre, e.Clase, e.Tipo,
                    e.MedidaControl.Trim(), e.LecturaActual, e.IntervaloMantenimiento,
                    e.Activo, e.ConsumoCombustibleRef, proximo, estado);
            }).ToList();

        return Result.Ok(new PagedResult<EquipoDto>(items, total, q.Page, q.PageSize));
    }

    /// <summary>El proximo mantenimiento toca en: lectura del ultimo + intervalo.</summary>
    private static (decimal? Proximo, string Estado) Programar(
        Maquinaria.Domain.Entities.Equipo e, IReadOnlyDictionary<int, decimal> ultimas)
    {
        if (e.IntervaloMantenimiento <= 0) return (null, "SIN_PROGRAMA");
        if (!ultimas.TryGetValue(e.Id, out var ultima)) return (null, "SIN_REGISTRO");
        var proximo = ultima + e.IntervaloMantenimiento;
        var falta = proximo - e.LecturaActual;
        if (falta <= 0) return (proximo, "VENCIDO");
        // Se avisa cuando queda el 10% del intervalo
        return (proximo, falta <= e.IntervaloMantenimiento * 0.1m ? "PROXIMO" : "OK");
    }
}
