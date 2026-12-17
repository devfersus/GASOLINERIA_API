namespace Almacen.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
    DateTimeOffset OffsetNow { get; }
    DateOnly Today { get; }
}
