namespace Seguridad.Application.Ports;

public interface IParametroRepository
{
    Task<string?> ObtenerValorAsync(string clave, CancellationToken ct = default);
    Task ActualizarAsync(string clave, string valor, CancellationToken ct = default);
    Task<string?> ObtenerNombrePerfilAsync(int perfilId, CancellationToken ct = default);
}
