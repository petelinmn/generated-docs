// Solutions of the exercises.
// Module: csharp/09b-globalization-and-localization (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Globalization;

namespace Solutions;

public static class Csv
{
    // Exercise 1: a CSV line that reads the same on any machine.
    public static string Line(string name, decimal price, DateOnly date) =>
        string.Create(CultureInfo.InvariantCulture, $"{name};{price};{date:yyyy-MM-dd}");
}

public static class Cultures
{
    // Exercise 2: the supported culture closest to the requested one.
    public static CultureInfo Resolve(string requested, IReadOnlyCollection<string> supported, string fallback)
    {
        for (var c = CultureInfo.GetCultureInfo(requested); c.Name.Length > 0; c = c.Parent)
        {
            if (supported.Contains(c.Name, StringComparer.OrdinalIgnoreCase)) return c;
        }

        return CultureInfo.GetCultureInfo(fallback);
    }
}

public static class Natural
{
    // Exercise 3: "item2" goes before "item10".
    public static string[] Sort(IEnumerable<string> items) =>
        items.Order(StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering)).ToArray();
}
