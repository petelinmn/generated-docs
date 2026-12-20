// Example: IEEE 754 behavior of float and double.
// Module: csharp/02b-numeric-types-and-math (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~FloatingPoint"
namespace Examples;

public static class FloatingPoint
{
    #region tenth
    public static (double Sum, bool Equal) Tenth()
    {
        double sum = 0.1 + 0.2;
        return (sum, sum == 0.3);                       // 0.30000000000000004, False
    }

    public static (double Double, float Float, decimal Decimal) ThousandTenths()
    {
        double d = 0; float f = 0; decimal m = 0;
        for (var i = 0; i < 1000; i++) { d += 0.1; f += 0.1f; m += 0.1m; }
        return (d, f, m);                                // errors accumulate in binary types
    }
    #endregion

    #region tolerance
    public static bool Close(double a, double b, double relative = 1e-9, double absolute = 1e-12) =>
        a == b || Math.Abs(a - b) <= Math.Max(relative * Math.Max(Math.Abs(a), Math.Abs(b)), absolute);
    #endregion

    #region nan
    public static (bool Operator, bool Method, double MathMax, double LinqMax, double LinqMin) NaN()
    {
        double[] values = [1.0, double.NaN];
        double nan = double.NaN;
        return (nan == double.NaN, nan.Equals(double.NaN), Math.Max(nan, 1), values.Max(), values.Min());
    }
    #endregion

    #region negative-zero
    public static (bool Equal, double Reciprocal, string Rounded) NegativeZero()
    {
        double negativeZero = -0.0;
        return (negativeZero == 0.0, 1 / negativeZero, Math.Round(-0.4).ToString());
    }
    #endregion

    #region precision
    public static (float FromInt, double FromLong, double Ulp) Precision()
    {
        int odd = 16_777_217;                            // 2^24 + 1
        long big = 9_007_199_254_740_993;                // 2^53 + 1
        return (odd, big, Math.BitIncrement(1.0) - 1.0); // gap between 1.0 and the next double
    }
    #endregion
}
