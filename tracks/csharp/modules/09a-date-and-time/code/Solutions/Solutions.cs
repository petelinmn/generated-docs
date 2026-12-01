// Solutions to the exercises.
// Module: csharp/09a-date-and-time (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
namespace Solutions;

#region workdays
// Exercise 1: count Monday-Friday days in [from, to).
public static class WorkCalendar
{
    public static int Workdays(DateOnly from, DateOnly to)
    {
        var count = 0;
        for (var day = from; day < to; day = day.AddDays(1))
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) count++;
        return count;
    }
}
#endregion

#region next
// Exercise 2: the next daily run at a local time of day, as an instant.
public static class Schedule
{
    public static DateTimeOffset Next(DateTimeOffset now, TimeOnly at, TimeZoneInfo zone)
    {
        var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        while (true)
        {
            var local = date.ToDateTime(at);
            if (zone.IsInvalidTime(local)) local = local.AddHours(1);
            var offset = zone.IsAmbiguousTime(local)
                ? zone.GetAmbiguousTimeOffsets(local).Max()
                : zone.GetUtcOffset(local);
            var run = new DateTimeOffset(local, offset);
            if (run > now) return run;
            date = date.AddDays(1);
        }
    }
}
#endregion

#region cache
// Exercise 3: a value that expires, testable through TimeProvider.
public sealed class Expiring<T>(TimeProvider clock, TimeSpan ttl, Func<T> load)
{
    private T? _value;
    private DateTimeOffset _until = DateTimeOffset.MinValue;

    public T Value
    {
        get
        {
            var now = clock.GetUtcNow();
            if (now >= _until) (_value, _until) = (load(), now + ttl);
            return _value!;
        }
    }
}
#endregion
