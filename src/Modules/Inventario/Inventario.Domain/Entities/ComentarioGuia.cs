namespace Inventario.Domain.Entities;

/// <summary>
/// movimiento_stock no tiene columna para el numero de guia: se guarda dentro de "comentario"
/// con el formato "Guia: {numero}" o "Guia: {numero} | {observacion}".
/// </summary>
public static class ComentarioGuia
{
    private const string Prefijo = "Guia: ";
    private const string Separador = " | ";

    public static string? Componer(string? numeroGuia, string? observacion)
    {
        if (string.IsNullOrWhiteSpace(numeroGuia)) return observacion;
        var guia = Prefijo + numeroGuia.Trim().Replace('|', '/');
        return string.IsNullOrWhiteSpace(observacion) ? guia : guia + Separador + observacion;
    }

    public static (string? NumeroGuia, string? Observacion) Separar(string? comentario)
    {
        if (comentario is null || !comentario.StartsWith(Prefijo, StringComparison.Ordinal))
            return (null, comentario);
        var resto = comentario[Prefijo.Length..];
        var corte = resto.IndexOf(Separador, StringComparison.Ordinal);
        return corte < 0 ? (resto, null) : (resto[..corte], resto[(corte + Separador.Length)..]);
    }
}
