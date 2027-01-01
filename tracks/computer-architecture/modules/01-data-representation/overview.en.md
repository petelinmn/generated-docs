---
title: "Data representation"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 01-data-representation
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Data representation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Everything in a computer is bits. Convention gives them meaning: an unsigned or signed integer, a floating-point number, a text character. Knowing the conventions explains overflows, `0.1 + 0.2 != 0.3`, garbled text and differing byte order in files.

## Key ideas

- Hexadecimal is a compact view of binary: one digit per 4 bits.
- Signed integers use two's complement.
- Fixed width has limits and overflow.
- IEEE 754 numbers are sign, exponent and mantissa.
- Byte order must be agreed when exchanging data.
- Unicode assigns character numbers, UTF-8 their bytes.

## Minimal example

```python
n = 202
print(bin(n), oct(n), hex(n))
print(int("11001010", 2), int("ca", 16))
print(f"{n:08b}", f"{n:02X}")
```

```text
0b11001010 0o312 0xca
202 202
11001010 CA
```

## When to use and when not

- ✅ Binary formats, network protocols, reading dumps.
- ✅ Precision-sensitive arithmetic: money, error accumulation.
- ❌ No need to hand-encode what serialization libraries do.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | number bases, two's complement, bits |
| [2. Advanced](advanced.en.md) | floats, byte order, UTF-8 |
| [3. Expert](expert.en.md) | special values, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 01-data-representation level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 01-data-representation level 6` |

## Related materials

- Language types: [Python types and structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [02 · Digital logic](../02-digital-logic/overview.en.md)
- The same bits in cryptography: [cryptography basics](../../../cryptography/modules/01-crypto-basics/overview.en.md)
- Types and overflow in an analytical DBMS: [Data types and schema](../../../clickhouse/modules/02-data-types-and-schema/overview.en.md)
- C#: [strings and text in .NET](../../../csharp/modules/02a-strings-and-text/overview.en.md)
- Numbers: [02b · .NET numbers and math reference](../../../csharp/modules/02b-numeric-types-and-math/overview.en.md) — overflow, precision, `decimal`, rounding, generic math
- [06 · Data types (NumPy)](../../../numpy/modules/06-dtypes/overview.en.md)
