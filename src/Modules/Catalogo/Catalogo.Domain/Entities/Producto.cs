using Almacen.SharedKernel;

namespace Catalogo.Domain.Entities;

public sealed class Producto : Entity<int>
{
    public int IdInterno { get; private set; }
    public string? Codigo { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string? Descripcion { get; private set; }
    public string? Observacion { get; private set; }
    public decimal Costo { get; private set; }
    public decimal Precio { get; private set; }
    public decimal PrecioMinimo { get; private set; }
    public int UnidadMedidaId { get; private set; }
    public int CategoriaId { get; private set; }
    public int? SubcategoriaId { get; private set; }
    public int? MarcaId { get; private set; }
    public string AfectacionIgv { get; private set; } = "G";
    public bool ControlStock { get; private set; }
    public bool Favorito { get; private set; }
    public bool EsMenu { get; private set; }
    public bool Seriado { get; private set; }
    public bool UsaLote { get; private set; }
    public bool Icbper { get; private set; }
    public int DiasVencimiento { get; private set; }
    public int Tipo { get; private set; }
    public bool MostrarWeb { get; private set; }
    public string? RutaImagen { get; private set; }
    public bool Habilitado { get; private set; }
    public bool Activo { get; private set; }

    private Producto() { }

    public static Producto Crear(int id, int idInterno, string? codigo, string nombre,
        decimal costo, decimal precio, decimal precioMinimo,
        int unidadMedidaId, int categoriaId, int? subcategoriaId, int? marcaId,
        string afectacionIgv, bool controlStock, string? descripcion = null)
    {
        return new Producto
        {
            Id = id, IdInterno = idInterno, Codigo = codigo,
            Nombre = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre)),
            Descripcion = descripcion,
            Costo = Guard.NonNegative(costo, nameof(costo)),
            Precio = Guard.NonNegative(precio, nameof(precio)),
            PrecioMinimo = Guard.NonNegative(precioMinimo, nameof(precioMinimo)),
            UnidadMedidaId = unidadMedidaId, CategoriaId = categoriaId,
            SubcategoriaId = subcategoriaId, MarcaId = marcaId,
            AfectacionIgv = afectacionIgv, ControlStock = controlStock,
            Favorito = false, EsMenu = false, Seriado = false, UsaLote = false,
            Icbper = false, DiasVencimiento = 0, Tipo = 0,
            MostrarWeb = false, Habilitado = true, Activo = true,
        };
    }

    public void ActualizarCosto(decimal nuevoCosto)
        => Costo = Guard.NonNegative(nuevoCosto, nameof(nuevoCosto));

    public void ActualizarImagen(string ruta) => RutaImagen = ruta;

    public void Actualizar(string? codigo, string nombre, string? descripcion,
        decimal costo, decimal precio, decimal precioMinimo,
        int unidadMedidaId, int categoriaId, int? subcategoriaId, int? marcaId,
        string afectacionIgv, bool controlStock, bool activo)
    {
        Codigo         = codigo;
        Nombre         = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        Descripcion    = descripcion;
        Costo          = Guard.NonNegative(costo, nameof(costo));
        Precio         = Guard.NonNegative(precio, nameof(precio));
        PrecioMinimo   = Guard.NonNegative(precioMinimo, nameof(precioMinimo));
        UnidadMedidaId = unidadMedidaId;
        CategoriaId    = categoriaId;
        SubcategoriaId = subcategoriaId;
        MarcaId        = marcaId;
        AfectacionIgv  = afectacionIgv;
        ControlStock   = controlStock;
        Activo         = activo;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
