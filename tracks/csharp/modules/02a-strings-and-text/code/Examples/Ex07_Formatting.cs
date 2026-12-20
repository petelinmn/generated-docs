// Example: formatting and parsing — format strings, cultures, CompositeFormat, TryWrite.
// Module: csharp/02a-strings-and-text (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Formatting"
using System.Globalization;
using System.Text;

namespace Examples;

public static class Formatting
{
    #region format
    public static string[] Formats(decimal price, int id)
    {
        var inv = CultureInfo.InvariantCulture;
        var ru = CultureInfo.GetCultureInfo("ru-RU");
        return [
            price.ToString("N2", inv),                           // group separators
            price.ToString("N2", ru),
            price.ToString("C", ru),                             // currency
            id.ToString("D5", inv),                              // zero padding
            id.ToString("X4", inv),                              // hex
            string.Format(inv, "|{0,-6}|{1,6}|", "ab", id),      // alignment
            string.Create(inv, $"{price:F1};{0.256:P1}")];       // fixed point, percent
    }
    #endregion

    #region dates
    public static string[] Dates(DateTime at) => [
        at.ToString("O", CultureInfo.InvariantCulture),                  // round-trip ISO 8601
        at.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        at.ToString("d", CultureInfo.GetCultureInfo("en-US")),
        at.ToString("d", CultureInfo.GetCultureInfo("ru-RU"))];
    #endregion

    #region composite
    // Parsed once; each Format call skips re-parsing the template.
    private static readonly CompositeFormat Greeting =
        CompositeFormat.Parse("Hello, {0}! You have {1} new messages.");

    public static string Greet(string name, int n) =>
        string.Format(CultureInfo.InvariantCulture, Greeting, name, n);
    #endregion

    #region try-write
    // Formats into a stack buffer: no heap allocation until new string(...).
    public static string Pack(int id, double ratio)
    {
        Span<char> buf = stackalloc char[64];
        bool ok = buf.TryWrite(CultureInfo.InvariantCulture, $"{id:D6}|{ratio:P1}", out int written);
        return ok ? new string(buf[..written]) : throw new InvalidOperationException("buffer too small");
    }
    #endregion

    #region parse
    public static (double Invariant, double Russian, bool BadInt, bool Hex) Parse()
    {
        double a = double.Parse("1.5", CultureInfo.InvariantCulture);
        double b = double.Parse("1,5", CultureInfo.GetCultureInfo("ru-RU"));
        bool bad = int.TryParse("12a", out _);
        bool hex = int.TryParse("ff", NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int h) && h == 255;
        return (a, b, bad, hex);
    }
    #endregion

    #region utf8-format
    // IUtf8SpanFormattable: numbers straight to UTF-8 bytes, no UTF-16 in between.
    public static byte[] Utf8Number(int value)
    {
        Span<byte> buf = stackalloc byte[16];
        value.TryFormat(buf, out int written, "D", CultureInfo.InvariantCulture);
        return buf[..written].ToArray();
    }
    #endregion
}
