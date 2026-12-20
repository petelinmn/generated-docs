using Examples;
using Solutions;

public class TypesTests
{
    [Fact] public void Literals() => Assert.Equal((1_000_000, 255, 170, 9_000_000_000), Types.Literals());
    [Fact] public void Suffixes() => Assert.Equal("Int32,UInt32,Int64,UInt64,Single,Double,Decimal", Types.Suffixes());

    [Fact]
    public void Exotic()
    {
        var (max, half, size) = Types.Exotic();
        Assert.Equal("170141183460469231731687303715884105727", max);
        Assert.Equal((double.PositiveInfinity.ToString(), 2), (half, size));
    }

    [Fact] public void Byte_arithmetic_is_int() => Assert.Equal(("Int32", 300), Types.ByteSum());
}

public class OverflowTests
{
    [Fact] public void Unchecked_wraps() => Assert.Equal((int.MinValue, int.MinValue), Overflow.Wrap());
    [Fact] public void Checked_throws() => Assert.Equal(("overflow", "3"), (Overflow.Checked(int.MaxValue, 1), Overflow.Checked(1, 2)));
    [Fact] public void MinValue_corner_cases_throw() => Assert.Equal(("overflow", "overflow", "overflow"), Overflow.MinValue());
    [Fact] public void Casts_saturate_or_truncate() => Assert.Equal((int.MaxValue, 0, 0u, (byte)255, (byte)44), Overflow.Casts());
    [Fact] public void Linq_sum_is_checked() => Assert.Equal("overflow", Overflow.LinqSum());
    [Fact] public void Linq_average_does_not_overflow() => Assert.Equal(int.MaxValue, Overflow.Average());
}

public class FloatingPointTests
{
    [Fact] public void Tenth_is_not_exact() => Assert.Equal((0.30000000000000004, false), FloatingPoint.Tenth());

    [Fact]
    public void Errors_accumulate()
    {
        var (d, f, m) = FloatingPoint.ThousandTenths();
        Assert.NotEqual(100.0, d);
        Assert.NotEqual(100f, f);
        Assert.Equal(100.0m, m);
    }

    [Fact]
    public void Tolerance()
    {
        Assert.True(FloatingPoint.Close(0.1 + 0.2, 0.3));
        Assert.False(FloatingPoint.Close(1.0, 1.001));
    }

    [Fact] public void NaN_rules() => Assert.Equal((false, true, double.NaN, 1.0, double.NaN), FloatingPoint.NaN());
    [Fact] public void Negative_zero() => Assert.Equal((true, double.NegativeInfinity, "-0"), FloatingPoint.NegativeZero());

    [Fact]
    public void Big_integers_lose_precision() =>
        Assert.Equal((16_777_216f, 9_007_199_254_740_992d, Math.Pow(2, -52)), FloatingPoint.Precision());
}

public class DecimalsTests
{
    [Fact] public void Scale_is_kept() => Assert.Equal(("1.10", "1.210", 2, true), Decimals.Scale());
    [Fact] public void Third_is_not_exact() => Assert.Equal(("0.3333333333333333333333333333", "0.9999999999999999999999999999"), Decimals.Thirds());
    [Fact] public void Representation() => Assert.Equal((2, true, 16), Decimals.Bits());
    [Fact] public void Rounding_loses_a_cent() => Assert.Equal((3.33m, 9.99m), Decimals.Money());
}

public class RoundingTests
{
    [Fact] public void Modes_for_positive() => Assert.Equal([2, 3, 2, 3, 2], Rounding.Modes(2.5));
    [Fact] public void Modes_for_negative() => Assert.Equal([-2, -3, -2, -2, -3], Rounding.Modes(-2.5));
    [Fact] public void Binary_representation_matters() => Assert.Equal((2.67, 2.68m), Rounding.TwoPointSixSevenFive());
    [Fact] public void Convert_rounds_cast_truncates() => Assert.Equal((2, -2, -3.0, -2.0, -2.0), Rounding.Conversions());
    [Fact] public void Negative_division() => Assert.Equal((-3, -1, -4, 2147483644), Rounding.NegativeDivision());
}

public class BigAndComplexTests
{
    [Fact] public void Factorial() => Assert.Equal("15511210043330985984000000", BigAndComplex.Factorial(25).ToString());

    [Fact]
    public void Big_values()
    {
        var (power, remainder) = BigAndComplex.BigValues();
        Assert.Equal("1267650600228229401496703205376", power);
        Assert.Equal(System.Numerics.BigInteger.Pow(3, 200) % 1000, remainder);
    }

    [Fact] public void Complex_numbers() => Assert.Equal((1.0, 5.0, true), BigAndComplex.ComplexNumbers());
}

public class GenericMathTests
{
    [Fact]
    public void Sum_and_mean()
    {
        Assert.Equal(6, GenericMath.Sum<int>([1, 2, 3]));
        Assert.Equal(0.3m, GenericMath.Sum<decimal>([0.1m, 0.2m]));
        Assert.Equal(1.5, GenericMath.Mean<int>([1, 2]));
    }

    [Fact] public void Create_modes() => Assert.Equal(((byte)255, (byte)44, "overflow"), GenericMath.Create(300));
    [Fact] public void Custom_type() => Assert.Equal(new GenericMath.Meters(3), GenericMath.Total<GenericMath.Meters>([new(1), new(2)]));

    [Fact]
    public void Checked_operator_is_used_in_checked_context()
    {
        var a = new GenericMath.Cents(int.MaxValue);
        var b = new GenericMath.Cents(1);
        Assert.Equal(int.MinValue, unchecked(a + b).Value);
        Assert.Throws<OverflowException>(() => checked(a + b));
    }
}

public class BitsTests
{
    [Fact] public void Operations() => Assert.Equal([8, 10, 128, 3, 31, 3], Bits.Operations());
    [Fact] public void Flags() => Assert.Equal(("Read, Write", true, 2), Bits.Flags());
    [Fact] public void Shift_count_is_masked() => Assert.Equal((1, 2, 1L), Bits.Shifts());
    [Fact] public void Endianness() => Assert.Equal(("01000000", "00000001"), Bits.Endianness());
}

public class ParsingTests
{
    [Fact] public void Cultures() => Assert.Equal((1.5, 1000.0, false), Parsing.Cultures());
    [Fact] public void Styles() => Assert.Equal((1000, 255, 5), Parsing.Styles());
    [Fact] public void Formats() => Assert.Equal(["00FF", "11111111", "1,234,567.89", "12.3 %", "00042", "1.23E+003"], Parsing.Formats());
    [Fact] public void Span_round_trip() => Assert.Equal("-123", Parsing.SpanRoundTrip(-123));
}

public class RandomnessTests
{
    [Fact] public void Same_seed_same_sequence() => Assert.Equal(Randomness.Seeded(42), Randomness.Seeded(42));

    [Fact]
    public void Shuffle_keeps_elements()
    {
        var (deck, picked) = Randomness.Helpers(1);
        Assert.Equal([1, 2, 3, 4, 5], deck.Order());
        Assert.Equal(4, picked.Length);
    }

    [Fact]
    public void Secure_values()
    {
        var (number, hex, text) = Randomness.Secure();
        Assert.InRange(number, 0, 9);
        Assert.Equal((8, 6), (hex, text));
    }
}

public class SimdTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(1001)]
    public void Vector_sum_matches_loop(int length)
    {
        var values = Enumerable.Range(0, length).ToArray();
        Assert.Equal(values.Sum(), Simd.SumVector(values));
    }

    [Fact]
    public void Tensor_primitives()
    {
        var (sum, total, dot, max) = Simd.Tensor();
        Assert.Equal([5f, 7f, 9f], sum);
        Assert.Equal((6f, 32f, 3f), (total, dot, max));
    }
}

public class SolutionsTests
{
    [Fact]
    public void Midpoint_and_average_do_not_overflow()
    {
        Assert.Equal(int.MaxValue - 1, SafeMath.Midpoint(int.MaxValue - 2, int.MaxValue));
        Assert.Equal((double)long.MaxValue, SafeMath.Average(new[] { long.MaxValue, long.MaxValue }));
        Assert.Throws<InvalidOperationException>(() => SafeMath.Average(Array.Empty<int>()));
    }

    [Fact]
    public void Money_split_keeps_every_cent()
    {
        var parts = new Money(10m, "EUR").Split(3);
        Assert.Equal([3.34m, 3.33m, 3.33m], parts.Select(p => p.Amount));
        Assert.Equal(-10m, new Money(-10m, "EUR").Split(3).Sum(p => p.Amount));
        Assert.Throws<InvalidOperationException>(() => new Money(1, "EUR") + new Money(1, "USD"));
        Assert.Throws<InvalidOperationException>(() => new Money(0.001m, "EUR").Split(2));
    }

    [Fact]
    public void Approximate_equality()
    {
        Assert.True(Approximately.Equal(0.1 + 0.2, 0.3, 1e-9, 1e-12));
        Assert.True(Approximately.Equal(1e20, 1e20 + 1e5, 1e-9, 1e-12));
        Assert.False(Approximately.Equal(double.NaN, double.NaN, 1e-9, 1e-12));
        Assert.True(Approximately.Equal(double.PositiveInfinity, double.PositiveInfinity, 1e-9, 1e-12));
        Assert.False(Approximately.Equal(double.PositiveInfinity, 1.0, 1e-9, 1e-12));
    }

    [Fact]
    public void Welford_mean_and_variance()
    {
        var (mean, variance) = Statistics.Calculate(new[] { 2, 4, 4, 4, 5, 5, 7, 9 });
        Assert.Equal(5, mean, 10);
        Assert.Equal(4, variance, 10);
    }

    [Fact]
    public void Compensated_sum_is_more_accurate()
    {
        double[] values = [1e16, 1, 1, -1e16];
        Assert.Equal(2.0, Summation.Sum(values));
        Assert.NotEqual(2.0, values.Sum());
    }

    [Fact]
    public void Fraction_arithmetic()
    {
        var third = new Fraction(1, 3);
        Assert.Equal(new Fraction(1, 1), third + third + third);
        Assert.Equal("-1/2", new Fraction(2, -4).ToString());
        Assert.Equal("1/9", (third * third).ToString());
        Assert.Equal(third, default(Fraction) + third);
    }
}
