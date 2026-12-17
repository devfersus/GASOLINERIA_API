namespace Seguridad.Infrastructure.Persistence.Entities;

// Entidad de infraestructura para la tabla parametro (acceso desde múltiples módulos)
public sealed class ParametroEntity
{
    public string Clave { get; set; } = default!;
    public string Valor { get; set; } = default!;
    public string? Descripcion { get; set; }
}

public sealed class PerfilEntity
{
    public int Id { get; set; }
    public int IdInterno { get; set; }
    public string Nombre { get; set; } = default!;
}
