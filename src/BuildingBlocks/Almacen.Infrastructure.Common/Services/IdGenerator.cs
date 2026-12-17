using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Infrastructure.Common.Services;

/// <summary>
/// Genera IDs usando pg_advisory_xact_lock + MAX(id)+1.
/// Debe llamarse dentro de una transacción activa.
/// Los nombres de tabla/columna son validados contra la lista blanca.
/// </summary>
public sealed class IdGenerator : IIdGenerator
{
    private readonly AppDbContext _context;

    // Track last generated IDs per table.column within the same request/scope
    // to avoid duplicate IDs when multiple entities are created before SaveChanges.
    private readonly Dictionary<string, long> _lastGenerated = new(StringComparer.OrdinalIgnoreCase);

    // Lista blanca: solo estas combinaciones tabla.columna son válidas.
    // Nunca se interpola entrada del usuario.
    private static readonly HashSet<string> _whitelist = new(StringComparer.OrdinalIgnoreCase)
    {
        "unidad_medida.id", "ambiente.id",
        "categoria_producto.id", "categoria_producto.id_interno",
        "marca.id",
        "producto.id", "producto.id_interno",
        "tipo_documento_identidad.codigo",
        "persona.id", "cliente.id", "equipo.id", "salida.id",
        "proveedor.id_interno",
        "perfil.id", "perfil.id_interno",
        "usuario.id", "caja.id", "medio_pago.id_interno",
        "parametro.clave",
        "trabajador.id", "carpeta.id",
        "mantenimiento.id",
        "solicitud.id", "solicitud_historial.id",
        "requerimiento_compra.id", "requerimiento_compra.id_interno",
        "requerimiento_compra_detalle.id",
        "compra.id", "compra.id_interno",
        "movimiento_stock.id",
        "tanque.id", "abastecimiento.id",
    };

    public IdGenerator(AppDbContext context) => _context = context;

    public async Task<int> NextIntAsync(string tabla, string columna, CancellationToken ct = default)
    {
        var key = $"{tabla}.{columna}";
        if (!_whitelist.Contains(key))
            throw new InvalidOperationException($"Tabla/columna no permitida en IdGenerator: {key}");

        // Lock advisory para serializar la generación por tabla
        var lockKey = (long)(uint)key.GetHashCode(StringComparison.OrdinalIgnoreCase);
        await _context.Database.ExecuteSqlRawAsync(
            $"SELECT pg_advisory_xact_lock({lockKey})", ct);

        var result = await _context.Database
            .SqlQueryRaw<int?>($"SELECT COALESCE(MAX({columna}),0)+1 AS \"Value\" FROM {tabla}")
            .FirstOrDefaultAsync(ct);

        var fromDb = (long)(result ?? 1);

        // Use the higher of DB value or last in-memory generated value + 1
        if (_lastGenerated.TryGetValue(key, out var last) && last >= fromDb)
            fromDb = last + 1;

        _lastGenerated[key] = fromDb;
        return (int)fromDb;
    }

    public async Task<long> NextLongAsync(string tabla, string columna, CancellationToken ct = default)
    {
        var key = $"{tabla}.{columna}";
        if (!_whitelist.Contains(key))
            throw new InvalidOperationException($"Tabla/columna no permitida en IdGenerator: {key}");

        var lockKey = (long)(uint)key.GetHashCode(StringComparison.OrdinalIgnoreCase);
        await _context.Database.ExecuteSqlRawAsync(
            $"SELECT pg_advisory_xact_lock({lockKey})", ct);

        var result = await _context.Database
            .SqlQueryRaw<long?>($"SELECT COALESCE(MAX({columna}),0)+1 AS \"Value\" FROM {tabla}")
            .FirstOrDefaultAsync(ct);

        var fromDb = result ?? 1L;

        // Use the higher of DB value or last in-memory generated value + 1
        if (_lastGenerated.TryGetValue(key, out var last) && last >= fromDb)
            fromDb = last + 1;

        _lastGenerated[key] = fromDb;
        return fromDb;
    }
}
