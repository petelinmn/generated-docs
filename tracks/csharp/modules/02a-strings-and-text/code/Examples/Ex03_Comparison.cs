// Example: comparing strings — ordinal vs linguistic, Turkish I, comparers, sorting.
// Module: csharp/02a-strings-and-text (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Comparison"
using System.Globalization;

namespace Examples;

public static class Comparison
{
    #region equality
    public static bool[] Equality()
    {
        string a = "Straße", b = "STRASSE";
        return [
            a == b,                                                           // ordinal
            string.Equals(a, b, StringComparison.OrdinalIgnoreCase),          // ß is not SS
            string.Equals(a, b, StringComparison.InvariantCultureIgnoreCase)  // linguistic
        ];
    }
    #endregion

    #region turkish
    public static (string Upper, bool CultureMatch, bool OrdinalMatch) Turkish()
    {
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        string upper = "file".ToUpper(tr); // FİLE: dotted capital I
        bool culture = "FILE.TXT".StartsWith("file", ignoreCase: true, tr);
        bool ordinal = "FILE.TXT".StartsWith("file", StringComparison.OrdinalIgnoreCase);
        return (upper, culture, ordinal);
    }
    #endregion

    #region comparer
    public static int CountDistinctIgnoreCase(IEnumerable<string> words) =>
        new HashSet<string>(words, StringComparer.OrdinalIgnoreCase).Count;
    #endregion

    #region sorting
    public static (string[] Ordinal, string[] Culture) Sort(string[] words) => (
        words.Order(StringComparer.Ordinal).ToArray(),
        words.Order(StringComparer.InvariantCulture).ToArray());
    #endregion

    #region numeric-sort
    // CompareOptions.NumericOrdering (.NET 10): "file10" after "file9".
    public static string[] NaturalSort(string[] names)
    {
        var cmp = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
        return names.Order(cmp).ToArray();
    }
    #endregion
}
