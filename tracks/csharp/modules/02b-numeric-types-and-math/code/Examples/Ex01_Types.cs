// Example: numeric types, ranges and literals.
// Module: csharp/02b-numeric-types-and-math (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Types"
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Examples;

public static class Types
{
    #region literals
    public static (int Decimal, int Hex, int Binary, long Big) Literals()
    {
        int million = 1_000_000;          // digit separators
        int hex = 0xFF;                    // hexadecimal
        int binary = 0b1010_1010;          // binary
        long big = 9_000_000_000;          // does not fit in int, so the literal is long
        return (million, hex, binary, big);
    }
    #endregion

    #region suffixes
    public static string Suffixes() => string.Join(",", new object[] { 1, 1u, 1L, 1UL, 1f, 1d, 1m }.Select(o => o.GetType().Name));
    #endregion

    #region big-types
    public static (string Int128Max, string HalfOverflow, int HalfSize) Exotic()
    {
        Int128 max = Int128.MaxValue;
        Half half = (Half)65520.0;                        // above Half.MaxValue (65504)
        return (max.ToString(), half.ToString(), Unsafe.SizeOf<Half>());
    }
    #endregion

    #region promotion
    public static (string Type, int Value) ByteSum()
    {
        byte x = 200, y = 100;
        var z = x + y;                     // byte + byte is int
        return (z.GetType().Name, z);
    }
    #endregion
}
