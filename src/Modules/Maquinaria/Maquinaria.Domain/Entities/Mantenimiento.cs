using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public sealed class Mantenimiento : AggregateRoot<int>
{
    private readonly List<MantenimientoRepuesto> _repuestos = new();

    public int    EquipoId       { get; private set; }
    public decimal LecturaAlMantener { get; private set; }
    public string? Descripcion   { get; private set; }
    public DateTime FechaRealizacion { get; private set; }
    public int    UsuarioId      { get; private set; }
    public string Tipo           { get; private set; } = "PREVENTIVO";
    public DateTime CreadoEn     { get; private set; }

    public IReadOnlyList<MantenimientoRepuesto> Repuestos => _repuestos.AsReadOnly();

    private Mantenimiento() { }

    public static Mantenimiento Crear(int equipoId, decimal lectura,
        string? descripcion, DateTime fecha, int usuarioId, string tipo)
    {
        Guard.Positive(equipoId, nameof(equipoId));
        Guard.NotNullOrWhiteSpace(tipo, nameof(tipo));
        return new Mantenimiento
        {
            EquipoId            = equipoId,
            LecturaAlMantener   = lectura,
            Descripcion         = descripcion,
            FechaRealizacion    = fecha,
            UsuarioId           = usuarioId,
            Tipo                = tipo,
            CreadoEn            = fecha
        };
    }

    public void AgregarRepuesto(int productoId, decimal cantidad, decimal costoUnitario)
        => _repuestos.Add(MantenimientoRepuesto.Crear(Id, productoId, cantidad, costoUnitario));

    public void SetId(int id) { Id = id; }
}
