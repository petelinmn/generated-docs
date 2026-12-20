---
title: ".NET numbers and math reference: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 02b-numeric-types-and-math
part: 1
tags: [ieee-754, decimal, simd, tensor-primitives, performance, generic-math, interview-questions]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-20
---

# .NET numbers and math reference: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md), [computer-architecture 01](../../../computer-architecture/modules/01-data-representation/overview.en.md) · **Time:** ~3 h

How numbers sit in memory, SIMD, what operations cost; a `Math` reference; gotchas; code review; interview questions. Measurements: .NET 11.0.1, x64, Windows 11, Release.

## Under the hood

### Integers

Signed integers are stored in **two's complement**: the range of `int` is asymmetric (`MinValue` = −2 147 483 648, `MaxValue` = 2 147 483 647), so `-int.MinValue` does not fit into an `int`. Hence all the special cases of `MinValue`.

### `float` and `double`: IEEE 754

```mermaid
flowchart LR
  S["sign 1 bit"] --- E["exponent 11 bits"] --- M["mantissa 52 bits"]
```

For `double` the value is `±(1.mantissa) · 2^(exponent−1023)`. `float` is 1 + 8 + 23 bits, `Half` is 1 + 5 + 10. Special values: an all-ones exponent gives `Infinity` (mantissa 0) or `NaN`; all zeros give `±0` and denormalized numbers (`double.Epsilon` ≈ 4.9·10⁻³²⁴). To see the bits: `BitConverter.DoubleToInt64Bits(1.0)` is `3FF0000000000000` in hexadecimal.

### `decimal`

`decimal` is a 96-bit integer plus a separate **scale** from 0 to 28 (and a sign): the value equals `integer / 10^scale`. So `1.10m` and `1.1m` are equal but print differently.

```csharp
public static (int Scale, bool Negative, int Size) Bits()
{
    Span<int> parts = stackalloc int[4];
    decimal.GetBits(-1.10m, parts);                     // 96-bit integer + flags
    return ((parts[3] >> 16) & 0xFF, parts[3] < 0, sizeof(decimal));
}
```

The size is 16 bytes; there is no hardware support, everything is computed in software.

### `BigInteger`

An immutable struct: small values fit into the struct itself (adding `12345 + 12345` allocated nothing), large ones are kept in an array, and every operation creates a new array (multiplying two 1000-digit numbers takes 856 bytes).

## SIMD

A processor can handle several elements with one instruction. There are three levels of access:

| Level | What | When |
|---|---|---|
| `TensorPrimitives` (package `System.Numerics.Tensors`) | ready-made operations over `Span<T>` | **start here** |
| `Vector<T>` | a portable vector whose width depends on the processor | your own logic |
| `Vector128/256/512`, `System.Runtime.Intrinsics.X86`/`Arm` | specific instructions | critical sections |

```csharp
public static int SumVector(ReadOnlySpan<int> values)
{
    var accumulator = Vector<int>.Zero;
    var i = 0;
    for (; i <= values.Length - Vector<int>.Count; i += Vector<int>.Count)
        accumulator += new Vector<int>(values[i..]);

    var sum = Vector.Sum(accumulator);
    for (; i < values.Length; i++) sum += values[i];     // the tail
    return sum;
}
```

On the test machine `Vector<int>.Count` is 8 (256 bits), `Vector128` and `Vector256` are hardware-accelerated, `Vector512` is not. Do not forget the "tail": the elements that did not fill a vector.

```csharp
public static (float[] Sum, float Total, float Dot, float Max) Tensor()
{
    float[] a = [1, 2, 3], b = [4, 5, 6], destination = new float[3];
    TensorPrimitives.Add(a, b, destination);
    return (destination, TensorPrimitives.Sum<float>(a), TensorPrimitives.Dot<float>(a, b), TensorPrimitives.Max<float>(a));
}
```

## Cost

Measurements over 10 000 elements; runs differed by up to a factor of two, so look at the order of magnitude.

| Operation | Time | Allocated |
|---|---|---|
| summing `long` in a loop | 8–17 µs | 0 |
| summing `double` in a loop | 8–10 µs | 0 |
| summing `decimal` in a loop | 62–71 µs | 0 |
| multiply and add `decimal` | 93–282 µs | 0 |
| summing `float` in a loop / `TensorPrimitives.Sum` | 8–12 / 0.9–1.7 µs | 0 |
| `ints.Sum()` (LINQ) / `TensorPrimitives.Sum` | 2–2.6 / 0.7–0.9 µs | 0 |

Single operations (per call):

| Operation | Time | Allocated |
|---|---|---|
| `int.Parse` / `double.Parse` / `decimal.Parse` | 23–36 / 120–160 / 120 ns | 0 |
| `int.ToString` / `TryFormat` into a `Span` | 24–116 / 9–16 ns | 40 B / 0 |
| `Random.Next` / `Random.Shared.Next` | 9–11 / 8–17 ns | 0 |
| `RandomNumberGenerator.GetInt32` | 105–147 ns | 0 |
| `Math.Pow(x, 2)` / `x * x` | 24 / 5 ns | 0 |

Conclusions: `decimal` is several times slower than `double` (use it where decimal precision is needed), vectorized operations are several times faster than loops, and `TryFormat` allocates nothing.

## Reference

### `Math` and `MathF`

| Group | Methods |
|---|---|
| Rounding | `Round`, `Floor`, `Ceiling`, `Truncate` |
| Clamping and sign | `Clamp` (throws if min > max), `Abs`, `Sign`, `Min`, `Max` |
| Powers and roots | `Pow`, `Sqrt`, `Cbrt`, `Exp`, `Log`, `Log2`, `Log10`, `ILogB` |
| Trigonometry | `Sin`, `Cos`, `Tan`, `Atan2`, hyperbolic, `SinCos` |
| Integer | `DivRem`, `BigMul` |
| Precision | `FusedMultiplyAdd`, `BitIncrement`, `BitDecrement`, `IEEERemainder`, `ReciprocalEstimate` |

`double.RootN`, `double.Hypot`, `int.IsOddInteger` are methods from the generic math interfaces.

### `System.Numerics` interfaces

| Interface | What it gives |
|---|---|
| `INumber<T>` | operators, comparison, `Zero`, `One`, `CreateChecked/Saturating/Truncating` |
| `IBinaryInteger<T>` | bits, `PopCount`, shifts |
| `IFloatingPoint<T>`, `IFloatingPointIeee754<T>` | rounding, `NaN`, `Infinity`, `Epsilon` |
| `IAdditionOperators<,,>` and other operator interfaces | a minimal constraint for your own types |
| `IParsable<T>`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>` | parsing |

### Conversion modes

| Way | Out-of-range value |
|---|---|
| `(T)x` from an integer, `unchecked` | drops the high bits |
| `(T)x` from floating point, `unchecked` | saturates, `NaN` → 0 |
| `checked((T)x)`, `CreateChecked`, `Convert.ToXxx` | `OverflowException` |
| `CreateSaturating` | range boundaries |
| `CreateTruncating` | drops bits |

## Gotchas

### `(int)(amount * 100)`

```csharp
Console.WriteLine((int)(0.29 * 100));   // 28
Console.WriteLine((int)(1.15 * 100));   // 114
```

`0.29 * 100` is `28.999999999999996`, and the cast drops the fraction.

### `Math.Round(1.005, 2)`

For `double` you get `1`, because `1.005` is stored as a slightly smaller number; for `decimal` it is `1.00` by default (to even) and `1.01` with `AwayFromZero`.

### LINQ `Max` and `Math.Max` disagree

`Math.Max(double.NaN, 1)` is `NaN`, while `new[] { 1.0, double.NaN }.Max()` is `1`.

### Overflow in `Sum`, but not in `Average`

`new[] { int.MaxValue, 1 }.Sum()` throws `OverflowException`, while `Average` of two `int.MaxValue` returns `2147483647`.

### `Math.Clamp` with swapped bounds

`Math.Clamp(1, 10, 0)` throws `ArgumentException` (`'10' cannot be greater than 0.`) instead of swapping the bounds.

### The shift count is masked

`1 << 33` equals `2`, not `0`: only the low 5 bits of the count are used (6 for `long`).

## Code review checklist

1. Money is in `decimal`, the rounding rule is explicit.
2. No `==` or `!=` for `float`/`double`; `NaN` is checked with `IsNaN`.
3. Parsing and formatting pass a culture.
4. Arithmetic on external data is `checked` where overflow is possible.
5. No `Random` for secrets.
6. Casts from a larger type to a smaller one are deliberate (`CreateChecked` instead of silent truncation).
7. Hot loops over arrays: is there a ready-made vectorized operation?

### Review example

Task: compute an invoice total and check the payment.

```csharp
static class Invoice
{
    public static double Total(double[] prices, int[] counts) { double sum = 0; for (var i = 0; i < prices.Length; i++) sum += prices[i] * counts[i]; return Math.Round(sum, 2); }
    public static bool IsPaid(double paid, double total) => paid == total;
    public static int Cents(double amount) => (int)(amount * 100);
}
```

Reviewer comments (verified by running):

1. **`double` for money.** `Total([1.005], [1])` returned `1`, expected `1.01`.
2. **`==` for floating point.** `IsPaid(0.1 + 0.2, 0.3)` is `False`.
3. **Truncation instead of rounding.** `Cents(0.29)` is `28`, `Cents(1.15)` is `114`.
4. **An overpayment does not count as paid** because of `==`.
5. **`int` for cents** overflows on large amounts.

The fixed code:

```csharp
static class Invoice
{
    public static decimal Total(decimal[] prices, int[] counts) { decimal sum = 0; for (var i = 0; i < prices.Length; i++) sum += prices[i] * counts[i]; return Math.Round(sum, 2, MidpointRounding.AwayFromZero); }
    public static bool IsPaid(decimal paid, decimal total) => paid >= total;
    public static long Cents(decimal amount) => checked((long)Math.Round(amount * 100, MidpointRounding.AwayFromZero));
}
```

Check: `Total` is `1.01`, `IsPaid(0.1m + 0.2m, 0.3m)` is `True`, `Cents` gives `29` and `115`.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| `decimal` vs `double` | exact decimal fractions | several times slower, smaller range |
| integer cents (`long`) vs `decimal` | fast, no rounding on addition | easy to mix up units, needs a wrapper type |
| `checked` project-wide (`<CheckForOverflowUnderflow>`) | catches errors everywhere | hashes and bit tricks need `unchecked` |
| `TensorPrimitives` vs loops | fast and simple | a separate package; only the supported operations |
| `BigInteger` vs `Int128` | no limit | allocations and slower |

## Interview questions

<details>
<summary>1. Why is `0.1 + 0.2 != 0.3`?</summary>

`0.1`, `0.2` and `0.3` are infinite in binary and stored approximately; the errors do not match. Compare with a tolerance or use `decimal`.

</details>

<details>
<summary>2. How does `decimal` differ from `double`?</summary>

`decimal` is a 96-bit integer with a decimal scale: exact decimal fractions, 28–29 digits, software arithmetic. `double` is IEEE 754 with a binary mantissa: hardware, larger range, less decimal precision.

</details>

<details>
<summary>3. What does `int.MaxValue + 1` return?</summary>

In `unchecked` (the default) — `int.MinValue`; in `checked` — `OverflowException`. For a constant the compiler reports an error.

</details>

<details>
<summary>4. Why does `Math.Abs(int.MinValue)` throw? (trick question)</summary>

The range of `int` is asymmetric: there is no positive counterpart of `MinValue`. `MinValue / -1` and `MinValue % -1` behave the same, even without `checked`.

</details>

<details>
<summary>5. What is banker's rounding?</summary>

A half is rounded to the nearest even number: `2.5` → `2`, `3.5` → `4`. It is the default mode of `Math.Round`; it does not accumulate bias over large volumes.

</details>

<details>
<summary>6. How do you check that a value is `NaN`?</summary>

`double.IsNaN(x)`. `x == double.NaN` is always `False`.

</details>

<details>
<summary>7. Where is precision lost in `long` → `double`?</summary>

`double` holds 53 significant bits: not every integer above 2⁵³ is representable.

</details>

<details>
<summary>8. What is generic math?</summary>

`INumber<T>` and other interfaces with static abstract members that let you write an algorithm once for all numeric types.

</details>

<details>
<summary>9. What does `(byte)300` return?</summary>

`44` (the high bits are dropped) in `unchecked`; an exception in `checked`. And `(byte)300.7` from a `double` saturates to `255`.

</details>

<details>
<summary>10. How do you get a random token?</summary>

`RandomNumberGenerator.GetHexString` or `GetString`; `Random` is predictable.

</details>

<details>
<summary>11. Which is faster: `x * x` or `Math.Pow(x, 2)`?</summary>

`x * x`: 5 ns vs 24 in the measurement.

</details>

<details>
<summary>12. How do you sum `float` values without accumulating error?</summary>

Accumulate in a `double`, use compensated summation (Kahan, Neumaier) or sort by ascending magnitude.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a safe midpoint | `low + (high - low) / 2` |
| money | `decimal`, `Math.Round(x, 2, MidpointRounding.AwayFromZero)` |
| `double` equality | a tolerance |
| catch overflow | `checked(...)` |
| from any number to `T` | `T.CreateChecked(x)` |
| a token | `RandomNumberGenerator.GetHexString(32)` |
| a fast array sum | `TensorPrimitives.Sum` |
| parsing from a file | `TryParse(…, CultureInfo.InvariantCulture, out …)` |

## Related materials

- Back: [advanced theory](advanced.en.md)
- Self-check: [quiz](quiz.en.md), [exercises](exercises.en.md)
- Nearby: [19 · Performance](../19-performance/expert.en.md), [12a · Span and memory](../12a-span-and-memory/expert.en.md), [computer-architecture 01](../../../computer-architecture/modules/01-data-representation/overview.en.md)

## Sources

- [IEEE 754 binary formats in .NET](https://learn.microsoft.com/dotnet/api/system.double)
- [Decimal struct](https://learn.microsoft.com/dotnet/api/system.decimal)
- [SIMD-accelerated types](https://learn.microsoft.com/dotnet/standard/simd)
- [TensorPrimitives class](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensorprimitives)
- [Math class](https://learn.microsoft.com/dotnet/api/system.math)
