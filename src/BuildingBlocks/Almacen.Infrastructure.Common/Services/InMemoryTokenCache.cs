using Almacen.Application.Abstractions;
using System.Collections.Concurrent;

namespace Almacen.Infrastructure.Common.Services;

/// <summary>
/// Implementación en memoria de ITokenCache.
/// Válida para desarrollo local sin Redis.
/// En producción, reemplazar con RedisTokenCache implementando la misma interfaz.
/// </summary>
public sealed class InMemoryTokenCache : ITokenCache
{
    private readonly ConcurrentDictionary<string, (int UsuarioId, DateTimeOffset Expira)> _store = new();

    public Task GuardarSesionAsync(int usuarioId, string token, TimeSpan expiracion, CancellationToken ct = default)
    {
        var expira = DateTimeOffset.UtcNow.Add(expiracion);
        _store[token] = (usuarioId, expira);
        return Task.CompletedTask;
    }

    public Task<bool> VerificarTokenActivoAsync(string token, CancellationToken ct = default)
    {
        if (_store.TryGetValue(token, out var entry))
            return Task.FromResult(entry.Expira > DateTimeOffset.UtcNow);
        return Task.FromResult(false);
    }

    public Task InvalidarSesionAsync(string token, CancellationToken ct = default)
    {
        _store.TryRemove(token, out _);
        return Task.CompletedTask;
    }
}
