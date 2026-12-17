using Almacen.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace Almacen.Infrastructure.Common.Services;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;

    public LocalFileStorage(IConfiguration config)
    {
        _basePath = config["Storage:BasePath"] ?? Path.Combine(AppContext.BaseDirectory, "uploads");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> GuardarAsync(Stream contenido, string nombreArchivo, string carpeta, CancellationToken ct = default)
    {
        var dir = Path.Combine(_basePath, carpeta);
        Directory.CreateDirectory(dir);
        var rutaCompleta = Path.Combine(dir, nombreArchivo);
        await using var fs = File.Create(rutaCompleta);
        await contenido.CopyToAsync(fs, ct);
        return Path.Combine(carpeta, nombreArchivo).Replace('\\', '/');
    }

    public Task EliminarAsync(string ruta, CancellationToken ct = default)
    {
        var rutaCompleta = Path.Combine(_basePath, ruta);
        if (File.Exists(rutaCompleta))
            File.Delete(rutaCompleta);
        return Task.CompletedTask;
    }
}
