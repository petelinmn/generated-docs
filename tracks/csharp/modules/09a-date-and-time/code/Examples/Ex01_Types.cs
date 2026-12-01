// Example: which type to use for a moment, a date, a time of day and a duration.
// Module: csharp/09a-date-and-time (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Types"
namespace Examples;

#region types
public static class Moments
{
    // The same instant written with two offsets compares as equal.
    public static bool SameInstant(DateTimeOffset a, DateTimeOffset b) => a == b;

    public static int AgeInYears(DateOnly birth, DateOnly today)
    {
        var age = today.Year - birth.Year;
        return birth.AddYears(age) > today ? age - 1 : age;
    }

    // TimeOnly ranges may cross midnight.
    public static bool IsNightShift(TimeOnly now) => now.IsBetween(new TimeOnly(22, 0), new TimeOnly(6, 0));
}
#endregion
