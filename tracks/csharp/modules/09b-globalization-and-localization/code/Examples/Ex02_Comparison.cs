// Example: ordinal comparison for identifiers, culture comparison for people.
// Module: csharp/09b-globalization-and-localization (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Comparison"
using System.Globalization;

namespace Examples;

#region comparison
public static class Names
{
    // Header names, keys, file extensions: compare code points.
    public static bool SameKey(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    // A list shown to a user: sort by the rules of the user's language.
    public static string[] SortFor(IEnumerable<string> names, CultureInfo culture) =>
        names.Order(StringComparer.Create(culture, ignoreCase: false)).ToArray();

    // Search that ignores case and diacritics: "creme" finds "Crème".
    public static bool Contains(string text, string part, CultureInfo culture) =>
        culture.CompareInfo.IndexOf(text, part, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
#endregion
