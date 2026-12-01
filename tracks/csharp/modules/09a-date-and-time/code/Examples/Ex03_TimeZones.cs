// Example: converting local wall-clock time to an instant across daylight saving changes.
// Module: csharp/09a-date-and-time (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Zone"
namespace Examples;

#region zones
public static class Zones
{
    public static DateTimeOffset ToZone(DateTimeOffset instant, string zoneId) =>
        TimeZoneInfo.ConvertTime(instant, TimeZoneInfo.FindSystemTimeZoneById(zoneId));

    public static DateTimeOffset FromLocal(DateTime wallClock, TimeZoneInfo zone)
    {
        var local = DateTime.SpecifyKind(wallClock, DateTimeKind.Unspecified);

        // Skipped hour (spring forward): move past the gap.
        if (zone.IsInvalidTime(local)) local = local.AddHours(1);

        // Repeated hour (fall back): take the earlier instant, which has the larger offset.
        var offset = zone.IsAmbiguousTime(local)
            ? zone.GetAmbiguousTimeOffsets(local).Max()
            : zone.GetUtcOffset(local);

        return new DateTimeOffset(local, offset);
    }
}
#endregion
