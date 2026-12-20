// Example: decimal scale, precision and money.
// Module: csharp/02b-numeric-types-and-math (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Decimals"
using System.Globalization;

namespace Examples;

public static class Decimals
{
    #region scale
    public static (string A, string Product, int Scale, bool Equal) Scale()
    {
        decimal a = 1.10m, b = 1.1m;
        return (a.ToString(CultureInfo.InvariantCulture),                  // trailing zero is kept
                (a * b).ToString(CultureInfo.InvariantCulture),
                a.Scale,
                a == b);
    }
    #endregion

    #region thirds
    public static (string Third, string Back) Thirds()
    {
        decimal third = 1m / 3m;
        return (third.ToString(CultureInfo.InvariantCulture), (third * 3m).ToString(CultureInfo.InvariantCulture));
    }
    #endregion

    #region bits
    public static (int Scale, bool Negative, int Size) Bits()
    {
        Span<int> parts = stackalloc int[4];
        decimal.GetBits(-1.10m, parts);                     // 96-bit integer + flags
        return ((parts[3] >> 16) & 0xFF, parts[3] < 0, sizeof(decimal));
    }
    #endregion

    #region money
    public static (decimal PerItem, decimal Total) Money()
    {
        decimal perItem = decimal.Round(10m / 3, 2);     // 3.33
        return (perItem, perItem * 3);                    // 9.99: a cent is lost
    }
    #endregion
}
