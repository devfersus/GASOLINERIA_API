using Almacen.SharedKernel;

namespace Almacen.Domain.Solicitudes;

public static class AlmacenErrors
{
    public static readonly Error SolicitudNoEncontrada = new("Almacen.SolicitudNoEncontrada", "La solicitud no existe.");
    public static readonly Error TransicionInvalida    = new("Almacen.TransicionInvalida",    "Transicion de estado no permitida.");
    public static readonly Error SalidaNoEncontrada    = new("Almacen.SalidaNoEncontrada",    "La salida no existe.");
    public static readonly Error SalidaYaAnulada       = new("Almacen.SalidaYaAnulada",       "La salida ya fue anulada.");
}
