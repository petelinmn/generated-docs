// Example: zone catalogue, custom zones, strict parsing and calendar helpers.
// Module: csharp/09a-date-and-time (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Other"
using System.Globalization;

namespace Examples;

#region customzone
public static class CustomZones
{
    // A fixed zone without daylight saving: independent of the machine's zone database.
    public static TimeZoneInfo Fixed(string id, int hours) =>
        TimeZoneInfo.CreateCustomTimeZone(id, TimeSpan.FromHours(hours), id, id);

    public static IReadOnlyList<string> IdsWithOffset(TimeSpan baseOffset) =>
        [.. TimeZoneInfo.GetSystemTimeZones().Where(z => z.BaseUtcOffset == baseOffset).Select(z => z.Id)];
}
#endregion

#region parsing
public static class Parsing
{
    // Several accepted formats; text without an offset is treated as UTC.
    public static DateTimeOffset ParseUtc(string text) => DateTimeOffset.ParseExact(
        text,
        ["yyyy-MM-dd'T'HH:mm:ssK", "dd.MM.yyyy HH:mm"],
        CultureInfo.InvariantCulture,
        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    public static DateTime RoundTrip(string text) =>
        DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    // Relabels the value; the clock reading does not change.
    public static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
#endregion

#region calendar
public static class CalendarFacts
{
    public static DateOnly EndOfMonth(DateOnly date) =>
        new(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

    public static int DaysLeftInYear(DateOnly date) =>
        (DateTime.IsLeapYear(date.Year) ? 366 : 365) - date.DayOfYear;
}
#endregion
