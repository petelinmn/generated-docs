// Example: when to send a deferred message, counted in the user's time zone.
//
// Module: system-design/recipes/notification-service (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~QuietHours"
namespace Notify.Examples;

#region quiethours
public static class QuietHours
{
    // Returns "now" outside the quiet range, otherwise the moment the range ends.
    public static DateTimeOffset NextAllowed(
        DateTimeOffset now, TimeZoneInfo zone, TimeOnly from, TimeOnly to)
    {
        var local = TimeZoneInfo.ConvertTime(now, zone);
        var time = TimeOnly.FromDateTime(local.DateTime);
        if (!time.IsBetween(from, to)) return now;

        var day = DateOnly.FromDateTime(local.DateTime);
        if (time >= to) day = day.AddDays(1);          // the range crosses midnight
        var end = day.ToDateTime(to);

        // On the night the clocks jump forward this local time may not exist.
        while (zone.IsInvalidTime(end)) end = end.AddMinutes(30);

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(end, zone), TimeSpan.Zero);
    }
}
#endregion
