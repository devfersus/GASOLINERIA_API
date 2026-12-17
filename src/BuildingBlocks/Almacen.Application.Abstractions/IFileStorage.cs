namespace Almacen.Application.Abstractions;

public interface IFileStorage
{
    Task<string> GuardarAsync(Stream contenido, string nombreArchivo, string carpeta, CancellationToken ct = default);
    Task EliminarAsync(string ruta, CancellationToken ct = default);
}
