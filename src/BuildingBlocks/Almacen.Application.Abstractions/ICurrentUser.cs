namespace Almacen.Application.Abstractions;

public interface ICurrentUser
{
    int UsuarioId { get; }
    int PerfilId { get; }
    string Alias { get; }
    bool IsAuthenticated { get; }
}
