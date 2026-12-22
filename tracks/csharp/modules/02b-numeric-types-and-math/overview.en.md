---
title: ".NET numbers and math reference"
lang: en
track: csharp
kind: module
doc: overview
slug: 02b-numeric-types-and-math
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [numeric-types, integer-overflow, floating-point, ieee-754, decimal, biginteger, generic-math, simd, rounding, parsing, random-numbers, bit-manipulation]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET numbers and math reference

🌐 [Русский](overview.ru.md) · **English**

## In short

Numbers are a source of the quietest bugs: overflow without an exception, `0.1 + 0.2 != 0.3`, a lost cent, parsing that depends on the culture. This module is a reference to all the numeric tools of .NET 11: types and literals, `checked` and casts, IEEE 754 and `decimal`, rounding, `BigInteger` and `Complex`, generic math, bits, parsing and formatting, random numbers, SIMD. The introductory explanation is in [module 02](../02-types-and-variables/overview.en.md).

## Key ideas

- Integer arithmetic is unchecked by default; `checked` turns checking on, and the `MinValue` cases always throw.
- `double` is binary and approximate: compare with a tolerance; count money in `decimal`.
- `Math.Round` rounds to even by default.
- A cast from `double` to an integer saturates, from an integer to a smaller one drops bits; `CreateChecked`/`CreateSaturating` make the intent explicit.
- Always parse and format with a culture.
- `INumber<T>` lets you write an algorithm once for all numeric types.
- `Random` is not for secrets; `TensorPrimitives` speeds up array operations several times.

## Minimal example

```csharp
decimal price = 10m / 3;
Console.WriteLine(decimal.Round(price, 2, MidpointRounding.AwayFromZero));   // 3.33
Console.WriteLine(0.1 + 0.2 == 0.3);                                        // False
int max = int.MaxValue;
Console.WriteLine(unchecked(max + 1));                                      // -2147483648
```

## When to use it and when not

- ✅ Choosing a numeric type, money calculations, investigating precision and overflow bugs, optimizing numeric loops, review and interviews.
- ❌ A first acquaintance with variables — start with [module 02](../02-types-and-variables/basics.en.md). How numbers work in hardware — [computer-architecture 01](../../../computer-architecture/modules/01-data-representation/overview.en.md).

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | types and literals, overflow, `double` and `decimal`, rounding, parsing and formatting, random numbers |
| [2. Advanced](advanced.en.md) | casts and saturation, `NaN` and `-0`, precision, `BigInteger`, `Complex`, generic math, bits and bytes |
| [3. Expert](expert.en.md) | IEEE 754 and `decimal` internals, SIMD, measurements, reference, gotchas, code review, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md): safe average, money, equality with tolerance, variance, compensated sum, fraction |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Types.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [02 · Types and variables](../02-types-and-variables/overview.en.md)
- Nearby: [02a · Strings and text](../02a-strings-and-text/overview.en.md), [12a · Span and memory](../12a-span-and-memory/overview.en.md), [19 · Performance](../19-performance/overview.en.md)
- Counterpart: [computer-architecture 01 · Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)
