// Example: overflow, checked and unchecked, saturating casts.
// Module: csharp/02b-numeric-types-and-math (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Overflow"
namespace Examples;

public static class Overflow
{
    #region wrap
    public static (int Wrapped, int Negated) Wrap()
    {
        int max = int.MaxValue, min = int.MinValue;
        return (unchecked(max + 1), unchecked(-min));    // both silently stay at int.MinValue
    }
    #endregion

    #region checked
    public static string Checked(int a, int b)
    {
        try { return checked(a + b).ToString(); }
        catch (OverflowException) { return "overflow"; }
    }
    #endregion

    #region min-value
    public static (string Abs, string Divide, string Remainder) MinValue()
    {
        static string Run(Func<int> f)
        {
            try { return f().ToString(); }
            catch (OverflowException) { return "overflow"; }
        }
        int min = int.MinValue, minusOne = -1;
        return (Run(() => Math.Abs(min)), Run(() => min / minusOne), Run(() => min % minusOne));
    }
    #endregion

    #region casts
    public static (int Huge, int NaN, uint Negative, byte Fraction, byte Truncated) Casts()
    {
        double huge = 1e20, nan = double.NaN, negative = -5.5, big = 300.7;
        int three = 300;
        return ((int)huge,          // floating to integer saturates
                (int)nan,           // NaN becomes 0
                (uint)negative,     // below the range becomes 0
                (byte)big,          // 255: saturated
                unchecked((byte)three)); // integer to integer drops high bits: 44
    }
    #endregion

    #region linq-sum
    public static string LinqSum()
    {
        try { return new[] { int.MaxValue, 1 }.Sum().ToString(); }
        catch (OverflowException) { return "overflow"; }    // Enumerable.Sum is checked
    }

    public static double Average() => new[] { int.MaxValue, int.MaxValue }.Average();  // accumulates in long
    #endregion
}
