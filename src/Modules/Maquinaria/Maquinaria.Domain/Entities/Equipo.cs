using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public sealed class Equipo : AggregateRoot<int>
{
    public string Codigo        { get; private set; } = "";
    public string Nombre        { get; private set; } = "";
    public string? Clase        { get; private set; }
    public string? Tipo         { get; private set; }
    public string MedidaControl { get; private set; } = "HORAS"; // HORAS | KM
    public decimal LecturaActual { get; private set; }
    public decimal IntervaloMantenimiento { get; private set; }
    public decimal? ConsumoCombustibleRef  { get; private set; }
    public bool Activo          { get; private set; }

    private Equipo() { }

    public static Equipo Crear(string? codigo, string nombre, string? clase, string? tipo,
        string medida, decimal lecturaActual, decimal intervalo, decimal? consumoRef)
    {
        Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        return new Equipo
        {
            Codigo                 = codigo ?? "",
            Nombre                 = nombre,
            Clase                  = clase ?? "",
            Tipo                   = tipo ?? "",
            MedidaControl          = medida,
            LecturaActual          = lecturaActual,
            IntervaloMantenimiento = intervalo,
            ConsumoCombustibleRef  = consumoRef,
            Activo                 = true
        };
    }

    public void ActualizarLectura(decimal nuevaLectura)
    {
        Guard.NonNegative(nuevaLectura, nameof(nuevaLectura));
        LecturaActual = nuevaLectura;
    }

    public void Actualizar(string nombre, string? clase, string? tipo,
        string medida, decimal intervalo, decimal? consumoRef, bool activo)
    {
        Nombre                 = Guard.NotNullOrWhiteSpace(nombre, nameof(nombre));
        Clase                  = clase ?? "";
        Tipo                   = tipo ?? "";
        MedidaControl          = medida;
        IntervaloMantenimiento = intervalo;
        ConsumoCombustibleRef  = consumoRef;
        Activo                 = activo;
    }

    public void Desactivar() => Activo = false;
    public void SetId(int id) { Id = id; }
}
