namespace Almacen.Application.Abstractions;

public interface IIdGenerator
{
    /// <summary>
    /// Genera el siguiente ID para la tabla y columna indicadas.
    /// Usa pg_advisory_xact_lock + MAX(id)+1 dentro de la transacción activa.
    /// Solo se permiten nombres de tabla/columna de la lista blanca interna.
    /// </summary>
    Task<int> NextIntAsync(string tabla, string columna, CancellationToken ct = default);
    Task<long> NextLongAsync(string tabla, string columna, CancellationToken ct = default);
}
