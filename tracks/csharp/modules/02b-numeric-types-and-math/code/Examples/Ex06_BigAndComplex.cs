// Example: BigInteger and Complex.
// Module: csharp/02b-numeric-types-and-math (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~BigAndComplex"
using System.Numerics;

namespace Examples;

public static class BigAndComplex
{
    #region big
    public static BigInteger Factorial(int n)
    {
        BigInteger result = 1;                  // immutable: every operation creates a new value
        for (var i = 2; i <= n; i++) result *= i;
        return result;
    }
    #endregion

    #region big-use
    public static (string Power, BigInteger Remainder) BigValues() =>
        (BigInteger.Pow(2, 100).ToString(),
         BigInteger.ModPow(3, 200, 1000));        // modular exponent without huge intermediates
    #endregion

    #region complex
    public static (double Imaginary, double Magnitude, bool NearMinusOne) ComplexNumbers()
    {
        var i = Complex.Sqrt(-1);
        var euler = Complex.Exp(new Complex(0, Math.PI));          // e^(i*pi) = -1
        return (i.Imaginary, new Complex(3, 4).Magnitude, Complex.Abs(euler - new Complex(-1, 0)) < 1e-12);
    }
    #endregion
}
