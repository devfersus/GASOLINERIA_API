using Almacen.SharedKernel;

namespace Maquinaria.Domain.Entities;

public static class MaquinariaErrors
{
    public static readonly Error EquipoNoEncontrado         = new("Maquinaria.EquipoNoEncontrado", "El equipo no existe.");
    public static readonly Error MantenimientoNoEncontrado  = new("Maquinaria.MantNoEncontrado",   "El mantenimiento no existe.");
}
