using Almacen.SharedKernel;

namespace Seguridad.Domain;

public static class SeguridadErrors
{
    public static readonly Error CredencialesInvalidas =
        new("auth.credenciales_invalidas", "Alias o contraseña incorrectos.");

    public static readonly Error UsuarioInactivo =
        new("auth.usuario_inactivo", "El usuario está inactivo.");

    public static readonly Error SinPassword =
        new("auth.sin_password", "El usuario no tiene contraseña asignada. Use el comando de arranque.");

    public static Error UsuarioNoEncontrado(int id) =>
        new("usuario.no_encontrado", $"No existe el usuario con id {id}.");

    public static Error AliasYaExiste(string alias) =>
        new("usuario.alias_duplicado", $"Ya existe un usuario con alias '{alias}'.");

    public static Error PerfilNoEncontrado(int id) =>
        new("perfil.no_encontrado", $"No existe el perfil con id {id}.");
}
