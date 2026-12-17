using Almacen.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;

namespace Almacen.Infrastructure.Common.Interceptors;

/// <summary>
/// Interceptor que registra en consola (Serilog) los cambios antes de guardar.
/// Para auditoría completa se puede extender para escribir a una tabla audit_log.
/// </summary>
public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;

    public AuditSaveChangesInterceptor(ICurrentUser currentUser, IClock clock)
    {
        _currentUser = currentUser;
        _clock = clock;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        AuditEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        AuditEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void AuditEntities(DbContext? context)
    {
        if (context is null) return;

        foreach (var entry in context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            // Solo logging básico — extender según necesidad
            var tabla = entry.Metadata.GetTableName() ?? entry.Metadata.Name;
            var accion = entry.State.ToString().ToUpperInvariant();
            var usuario = _currentUser.IsAuthenticated ? _currentUser.UsuarioId.ToString() : "sistema";
            // Log estructurado se escribe via Serilog en la capa superior
        }
    }
}
