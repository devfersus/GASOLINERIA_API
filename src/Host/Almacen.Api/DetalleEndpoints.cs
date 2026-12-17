using Almacen.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Almacen.Api;

/// <summary>
/// Consultas de solo lectura por id. Devuelven nombres en lugar de identificadores,
/// para que la pantalla pueda mostrar el detalle completo de cada registro.
/// </summary>
public static class DetalleEndpoints
{
    public static IEndpointRouteBuilder MapDetalleEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api/v1").WithTags("Detalle").RequireAuthorization();

        // ── Documentos con lineas ─────────────────────────────────────────────
        api.MapGet("/salidas/{id:int}", async (int id, AppDbContext db, CancellationToken ct) =>
        {
            var d = await UnoAsync<DocumentoRow>(db, @"
                SELECT s.id, s.fecha, CASE WHEN s.anulada THEN 'ANULADA' ELSE 'ACTIVA' END AS estado,
                       t.nombre AS trabajador, c.nombre AS carpeta, NULL::text AS proveedor, NULL::text AS equipo,
                       s.comentario AS observacion, COALESCE(NULLIF(u.nombre, ''), u.alias) AS registrado_por,
                       NULL::text AS comprobante, NULL::numeric AS importe, NULL::int AS requerimiento_id,
                       NULL::numeric AS lectura, NULL::text AS medida, NULL::text AS tipo
                FROM salida s
                LEFT JOIN trabajador t ON t.id = s.trabajador_id
                LEFT JOIN carpeta c ON c.id = s.carpeta_id
                LEFT JOIN usuario u ON u.id = s.usuario_id
                WHERE s.id = {0}", id, ct);
            if (d is null) return NoExiste("La salida");
            return Documento(d, await LineasAsync(db, @"
                SELECT p.codigo, p.nombre AS producto, um.nombre AS unidad, x.cantidad,
                       NULL::numeric AS costo_unitario, NULL::numeric AS pendiente, NULL::text AS nota
                FROM salida_detalle x
                JOIN producto p ON p.id = x.producto_id
                LEFT JOIN unidad_medida um ON um.id = p.unidad_medida_id
                WHERE x.salida_id = {0} ORDER BY p.nombre", id, ct));
        });

        api.MapGet("/compras/{id:int}", async (int id, AppDbContext db, CancellationToken ct) =>
        {
            var d = await UnoAsync<DocumentoRow>(db, @"
                SELECT c.id_interno AS id, c.fecha::timestamp AS fecha,
                       CASE WHEN c.anulada THEN 'ANULADA' ELSE 'ACTIVA' END AS estado,
                       NULL::text AS trabajador, NULL::text AS carpeta, pe.nombre_razon_social AS proveedor, NULL::text AS equipo,
                       c.comentario AS observacion, NULL::text AS registrado_por,
                       c.nro_comprobante AS comprobante, c.importe, c.requerimiento_id,
                       NULL::numeric AS lectura, NULL::text AS medida, NULL::text AS tipo
                FROM compra c
                LEFT JOIN proveedor pv ON pv.id_interno = c.proveedor_id
                LEFT JOIN persona pe ON pe.id = pv.persona_id
                WHERE c.id_interno = {0}", id, ct);
            if (d is null) return NoExiste("La compra");
            return Documento(d, await LineasAsync(db, @"
                SELECT p.codigo, p.nombre AS producto, um.nombre AS unidad, m.cantidad,
                       m.costo_unitario, NULL::numeric AS pendiente, NULL::text AS nota
                FROM movimiento_stock m
                JOIN producto p ON p.id = m.producto_id
                LEFT JOIN unidad_medida um ON um.id = p.unidad_medida_id
                WHERE m.compra_id = {0} AND m.tipo = 'COMPRA' ORDER BY p.nombre", id, ct));
        });

        api.MapGet("/requerimientos/{id:int}", async (int id, AppDbContext db, CancellationToken ct) =>
        {
            var d = await UnoAsync<DocumentoRow>(db, @"
                SELECT r.id_interno AS id, r.fecha_registro::timestamp AS fecha,
                       CASE WHEN r.anulado THEN 'ANULADO' WHEN r.aprobado THEN 'APROBADO' ELSE 'PENDIENTE' END AS estado,
                       NULL::text AS trabajador, NULL::text AS carpeta, NULL::text AS proveedor, NULL::text AS equipo,
                       r.motivo AS observacion, COALESCE(NULLIF(u.nombre, ''), u.alias) AS registrado_por,
                       NULL::text AS comprobante, NULL::numeric AS importe, NULL::int AS requerimiento_id,
                       NULL::numeric AS lectura, NULL::text AS medida, NULL::text AS tipo
                FROM requerimiento_compra r
                LEFT JOIN usuario u ON u.id = r.usuario_solicita_id
                WHERE r.id_interno = {0}", id, ct);
            if (d is null) return NoExiste("El requerimiento");
            return Documento(d, await LineasAsync(db, @"
                SELECT p.codigo, COALESCE(p.nombre, x.descripcion) AS producto, um.nombre AS unidad,
                       x.cantidad_solicitada AS cantidad, NULL::numeric AS costo_unitario,
                       x.cantidad_no_ingresada AS pendiente, x.descripcion AS nota
                FROM requerimiento_compra_detalle x
                LEFT JOIN producto p ON p.id = x.producto_id
                LEFT JOIN unidad_medida um ON um.id = p.unidad_medida_id
                WHERE x.requerimiento_id = {0} ORDER BY x.id", id, ct));
        });

        api.MapGet("/mantenimientos/{id:int}", async (int id, AppDbContext db, CancellationToken ct) =>
        {
            var d = await UnoAsync<DocumentoRow>(db, @"
                SELECT m.id, m.fecha::timestamp AS fecha, NULL::text AS estado,
                       NULL::text AS trabajador, NULL::text AS carpeta, NULL::text AS proveedor, e.nombre AS equipo,
                       m.observacion, COALESCE(NULLIF(u.nombre, ''), u.alias) AS registrado_por,
                       NULL::text AS comprobante, NULL::numeric AS importe, NULL::int AS requerimiento_id,
                       m.lectura, TRIM(e.medida) AS medida, m.tipo
                FROM mantenimiento m
                LEFT JOIN equipo e ON e.id = m.equipo_id
                LEFT JOIN usuario u ON u.id = m.usuario_id
                WHERE m.id = {0}", id, ct);
            if (d is null) return NoExiste("El mantenimiento");
            return Documento(d, await LineasAsync(db, @"
                SELECT p.codigo, p.nombre AS producto, um.nombre AS unidad, x.cantidad,
                       NULL::numeric AS costo_unitario, NULL::numeric AS pendiente, NULL::text AS nota
                FROM mantenimiento_repuesto x
                JOIN producto p ON p.id = x.producto_id
                LEFT JOIN unidad_medida um ON um.id = p.unidad_medida_id
                WHERE x.mantenimiento_id = {0} ORDER BY p.nombre", id, ct));
        });

        // ── Fichas simples ────────────────────────────────────────────────────
        api.MapGet("/categorias/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<CategoriaFicha>(db, "La categoria", @"
                SELECT c.id, c.nombre, c.icono,
                       (SELECT COUNT(*)::int FROM producto p WHERE p.categoria_id = c.id AND p.activo) AS total_productos
                FROM categoria_producto c WHERE c.id = {0}", id, ct));

        api.MapGet("/personas/trabajadores/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<TrabajadorFicha>(db, "El trabajador", @"
                SELECT t.id, t.nombre, t.dni, t.cargo, t.telefono, t.usuario_id, t.carpeta_id, c.nombre AS carpeta_nombre, t.activo
                FROM trabajador t LEFT JOIN carpeta c ON c.id = t.carpeta_id WHERE t.id = {0}", id, ct));

        api.MapGet("/personas/carpetas/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<CarpetaFicha>(db, "La carpeta",
                "SELECT id, nombre, responsable_id, cliente_id, activo FROM carpeta WHERE id = {0}", id, ct));

        api.MapGet("/personas/proveedores/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<ProveedorFicha>(db, "El proveedor", @"
                SELECT pv.id_interno AS id, p.nombre_razon_social AS nombre,
                       (SELECT d.numero FROM persona_documento d
                        WHERE d.persona_id = p.id AND d.tipo_documento = '6' LIMIT 1) AS ruc,
                       p.correo, p.telefono, pv.activo
                FROM proveedor pv JOIN persona p ON p.id = pv.persona_id WHERE pv.id_interno = {0}", id, ct));

        api.MapGet("/equipos/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<EquipoFicha>(db, "El equipo", @"
                SELECT id, nombre, clase, tipo, TRIM(medida) AS medida_control, lectura_actual,
                       intervalo_mantenimiento, consumo_ref_gal_h AS consumo_combustible_ref, activo
                FROM equipo WHERE id = {0}", id, ct));

        api.MapGet("/seguridad/usuarios/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<UsuarioFicha>(db, "El usuario", @"
                SELECT u.id, u.alias, u.nombre, u.perfil_id, p.nombre AS perfil_nombre, u.activo
                FROM usuario u LEFT JOIN perfil p ON p.id = u.perfil_id WHERE u.id = {0}", id, ct));

        api.MapGet("/seguridad/perfiles/{id:int}", (int id, AppDbContext db, CancellationToken ct) =>
            FichaAsync<PerfilFicha>(db, "El perfil", @"
                SELECT p.id, p.nombre,
                       (SELECT COUNT(*)::int FROM usuario u WHERE u.perfil_id = p.id) AS total_usuarios
                FROM perfil p WHERE p.id = {0}", id, ct));

        return app;
    }

    private static async Task<T?> UnoAsync<T>(AppDbContext db, string sql, int id, CancellationToken ct) where T : class
        => (await db.Database.SqlQueryRaw<T>(sql, id).ToListAsync(ct)).FirstOrDefault();

    private static async Task<IReadOnlyList<LineaRow>> LineasAsync(AppDbContext db, string sql, int id, CancellationToken ct)
        => await db.Database.SqlQueryRaw<LineaRow>(sql, id).ToListAsync(ct);

    private static async Task<IResult> FichaAsync<T>(AppDbContext db, string que, string sql, int id, CancellationToken ct) where T : class
        => await UnoAsync<T>(db, sql, id, ct) is { } ficha ? Results.Ok(ficha) : NoExiste(que);

    private static IResult NoExiste(string que) => Results.Problem($"{que} no existe.", statusCode: 404);

    private static IResult Documento(DocumentoRow d, IReadOnlyList<LineaRow> detalles) => Results.Ok(new
    {
        d.Id, d.Fecha, d.Estado, d.Trabajador, d.Carpeta, d.Proveedor, d.Equipo, d.Observacion, d.RegistradoPor,
        d.Comprobante, d.Importe, d.RequerimientoId, d.Lectura, d.Medida, d.Tipo, Detalles = detalles
    });
}

internal sealed class DocumentoRow
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string? Estado { get; set; }
    public string? Trabajador { get; set; }
    public string? Carpeta { get; set; }
    public string? Proveedor { get; set; }
    public string? Equipo { get; set; }
    public string? Observacion { get; set; }
    public string? RegistradoPor { get; set; }
    public string? Comprobante { get; set; }
    public decimal? Importe { get; set; }
    public int? RequerimientoId { get; set; }
    public decimal? Lectura { get; set; }
    public string? Medida { get; set; }
    public string? Tipo { get; set; }
}

internal sealed class LineaRow
{
    public string? Codigo { get; set; }
    public string? Producto { get; set; }
    public string? Unidad { get; set; }
    public decimal Cantidad { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? Pendiente { get; set; }
    public string? Nota { get; set; }
}

internal sealed class CategoriaFicha { public int Id { get; set; } public string Nombre { get; set; } = ""; public string? Icono { get; set; } public int TotalProductos { get; set; } }
internal sealed class TrabajadorFicha { public int Id { get; set; } public string Nombre { get; set; } = ""; public string? Dni { get; set; } public string? Cargo { get; set; } public string? Telefono { get; set; } public int? UsuarioId { get; set; } public int? CarpetaId { get; set; } public string? CarpetaNombre { get; set; } public bool Activo { get; set; } }
internal sealed class CarpetaFicha { public int Id { get; set; } public string Nombre { get; set; } = ""; public int? ResponsableId { get; set; } public int? ClienteId { get; set; } public bool Activo { get; set; } }
internal sealed class ProveedorFicha { public int Id { get; set; } public string Nombre { get; set; } = ""; public string? Ruc { get; set; } public string? Correo { get; set; } public string? Telefono { get; set; } public bool Activo { get; set; } }
internal sealed class EquipoFicha { public int Id { get; set; } public string Nombre { get; set; } = ""; public string? Clase { get; set; } public string? Tipo { get; set; } public string? MedidaControl { get; set; } public decimal? LecturaActual { get; set; } public decimal? IntervaloMantenimiento { get; set; } public decimal? ConsumoCombustibleRef { get; set; } public bool Activo { get; set; } }
internal sealed class UsuarioFicha { public int Id { get; set; } public string Alias { get; set; } = ""; public string? Nombre { get; set; } public int PerfilId { get; set; } public string? PerfilNombre { get; set; } public bool Activo { get; set; } }
internal sealed class PerfilFicha { public int Id { get; set; } public string Nombre { get; set; } = ""; public int TotalUsuarios { get; set; } }
