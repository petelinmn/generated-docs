---
title: ".NET numbers and math reference: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 02b-numeric-types-and-math
part: 1
tags: [floating-point, integer-overflow, decimal, biginteger, generic-math, bit-manipulation, parsing]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET numbers and math reference: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [05 · Interfaces, structs, records](../05-interfaces-structs-records/overview.en.md) · **Time:** ~3 h

Here: casts and saturation, special `double` values, precision of large numbers, `BigInteger` and `Complex`, generic math, your own numeric types, bits and bytes. Examples are in [code/Examples](code/Examples/Ex06_BigAndComplex.cs).

## Casts: what gets dropped

Casts behave differently depending on the types:

```csharp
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
```

Result: `(2147483647, 0, 0, 255, 44)`. Floating-point → integer **saturates** (the range boundary is taken, `NaN` becomes `0`), while integer → integer drops the high bits: `(byte)300` is `44`. In `checked` both cases throw `OverflowException`. Saturation is guaranteed since .NET 9 (x86/x64, `int`/`long`), for `byte`, `short` and `char` since .NET 11 ([details](expert.en.md#floating-point-to-integer)).

In generic code the same is spelled out explicitly:

```csharp
public static (byte Saturating, byte Truncating, string Checked) Create(int value)
{
    string checkedResult;
    try { checkedResult = byte.CreateChecked(value).ToString(); }
    catch (OverflowException) { checkedResult = "overflow"; }
    return (byte.CreateSaturating(value), byte.CreateTruncating(value), checkedResult);
}
```

For `300`: `CreateSaturating` gives `255`, `CreateTruncating` gives `44`, `CreateChecked` throws.

## Special `double` values

```csharp
public static (bool Operator, bool Method, double MathMax, double LinqMax, double LinqMin) NaN()
{
    double[] values = [1.0, double.NaN];
    double nan = double.NaN;
    return (nan == double.NaN, nan.Equals(double.NaN), Math.Max(nan, 1), values.Max(), values.Min());
}
```

Result: `(False, True, NaN, 1, NaN)`. `NaN` is not equal even to itself with `==`, but `Equals` says "equal" so that dictionaries and `HashSet` work. `Math.Max` returns `NaN`, while `Enumerable.Max` returns `1`: LINQ treats `NaN` as smaller than any number (which is why `Min` returns `NaN`). `Array.Sort` puts `NaN` first.

```csharp
public static (bool Equal, double Reciprocal, string Rounded) NegativeZero()
{
    double negativeZero = -0.0;
    return (negativeZero == 0.0, 1 / negativeZero, Math.Round(-0.4).ToString());
}
```

`-0.0 == 0.0`, but `1 / -0.0` is `-Infinity`, and `Math.Round(-0.4)` prints as `-0`.

## Precision of large numbers

```csharp
public static (float FromInt, double FromLong, double Ulp) Precision()
{
    int odd = 16_777_217;                            // 2^24 + 1
    long big = 9_007_199_254_740_993;                // 2^53 + 1
    return (odd, big, Math.BitIncrement(1.0) - 1.0); // gap between 1.0 and the next double
}
```

`float` represents integers exactly only up to 2²⁴, `double` up to 2⁵³: `(float)16_777_217` equals `16777216`. An implicit `long` → `double` conversion is legal but can change the value. The distance between `1.0` and the next `double` is 2⁻⁵², and it grows with the number.

So summing long lists of numbers of different magnitude accumulates error; compensated summation is exercise 5.

## `BigInteger` and `Complex`

```csharp
public static BigInteger Factorial(int n)
{
    BigInteger result = 1;                  // immutable: every operation creates a new value
    for (var i = 2; i <= n; i++) result *= i;
    return result;
}
```

`BigInteger` does not overflow, is limited only by memory and is **immutable**: every operation creates a new value. For modular exponentiation there is `ModPow`, which builds no huge intermediate numbers:

```csharp
public static (string Power, BigInteger Remainder) BigValues() =>
    (BigInteger.Pow(2, 100).ToString(),
     BigInteger.ModPow(3, 200, 1000));        // modular exponent without huge intermediates
```

```csharp
public static (double Imaginary, double Magnitude, bool NearMinusOne) ComplexNumbers()
{
    var i = Complex.Sqrt(-1);
    var euler = Complex.Exp(new Complex(0, Math.PI));          // e^(i*pi) = -1
    return (i.Imaginary, new Complex(3, 4).Magnitude, Complex.Abs(euler - new Complex(-1, 0)) < 1e-12);
}
```

## Generic math

Since C# 11 interfaces can declare **static abstract** members, including operators. `INumber<T>`, `IFloatingPoint<T>` and other `System.Numerics` interfaces are built on this: one method sums `int`, `double` and `decimal`.

```csharp
public static T Sum<T>(ReadOnlySpan<T> values) where T : INumber<T>
{
    var sum = T.Zero;
    foreach (var value in values) sum += value;
    return sum;
}

public static double Mean<T>(ReadOnlySpan<T> values) where T : INumber<T> =>
    double.CreateChecked(Sum(values)) / values.Length;
```

`T.Zero` and `+=` come from `T` itself; `double.CreateChecked` converts the result. Your own type joins the same code by implementing the needed interfaces:

```csharp
public readonly record struct Meters(double Value) :
    IAdditionOperators<Meters, Meters, Meters>,
    IAdditiveIdentity<Meters, Meters>
{
    public static Meters AdditiveIdentity => new(0);
    public static Meters operator +(Meters a, Meters b) => new(a.Value + b.Value);
}

public static T Total<T>(ReadOnlySpan<T> values)
    where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
{
    var sum = T.AdditiveIdentity;
    foreach (var value in values) sum += value;
    return sum;
}
```

Your type can also declare a `checked` version of an operator — it is called in a `checked` context:

```csharp
public readonly record struct Cents(int Value)
{
    public static Cents operator +(Cents a, Cents b) => new(a.Value + b.Value);
    public static Cents operator checked +(Cents a, Cents b) => new(checked(a.Value + b.Value));
}
```

## Bits and bytes

```csharp
public static int[] Operations() =>
[
    BitOperations.PopCount(0xFFu),                  // number of set bits
    BitOperations.Log2(1024u),
    (int)BitOperations.RoundUpToPowerOf2(100u),
    BitOperations.TrailingZeroCount(8),
    BitOperations.LeadingZeroCount(1u),
    (int)BitOperations.RotateLeft(0x80000001u, 1),
];
```

Result: `[8, 10, 128, 3, 31, 3]`.

```csharp
[Flags] public enum Access { None = 0, Read = 1, Write = 2, Delete = 4 }

public static (string Text, bool CanWrite, int Count) Flags()
{
    var access = Access.Read | Access.Write;
    access &= ~Access.Delete;
    return (access.ToString(), access.HasFlag(Access.Write), BitOperations.PopCount((uint)access));
}
```

The shift count is **masked** by the type width: `1 << 32` equals `1`, not `0`:

```csharp
public static (int By32, int By33, long By64) Shifts()
{
    int one = 1; long wide = 1; int count32 = 32, count33 = 33, count64 = 64;
    return (one << count32, one << count33, wide << count64);   // the count is masked
}
```

Specify byte order explicitly when writing to the network or a file:

```csharp
public static (string Little, string Big) Endianness()
{
    Span<byte> little = stackalloc byte[4], big = stackalloc byte[4];
    BinaryPrimitives.WriteInt32LittleEndian(little, 1);
    BinaryPrimitives.WriteInt32BigEndian(big, 1);
    return (Convert.ToHexString(little), Convert.ToHexString(big));
}
```

## Buffers without allocations

`TryFormat` and parsing from `Span<char>` create no strings; the `ISpanFormattable`, `ISpanParsable<T>` and `IUtf8SpanParsable<T>` interfaces do the same in generic code:

```csharp
public static string SpanRoundTrip(int value)
{
    Span<char> buffer = stackalloc char[16];
    value.TryFormat(buffer, out var written, default, CultureInfo.InvariantCulture);
    return int.Parse(buffer[..written], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
}
```

## Best practices

- Money is `decimal` with an explicit rounding rule; decide where exactly you round.
- Input from users and files: `TryParse` with an explicit culture and `NumberStyles`.
- Compare `double` with a tolerance that fits the magnitude of the values.
- Check indexes and lengths from external data in `checked`.
- Do not rely on wrapping as a "feature" unless it is a hash function: then write `unchecked` explicitly.
- Write library code that works with various numbers through `INumber<T>`.

## Common mistakes

| Mistake | Consequence | Fix |
|---|---|---|
| `(a + b) / 2` for large `int` | a negative result | `a + (b - a) / 2` or go through `long` |
| `if (total == expected)` for `double` | occasional "not equal" | a tolerance |
| `(int)(amount * 100)` | `0.29 * 100` gives `28` | `decimal` and `Math.Round` |
| `value != double.NaN` | always true | `double.IsNaN(value)` |
| `(float)long` "to save memory" | loss of precision | `double` or integers |
| number strings without a culture | broken parsing on another locale | `InvariantCulture` |

## Related materials

- Back: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Nearby: [12a · Span and memory](../12a-span-and-memory/overview.en.md), [05 · Interfaces, structs, records](../05-interfaces-structs-records/advanced.en.md), [19 · Performance](../19-performance/overview.en.md)

## Sources

- [Generic math](https://learn.microsoft.com/dotnet/standard/generics/math)
- [Static abstract members in interfaces](https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/static-virtual-interface-members)
- [BigInteger struct](https://learn.microsoft.com/dotnet/api/system.numerics.biginteger)
- [BitOperations class](https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations)
- [BinaryPrimitives class](https://learn.microsoft.com/dotnet/api/system.buffers.binary.binaryprimitives)
