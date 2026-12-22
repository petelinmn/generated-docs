---
title: "Exercises: .NET numbers and math reference"
lang: en
track: csharp
kind: module
doc: exercises
slug: 02b-numeric-types-and-math
part: 1
tags: [integer-overflow, decimal, floating-point, generic-math, biginteger]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: .NET numbers and math reference

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`.

## 1. 🟢 A midpoint and an average without overflow

**Task:** `SafeMath.Midpoint(low, high)` does not overflow for any pair of `int`; `SafeMath.Average(values)` works for any integer type, an empty sequence throws `InvalidOperationException`.

<details><summary>Hint</summary>

Compute in a wider type: `long` for the midpoint, `BigInteger` for the sum.

</details>

<details><summary>Solution</summary>

```csharp
public static class SafeMath
{
    // Midpoint that does not overflow for any pair of ints.
    public static int Midpoint(int low, int high) => (int)(((long)low + high) / 2);

    // Average of any integer sequence without overflow.
    public static double Average<T>(IEnumerable<T> values) where T : IBinaryInteger<T>
    {
        var sum = BigInteger.Zero;
        var count = 0;
        foreach (var value in values) { sum += BigInteger.CreateChecked(value); count++; }
        return count == 0 ? throw new InvalidOperationException("Sequence is empty.") : (double)sum / count;
    }
}
```

</details>

## 2. 🟢 Money without a lost cent

**Task:** a `Money(decimal Amount, string Currency)` type: adding different currencies throws `InvalidOperationException`; `Split(parts)` divides the amount into parts whose sum equals the original.

<details><summary>Hint</summary>

Convert to cents, use `Math.DivRem`, hand out the remainder one cent at a time to the first parts.

</details>

<details><summary>Solution</summary>

```csharp
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money operator +(Money a, Money b) =>
        a.Currency == b.Currency
            ? a with { Amount = a.Amount + b.Amount }
            : throw new InvalidOperationException($"Cannot add {a.Currency} and {b.Currency}.");

    // Splits into parts whose sum is exactly the original amount.
    public Money[] Split(int parts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(parts, 1);
        var cents = checked((long)(Amount * 100));
        if (cents != Amount * 100) throw new InvalidOperationException("Amount has fractions of a cent.");
        var (each, rest) = Math.DivRem(cents, parts);
        var result = new Money[parts];
        for (var i = 0; i < parts; i++)
            result[i] = this with { Amount = (each + (i < Math.Abs(rest) ? Math.Sign(rest) : 0)) / 100m };
        return result;
    }
}
```

`10 EUR` in three parts is `3.34, 3.33, 3.33`.

</details>

## 3. 🟡 Approximate equality

**Task:** a generic `Approximately.Equal<T>(a, b, relative, absolute)` for `IFloatingPointIeee754<T>`: it handles `NaN`, infinities and values of any magnitude.

<details><summary>Hint</summary>

First `a == b`, then `T.IsFinite`, then compare the difference with `max(relative · max(|a|, |b|), absolute)`.

</details>

<details><summary>Solution</summary>

```csharp
public static class Approximately
{
    public static bool Equal<T>(T a, T b, T relative, T absolute) where T : IFloatingPointIeee754<T>
    {
        if (a == b) return true;                                    // covers equal infinities and ±0
        if (!T.IsFinite(a) || !T.IsFinite(b)) return false;         // NaN is never equal
        var difference = T.Abs(a - b);
        return difference <= T.Max(relative * T.Max(T.Abs(a), T.Abs(b)), absolute);
    }
}
```

</details>

## 4. 🟡 Mean and variance in one pass

**Task:** `Statistics.Calculate<T>(values)` for any `INumber<T>`, Welford's algorithm.

<details><summary>Hint</summary>

For each value update the mean by `delta / count` and the sum of squared deviations.

</details>

<details><summary>Solution</summary>

```csharp
public static class Statistics
{
    // Welford's algorithm: one pass, numerically stable.
    public static (double Mean, double Variance) Calculate<T>(IEnumerable<T> values) where T : INumber<T>
    {
        var count = 0;
        double mean = 0, m2 = 0;
        foreach (var item in values)
        {
            var x = double.CreateChecked(item);
            count++;
            var delta = x - mean;
            mean += delta / count;
            m2 += delta * (x - mean);
        }
        return count == 0 ? throw new InvalidOperationException("Sequence is empty.") : (mean, m2 / count);
    }
}
```

</details>

## 5. 🔴 Compensated summation

**Task:** `Summation.Sum(ReadOnlySpan<double>)` returns `2` for `[1e16, 1, 1, -1e16]`.

<details><summary>Hint</summary>

Neumaier's algorithm: on each addition remember the lost low part of the smaller term.

</details>

<details><summary>Solution</summary>

```csharp
public static class Summation
{
    // Compensated (Neumaier) summation keeps the low-order bits lost by each addition.
    public static double Sum(ReadOnlySpan<double> values)
    {
        double sum = 0, compensation = 0;
        foreach (var value in values)
        {
            var next = sum + value;
            compensation += Math.Abs(sum) >= Math.Abs(value) ? sum - next + value : value - next + sum;
            sum = next;
        }
        return sum + compensation;
    }
}
```

The plain `Sum()` gives a different result — a test checks that.

</details>

## 6. 🔴 A fraction

**Task:** an immutable `Fraction` type on `BigInteger`: reduction, the sign in the numerator, `+` and `*` through operator interfaces, `default(Fraction)` equals zero.

<details><summary>Hint</summary>

`BigInteger.GreatestCommonDivisor`; store the denominator so that zero means 1.

</details>

<details><summary>Solution</summary>

```csharp
public readonly struct Fraction : IEquatable<Fraction>,
    IAdditionOperators<Fraction, Fraction, Fraction>,
    IMultiplyOperators<Fraction, Fraction, Fraction>
{
    public BigInteger Numerator { get; }
    private readonly BigInteger _denominator;
    public BigInteger Denominator => _denominator.IsZero ? BigInteger.One : _denominator;  // default(Fraction) is 0/1

    public Fraction(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero) throw new DivideByZeroException();
        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator) * denominator.Sign;
        Numerator = numerator / divisor;
        _denominator = denominator / divisor;
    }

    public static Fraction operator +(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);

    public static Fraction operator *(Fraction a, Fraction b) =>
        new(a.Numerator * b.Numerator, a.Denominator * b.Denominator);

    public bool Equals(Fraction other) => Numerator == other.Numerator && Denominator == other.Denominator;
    public override bool Equals(object? obj) => obj is Fraction f && Equals(f);
    public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);
    public override string ToString() => $"{Numerator}/{Denominator}";
}
```

</details>
