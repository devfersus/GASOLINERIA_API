using Almacen.SharedKernel;

namespace Combustible.Domain.Entities;

public sealed class Tanque : AggregateRoot<int>
{
    public string Nombre         { get; private set; } = "";
    public int    ProductoId     { get; private set; }
    public decimal CapacidadTotal{ get; private set; }
    /// <summary>Porcentaje de llenado desde el cual se avisa que queda poco combustible.</summary>
    public decimal AlertaPct     { get; private set; }
    public bool   Activo         { get; private set; }

    private Tanque() { }

    public static Tanque Crear(string nombre, int productoId, decimal capacidad, decimal alertaPct)
    {
        var t = new Tanque { Activo = true };
        t.Actualizar(nombre, productoId, capacidad, alertaPct);
        return t;
    }

    public void Actualizar(string nombre, int productoId, decimal capacidad, decimal alertaPct)
    {
        Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(capacidad, nameof(capacidad));
        Guard.NonNegative(alertaPct, nameof(alertaPct));
        Nombre = nombre.Trim();
        ProductoId = productoId;
        CapacidadTotal = capacidad;
        AlertaPct = alertaPct;
    }

    public void SetId(int id) { Id = id; }
}
