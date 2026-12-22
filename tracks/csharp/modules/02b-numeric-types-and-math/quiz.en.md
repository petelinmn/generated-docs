---
title: "Quiz: .NET numbers and math reference"
lang: en
track: csharp
kind: module
doc: quiz
slug: 02b-numeric-types-and-math
part: 1
tags: [numeric-types, integer-overflow, floating-point, decimal, rounding]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: .NET numbers and math reference

🌐 [Русский](quiz.ru.md) · **English**

> Legend: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the code print?

```csharp
double sum = 0.1 + 0.2;
Console.WriteLine(sum == 0.3);
```

<details><summary>Answer</summary>

**`False`.** Binary fractions are approximate: the sum equals `0.30000000000000004`. → [Basics](basics.en.md#binary-arithmetic-float-and-double)

</details>

## 2. 🟢 Which type would you choose for an invoice amount?

- A. `float`
- B. `double`
- C. `decimal`
- D. `int` without stating the units

<details><summary>Answer</summary>

**C.** Decimal fractions are stored exactly. → [Basics](basics.en.md#decimal)

</details>

## 3. 🟢 What are `Math.Round(2.5)` and `Math.Round(3.5)`?

<details><summary>Answer</summary>

**2 and 4**: rounding is to even by default. → [Basics](basics.en.md#rounding-and-conversions)

</details>

## 4. 🟢 What are `Convert.ToInt32(2.5)` and `(int)-2.9`?

<details><summary>Answer</summary>

**2 and -2**: `Convert` rounds to even, a cast drops the fraction. → [Basics](basics.en.md#rounding-and-conversions)

</details>

## 5. 🟢 What does the code print?

```csharp
int max = int.MaxValue;
Console.WriteLine(unchecked(max + 1));
```

<details><summary>Answer</summary>

**`-2147483648`**: overflow wraps around. → [Basics](basics.en.md#overflow)

</details>

## 6. 🟡 What does `Math.Abs(int.MinValue)` return?

<details><summary>Answer</summary>

It throws `OverflowException`: there is no positive counterpart. → [Basics](basics.en.md#overflow)

</details>

## 7. 🟡 What does the code print?

```csharp
double[] a = [1.0, double.NaN];
Console.WriteLine($"{a.Max()} {a.Min()} {Math.Max(double.NaN, 1)}");
```

<details><summary>Answer</summary>

**`1 NaN NaN`.** LINQ treats `NaN` as the smallest. → [Advanced](advanced.en.md#special-double-values)

</details>

## 8. 🟡 What do `byte.CreateSaturating(300)` and `byte.CreateTruncating(300)` return?

<details><summary>Answer</summary>

**255 and 44.** → [Advanced](advanced.en.md#casts-what-gets-dropped)

</details>

## 9. 🟡 Which statements are true? (several answers)

- A. `(float)16_777_217` equals `16777216`
- B. `-0.0 == 0.0`
- C. `double.NaN == double.NaN`
- D. `1.10m == 1.1m`

<details><summary>Answer</summary>

**A, B, D.** `NaN` is not equal to itself with `==`. → [Advanced](advanced.en.md#precision-of-large-numbers)

</details>

## 10. 🟡 What is `1 << 33` for `int`?

<details><summary>Answer</summary>

**2**: the shift count is masked modulo 32. → [Advanced](advanced.en.md#bits-and-bytes)

</details>

## 11. 🔴 What does `(int)(0.29 * 100)` print?

<details><summary>Answer</summary>

**28**: the product is `28.999999999999996`, the fraction is dropped. → [Expert](expert.en.md#gotchas)

</details>

## 12. 🔴 `new[] { int.MaxValue, 1 }.Sum()` — what happens?

- A. `int.MinValue`
- B. `OverflowException`
- C. `2147483648`
- D. a compilation error

<details><summary>Answer</summary>

**B**: `Enumerable.Sum` checks for overflow, unlike ordinary addition. → [Expert](expert.en.md#overflow-in-sum-but-not-in-average)

</details>

## 13. 🔴 Why is `decimal` slower than `double`?

<details><summary>Answer</summary>

The arithmetic is done in software (96-bit integers and a scale), while `double` is computed by the processor. → [Expert](expert.en.md#cost)

</details>
