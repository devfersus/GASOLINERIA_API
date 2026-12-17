namespace Seguridad.Application.Ports;

/// <summary>El rol de un usuario depende de su perfil (parametro "perfiles_aprobadores").</summary>
public static class RolesPorPerfil
{
    public const string Aprobador = "Aprobador";
    public const string Almacenero = "Almacenero";

    public static async Task<IReadOnlySet<int>> ObtenerAprobadoresAsync(
        IParametroRepository parametros, CancellationToken ct = default)
    {
        var valor = await parametros.ObtenerValorAsync("perfiles_aprobadores", ct) ?? "";
        return valor.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
            .Where(id => id > 0)
            .ToHashSet();
    }
}
