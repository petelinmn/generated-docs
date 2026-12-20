// Example: building strings — StringBuilder, Join, string.Create, interpolation handlers.
// Module: csharp/02a-strings-and-text (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Building"
using System.Globalization;
using System.Text;

namespace Examples;

public static class Building
{
    #region concat-loop
    // Each += copies the whole accumulated string: O(n^2) characters copied.
    public static string ConcatLoop(int n)
    {
        string s = "";
        for (int i = 0; i < n; i++) s += 'x';
        return s;
    }
    #endregion

    #region builder
    public static string Csv(IEnumerable<(string Name, int Qty)> rows)
    {
        var sb = new StringBuilder(capacity: 256);
        sb.Append("name,qty\n");
        foreach (var (name, qty) in rows)
            sb.Append(name).Append(',').Append(qty).Append('\n'); // no temporary strings
        return sb.ToString();
    }
    #endregion

    #region join
    public static string JoinTags(IEnumerable<string> tags) => string.Join(", ", tags);
    #endregion

    #region create
    // Exactly one allocation: the string is filled in place.
    public static string Mask(string card) =>
        string.Create(card.Length, card, static (span, src) =>
        {
            span.Fill('*');
            src.AsSpan(^4).CopyTo(span[^4..]);
        });
    #endregion

    #region builder-interpolation
    public static string Report(string user, int count)
    {
        var sb = new StringBuilder();
        sb.Append($"{user}: {count} items"); // the handler writes straight into sb
        return sb.ToString();
    }
    #endregion

    #region invariant-interpolation
    public static string Invariant(double value) =>
        string.Create(CultureInfo.InvariantCulture, $"value={value:F2}");
    #endregion
}
