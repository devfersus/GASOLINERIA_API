using Almacen.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace Almacen.Infrastructure.Common.Services;

public sealed class Clock : IClock
{
    private readonly TimeZoneInfo _tz;

    public Clock(IConfiguration config)
    {
        var tzId = config["App:TimeZone"] ?? "America/Lima";
        try { _tz = TimeZoneInfo.FindSystemTimeZoneById(tzId); }
        catch { _tz = TimeZoneInfo.Utc; }
    }

    public DateTime UtcNow => DateTime.UtcNow;

    public DateTimeOffset OffsetNow
        => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, _tz);

    public DateOnly Today
        => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _tz));
}
