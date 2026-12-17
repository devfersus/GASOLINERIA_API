namespace Almacen.Application.Abstractions;

public interface ITokenCache
{
    Task GuardarSesionAsync(int usuarioId, string token, TimeSpan expiracion, CancellationToken ct = default);
    Task<bool> VerificarTokenActivoAsync(string token, CancellationToken ct = default);
    Task InvalidarSesionAsync(string token, CancellationToken ct = default);
}
