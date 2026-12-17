using Seguridad.Application.Ports;
using Almacen.Application.Abstractions;
using Almacen.SharedKernel;
using Seguridad.Domain.Perfiles;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Application.Usuarios.ListarUsuarios;

public sealed record ListarUsuariosQuery(string? Search = null);

public sealed record UsuarioListDto(
    int Id, string Alias, int PerfilId, string? PerfilNombre,
    string? RolFuncional, bool Activo);

public sealed class ListarUsuariosUseCase : IUseCase<ListarUsuariosQuery, IReadOnlyList<UsuarioListDto>>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPerfilRepository _perfiles;
    private readonly IParametroRepository _parametros;

    public ListarUsuariosUseCase(IUsuarioRepository usuarios, IPerfilRepository perfiles, IParametroRepository parametros)
    {
        _usuarios = usuarios;
        _perfiles = perfiles;
        _parametros = parametros;
    }

    public async Task<Result<IReadOnlyList<UsuarioListDto>>> ExecuteAsync(
        ListarUsuariosQuery query, CancellationToken ct = default)
    {
        var usuarios = await _usuarios.ListarAsync(ct);
        var perfiles = await _perfiles.ListarAsync(ct);
        var aprobadores = await RolesPorPerfil.ObtenerAprobadoresAsync(_parametros, ct);
        var perfilMap = perfiles.ToDictionary(p => p.Id, p => p.Nombre);

        var dtos = usuarios.Select(u => new UsuarioListDto(
            u.Id, u.Alias, u.PerfilId,
            perfilMap.TryGetValue(u.PerfilId, out var pn) ? pn : null,
            aprobadores.Contains(u.PerfilId) ? RolesPorPerfil.Aprobador : RolesPorPerfil.Almacenero,
            u.Activo)).ToList();

        if (!string.IsNullOrWhiteSpace(query.Search))
            dtos = dtos.Where(u =>
                u.Alias.Contains(query.Search, StringComparison.OrdinalIgnoreCase))
                .ToList();

        return Result<IReadOnlyList<UsuarioListDto>>.Ok(dtos);
    }
}
