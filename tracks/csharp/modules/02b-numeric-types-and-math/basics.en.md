---
title: ".NET numbers and math reference: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 02b-numeric-types-and-math
part: 1
tags: [numeric-types, integer-overflow, floating-point, decimal, rounding, parsing, random-numbers]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET numbers and math reference: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and variables](../02-types-and-variables/basics.en.md) — declaring variables, conversions · **Time:** ~2 h

[Module 02](../02-types-and-variables/overview.en.md) introduces types. This one is **everything about numbers**: which types exist, what happens on overflow, why `0.1 + 0.2 != 0.3`, how to round money, parse strings and get random numbers. Advanced topics (`BigInteger`, generic math, bits) are in the [advanced theory](advanced.en.md), internals and performance in the [expert theory](expert.en.md). Examples are in [code/Examples](code/Examples/Ex01_Types.cs), tests run with `dotnet test` in `code/`.

## Tool map

| Task | Tools |
|---|---|
| Integers | `byte`, `short`, `int`, `long`, `Int128`, `nint`, unsigned pairs |
| Fractions | `float`, `double`, `Half` (binary), `decimal` (decimal) |
| Huge and special | `BigInteger`, `Complex` |
| Overflow control | `checked`, `unchecked`, `CreateChecked`, `CreateSaturating` |
| Functions | `Math`, `MathF`, `BitOperations`, static methods of the types |
| Rounding | `Math.Round` with `MidpointRounding`, `Floor`, `Ceiling`, `Truncate` |
| String ↔ number | `Parse`, `TryParse`, `ToString`, `TryFormat`, `CultureInfo` |
| Random numbers | `Random`, `Random.Shared`, `RandomNumberGenerator` |

## Types and literals

```csharp
public static (int Decimal, int Hex, int Binary, long Big) Literals()
{
    int million = 1_000_000;          // digit separators
    int hex = 0xFF;                    // hexadecimal
    int binary = 0b1010_1010;          // binary
    long big = 9_000_000_000;          // does not fit in int, so the literal is long
    return (million, hex, binary, big);
}
```

A suffix selects the literal type:

```csharp
public static string Suffixes() => string.Join(",", new object[] { 1, 1u, 1L, 1UL, 1f, 1d, 1m }.Select(o => o.GetType().Name));
```

Result: `Int32,UInt32,Int64,UInt64,Single,Double,Decimal`.

| Type | Size | Range | When to use |
|---|---|---|---|
| `byte` / `sbyte` | 1 B | 0…255 / −128…127 | binary data |
| `short` / `ushort` | 2 B | ±32 767 / 0…65 535 | protocols, saving memory in arrays |
| `int` / `uint` | 4 B | ±2.1 bn / 0…4.3 bn | **the default** |
| `long` / `ulong` | 8 B | ±9.2·10¹⁸ | identifiers, counters, time |
| `Int128` / `UInt128` | 16 B | ±1.7·10³⁸ | cryptography, huge counters |
| `nint` / `nuint` | 8 B in a 64-bit process | platform-dependent | native interop |
| `float` / `double` | 4 / 8 B | 3.4·10³⁸ / 1.8·10³⁰⁸ | physics, graphics, statistics |
| `Half` | 2 B | up to 65 504 | machine learning, graphics |
| `decimal` | 16 B | 7.9·10²⁸, 28–29 digits | money |

Arithmetic on `byte` and `short` produces `int`:

```csharp
public static (string Type, int Value) ByteSum()
{
    byte x = 200, y = 100;
    var z = x + y;                     // byte + byte is int
    return (z.GetType().Name, z);
}
```

`200 + 100` is an `int` with value `300`; writing it back into a `byte` needs an explicit cast.

## Overflow

By default integer arithmetic is **not checked** and wraps around:

```csharp
public static (int Wrapped, int Negated) Wrap()
{
    int max = int.MaxValue, min = int.MinValue;
    return (unchecked(max + 1), unchecked(-min));    // both silently stay at int.MinValue
}
```

`int.MaxValue + 1` gives `int.MinValue`, and that is not an error. In a `checked` block or expression the same throws `OverflowException`:

```csharp
public static string Checked(int a, int b)
{
    try { return checked(a + b).ToString(); }
    catch (OverflowException) { return "overflow"; }
}
```

Some cases **always** throw, even without `checked`: `Math.Abs(int.MinValue)`, `int.MinValue / -1` and `int.MinValue % -1`:

```csharp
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
```

Division by zero depends on the type: `int` and `decimal` throw `DivideByZeroException`, while `double` and `float` give `Infinity` or `NaN` with no exception.

`Enumerable.Sum` checks for overflow, and `Average` accumulates the sum in a `long`:

```csharp
public static string LinqSum()
{
    try { return new[] { int.MaxValue, 1 }.Sum().ToString(); }
    catch (OverflowException) { return "overflow"; }    // Enumerable.Sum is checked
}

public static double Average() => new[] { int.MaxValue, int.MaxValue }.Average();  // accumulates in long
```

## Binary arithmetic: `float` and `double`

`double` stores a number in binary, where `0.1` is an infinite fraction:

```csharp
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
```

Result: `0.30000000000000004` and `False`; a thousand additions of `0.1` give `99.9999999999986` in `double`, `99.99905` in `float` and exactly `100.0` in `decimal`. So **`double` values are not compared with `==`**: compare with a tolerance.

```csharp
public static bool Close(double a, double b, double relative = 1e-9, double absolute = 1e-12) =>
    a == b || Math.Abs(a - b) <= Math.Max(relative * Math.Max(Math.Abs(a), Math.Abs(b)), absolute);
```

## `decimal`

`decimal` is decimal arithmetic: it stores `0.1` exactly and remembers the number of digits after the point.

```csharp
public static (string A, string Product, int Scale, bool Equal) Scale()
{
    decimal a = 1.10m, b = 1.1m;
    return (a.ToString(CultureInfo.InvariantCulture),                  // trailing zero is kept
            (a * b).ToString(CultureInfo.InvariantCulture),
            a.Scale,
            a == b);
}
```

`1.10m` prints as `1.10` and the product as `1.210`, although `1.10m == 1.1m`. `decimal` is more precise, but not infinitely:

```csharp
public static (string Third, string Back) Thirds()
{
    decimal third = 1m / 3m;
    return (third.ToString(CultureInfo.InvariantCulture), (third * 3m).ToString(CultureInfo.InvariantCulture));
}
```

`1m / 3m * 3m` gives `0.9999999999999999999999999999`. Rounding while dividing money loses cents:

```csharp
public static (decimal PerItem, decimal Total) Money()
{
    decimal perItem = decimal.Round(10m / 3, 2);     // 3.33
    return (perItem, perItem * 3);                    // 9.99: a cent is lost
}
```

`10 / 3` rounded to `3.33` and multiplied back by 3 gives `9.99`. Splitting an amount without losses is exercise 2.

## Rounding and conversions

`Math.Round` rounds **to even** by default (banker's rounding):

```csharp
public static double[] Modes(double value) =>
[
    Math.Round(value),                                        // to even (banker's)
    Math.Round(value, MidpointRounding.AwayFromZero),
    Math.Round(value, MidpointRounding.ToZero),
    Math.Round(value, MidpointRounding.ToPositiveInfinity),
    Math.Round(value, MidpointRounding.ToNegativeInfinity),
];
```

| Value | ToEven | AwayFromZero | ToZero | ToPositiveInfinity | ToNegativeInfinity |
|---|---|---|---|---|---|
| `2.5` | 2 | 3 | 2 | 3 | 2 |
| `-2.5` | -2 | -3 | -2 | -2 | -3 |

```csharp
public static (int Convert, int Cast, double Floor, double Truncate, double Ceiling) Conversions() =>
    (System.Convert.ToInt32(2.5), (int)-2.9, Math.Floor(-2.9), Math.Truncate(-2.9), Math.Ceiling(-2.9));
```

`Convert.ToInt32` rounds, an `(int)` cast drops the fraction. Integer division rounds toward zero, and the remainder takes the sign of the dividend:

```csharp
public static (int Quotient, int Remainder, int Shift, int UnsignedShift) NegativeDivision()
{
    int x = -7;
    return (x / 2, x % 2, x >> 1, x >>> 1);
}
```

Result: `(-3, -1, -4, 2147483644)`.

## Parsing and formatting

Text depends on the culture: in `de-DE` the decimal separator is a comma, while in the invariant culture a comma separates digit groups.

```csharp
public static (double German, double Invariant, bool Underscore) Cultures()
{
    var de = CultureInfo.GetCultureInfo("de-DE");
    return (double.Parse("1,5", de),
            double.Parse("1,000", CultureInfo.InvariantCulture),  // ',' is a group separator here
            int.TryParse("1_000", out _));                        // literals are not parsable text
}
```

Always pass a culture: `CultureInfo.InvariantCulture` for files and protocols, the user's culture for the UI. `TryParse` does not throw, `Parse` throws `FormatException` or `OverflowException`.

```csharp
public static (int Grouped, int Hex, int Binary) Styles() =>
    (int.Parse("1,000", NumberStyles.AllowThousands, CultureInfo.InvariantCulture),
     int.Parse("FF", NumberStyles.HexNumber),
     int.Parse("101", NumberStyles.BinaryNumber));
```

```csharp
public static string[] Formats()
{
    var inv = CultureInfo.InvariantCulture;
    return
    [
        255.ToString("X4", inv), 255.ToString("B", inv), 1234567.891.ToString("N2", inv),
        0.1234.ToString("P1", inv), 42.ToString("D5", inv), 1234.5.ToString("E2", inv),
    ];
}
```

In the invariant culture you get: `00FF`, `11111111`, `1,234,567.89`, `12.3 %`, `00042`, `1.23E+003`.

## Random numbers

```csharp
public static int[] Seeded(int seed)
{
    var random = new Random(seed);             // same seed, same sequence
    return [random.Next(100), random.Next(100), random.Next(100)];
}
```

`Random` with the same `seed` gives the same sequence — handy for tests and reproducing bugs. `Random.Shared` is a thread-safe shared instance.

```csharp
public static (int[] Shuffled, string[] Picked) Helpers(int seed)
{
    var random = new Random(seed);
    int[] deck = [1, 2, 3, 4, 5];
    random.Shuffle(deck);                                        // in place
    return (deck, random.GetItems(new[] { "a", "b" }, 4));       // with repetition
}
```

**`Random` is not suitable for passwords, tokens and keys** — use a cryptographic generator:

```csharp
public static (int Number, int HexLength, int TextLength) Secure() =>
    (RandomNumberGenerator.GetInt32(10),
     RandomNumberGenerator.GetHexString(8).Length,
     RandomNumberGenerator.GetString("ABCDEFGH23456789", 6).Length);
```

## What to choose

| You need | Take |
|---|---|
| integers in a normal range | `int`, `long` for identifiers |
| money and exact decimal fractions | `decimal` |
| physics, graphics, statistics | `double` |
| huge integers | `BigInteger` |
| to catch overflow | `checked` |
| a string from the outside world | `TryParse` with an explicit culture |
| a token or password | `RandomNumberGenerator` |

## Beginner mistakes

- **`double` for money.** Use `decimal`.
- **`a == b` for `double`.** Compare with a tolerance.
- **Silent `int` overflow** when multiplying large values.
- **`Parse` without a culture.** The same file is read differently on different machines.
- **`Math.Round` "rounds wrong".** It rounds to even; specify `MidpointRounding`.
- **`new Random()` for secrets.**

## Related materials

- Prerequisites: [02 · Types and variables](../02-types-and-variables/basics.en.md)
- Next: [advanced theory](advanced.en.md)
- Nearby: [02a · Strings and text](../02a-strings-and-text/basics.en.md) — formatting, [09a · Date and time](../09a-date-and-time/basics.en.md)
- Counterpart: [computer-architecture 01 · Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)

## Sources

- [Integral numeric types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)
- [Floating-point numeric types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types)
- [checked and unchecked](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/checked-and-unchecked)
- [Math.Round](https://learn.microsoft.com/dotnet/api/system.math.round)
- [Parsing numeric strings](https://learn.microsoft.com/dotnet/standard/base-types/parsing-numeric)
- [RandomNumberGenerator class](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator)
