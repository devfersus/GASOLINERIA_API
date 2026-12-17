using Almacen.SharedKernel;

namespace Combustible.Domain.Entities;

public sealed class Abastecimiento : AggregateRoot<int>
{
    public int    EquipoId       { get; private set; }
    public int    TanqueId       { get; private set; }
    public int    ProductoId     { get; private set; }
    public decimal Galones       { get; private set; }
    public decimal HorasTrabajadas { get; private set; }
    public string? Observacion   { get; private set; }
    public DateTime FechaAbastecimiento { get; private set; }
    public int    UsuarioId      { get; private set; }

    private Abastecimiento() { }

    public static Abastecimiento Crear(int equipoId, int tanqueId, int productoId, decimal galones,
        decimal horasTrabajadas, string? obs, DateTime fecha, int usuarioId)
    {
        Guard.Positive(equipoId, nameof(equipoId));
        Guard.Positive(tanqueId, nameof(tanqueId));
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(galones, nameof(galones));
        return new Abastecimiento
        {
            EquipoId            = equipoId,
            TanqueId            = tanqueId,
            ProductoId          = productoId,
            Galones             = galones,
            HorasTrabajadas     = horasTrabajadas,
            Observacion         = obs,
            FechaAbastecimiento = fecha,
            UsuarioId           = usuarioId
        };
    }

    public void SetId(int id) { Id = id; }
}
