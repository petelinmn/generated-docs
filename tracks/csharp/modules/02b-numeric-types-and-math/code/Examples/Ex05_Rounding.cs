// Example: rounding modes, conversions and integer division.
// Module: csharp/02b-numeric-types-and-math (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Rounding"
namespace Examples;

public static class Rounding
{
    #region modes
    public static double[] Modes(double value) =>
    [
        Math.Round(value),                                        // to even (banker's)
        Math.Round(value, MidpointRounding.AwayFromZero),
        Math.Round(value, MidpointRounding.ToZero),
        Math.Round(value, MidpointRounding.ToPositiveInfinity),
        Math.Round(value, MidpointRounding.ToNegativeInfinity),
    ];
    #endregion

    #region representation
    public static (double Double, decimal Decimal) TwoPointSixSevenFive() =>
        (Math.Round(2.675, 2), Math.Round(2.675m, 2));      // 2.67 and 2.68
    #endregion

    #region convert
    public static (int Convert, int Cast, double Floor, double Truncate, double Ceiling) Conversions() =>
        (System.Convert.ToInt32(2.5), (int)-2.9, Math.Floor(-2.9), Math.Truncate(-2.9), Math.Ceiling(-2.9));
    #endregion

    #region division
    public static (int Quotient, int Remainder, int Shift, int UnsignedShift) NegativeDivision()
    {
        int x = -7;
        return (x / 2, x % 2, x >> 1, x >>> 1);
    }
    #endregion
}
