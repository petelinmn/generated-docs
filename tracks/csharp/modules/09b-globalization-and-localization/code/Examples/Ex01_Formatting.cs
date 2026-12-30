// Example: the same values formatted and parsed for different cultures.
// Module: csharp/09b-globalization-and-localization (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Formatting"
using System.Globalization;

namespace Examples;

#region formatting
public static class Prices
{
    // For people: the caller says whose culture to use.
    public static string ForDisplay(decimal price, CultureInfo culture) => price.ToString("N2", culture);

    // For files, APIs and databases: always the invariant culture.
    public static string ForStorage(decimal price) => price.ToString(CultureInfo.InvariantCulture);

    public static decimal FromStorage(string text) =>
        decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
}
#endregion
