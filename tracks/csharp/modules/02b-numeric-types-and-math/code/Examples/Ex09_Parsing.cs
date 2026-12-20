// Example: parsing and formatting numbers.
// Module: csharp/02b-numeric-types-and-math (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Parsing"
using System.Globalization;

namespace Examples;

public static class Parsing
{
    #region culture
    public static (double German, double Invariant, bool Underscore) Cultures()
    {
        var de = CultureInfo.GetCultureInfo("de-DE");
        return (double.Parse("1,5", de),
                double.Parse("1,000", CultureInfo.InvariantCulture),  // ',' is a group separator here
                int.TryParse("1_000", out _));                        // literals are not parsable text
    }
    #endregion

    #region styles
    public static (int Grouped, int Hex, int Binary) Styles() =>
        (int.Parse("1,000", NumberStyles.AllowThousands, CultureInfo.InvariantCulture),
         int.Parse("FF", NumberStyles.HexNumber),
         int.Parse("101", NumberStyles.BinaryNumber));
    #endregion

    #region format
    public static string[] Formats()
    {
        var inv = CultureInfo.InvariantCulture;
        return
        [
            255.ToString("X4", inv), 255.ToString("B", inv), 1234567.891.ToString("N2", inv),
            0.1234.ToString("P1", inv), 42.ToString("D5", inv), 1234.5.ToString("E2", inv),
        ];
    }
    #endregion

    #region span
    public static string SpanRoundTrip(int value)
    {
        Span<char> buffer = stackalloc char[16];
        value.TryFormat(buffer, out var written, default, CultureInfo.InvariantCulture);
        return int.Parse(buffer[..written], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
    }
    #endregion
}
