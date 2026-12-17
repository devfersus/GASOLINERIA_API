using Almacen.SharedKernel;

namespace Personas.Domain;

public static class PersonasErrors
{
    public static Error TrabajadorNoEncontrado(int id) =>
        new("trabajador.no_encontrado", $"No existe el trabajador con id {id}.");
    public static Error CarpetaNoEncontrada(int id) =>
        new("carpeta.no_encontrada", $"No existe la carpeta con id {id}.");
}
