---
title: "Data representation: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Data representation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Why two's complement.** `-x` is obtained by inverting all bits and adding one; there is a single zero, and the adder does not distinguish signed from unsigned.

**Subnormal numbers** with a zero exponent fill the gap near zero at the cost of precision.

**UTF-8 self-synchronization:** continuation bytes start with `10`, so a character boundary can be found from any position.

## Reference

| Type | Bits | Range |
|---|---|---|
| int8 / uint8 | 8 | −128…127 / 0…255 |
| int16 / uint16 | 16 | −32768…32767 / 0…65535 |
| int32 / uint32 | 32 | ≈ ±2.1·10⁹ / 0…≈4.3·10⁹ |
| int64 / uint64 | 64 | ≈ ±9.2·10¹⁸ / 0…≈1.8·10¹⁹ |
| binary32 | 32 | ≈ 7 decimal digits |
| binary64 | 64 | ≈ 15–17 decimal digits |

| Code point range | UTF-8 bytes |
|---|---|
| U+0000–U+007F | `0xxxxxxx` |
| U+0080–U+07FF | `110xxxxx 10xxxxxx` |
| U+0800–U+FFFF | `1110xxxx 10xxxxxx 10xxxxxx` |
| U+10000–U+10FFFF | `11110xxx 10xxxxxx 10xxxxxx 10xxxxxx` |

## Gotchas

### NaN, infinities and negative zero

```python
inf, nan = float("inf"), float("nan")
print(nan == nan, inf - inf, -0.0 == 0.0, str(-0.0))
print(1e308 * 10, 2.0**53 == 2.0**53 + 1)
```

```text
False nan True -0.0
inf True
```

### Rounding

```python
print(round(0.5), round(1.5), round(2.5))
print(round(2.675, 2))
```

```text
0 2 2
2.67
```

`round` rounds halves to even, and `2.675` is actually slightly below what is written.

### The wrong encoding

```python
data = "привет".encode("utf-8")
print(len("привет"), len(data))
print(data.decode("cp1251"))
```

```text
6 12
РїСЂРёРІРµС‚
```

### Shifting and dividing negatives

```python
x = -8
print(x >> 1, (x & 0xFFFFFFFF) >> 1)      # arithmetic vs logical shift
print(-7 // 2, int(-7 / 2), -7 % 2)
```

```text
-4 2147483644
-4 -3 1
```

Python floors with `//`, C-family languages truncate toward zero.

## Trade-offs and alternatives

- **float or decimal:** the first is fast and in hardware, the second exact for decimal fractions.
- **UTF-8 or UTF-16:** UTF-8 is smaller for Latin text and markup and independent of byte order.
- **Narrow types:** save memory but raise overflow risk.

## Interview questions

**1. Why is `0.1 + 0.2 != 0.3`?**

<details><summary>Answer</summary>

All three are stored approximately, and the errors differ.

</details>

**2. How do you get `-x` in two's complement?**

<details><summary>Answer</summary>

Invert the bits and add 1.

</details>

**3. What is `-(-128)` in int8?**

<details><summary>Answer</summary>

−128 again: 128 does not fit.

</details>

**4. Up to which integer is double exact?**

<details><summary>Answer</summary>

All integers up to `2⁵³` in magnitude.

</details>

**5. What is a BOM?**

<details><summary>Answer</summary>

The U+FEFF mark at the start of a file; in UTF-16 it indicates byte order.

</details>

**6. How does a code point differ from a grapheme?**

<details><summary>Answer</summary>

One visible character may consist of several code points.

</details>

**7. How do you test for a power of two?**

<details><summary>Answer</summary>

`n > 0 and n & (n - 1) == 0`.

</details>

**8. Why network byte order?**

<details><summary>Answer</summary>

So that different machines read protocol fields the same way.

</details>

**9. Arithmetic vs logical shift?**

<details><summary>Answer</summary>

The first copies the sign bit, the second inserts zeros.

</details>

**10. Why is overflow a security risk?**

<details><summary>Answer</summary>

A length check can wrap around, leaving a buffer too small.

</details>

## Cheat sheet

| Operation | Expression |
|---|---|
| set bit k | `x \| (1 << k)` |
| clear | `x & ~(1 << k)` |
| test | `x >> k & 1` |
| toggle | `x ^ (1 << k)` |
| lowest set bit | `x & -x` |

## Related materials

- [Fenwick trees](../../../algorithms/modules/14-range-queries/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: decimal](https://docs.python.org/3/library/decimal.html)
- [Python: Unicode HOWTO](https://docs.python.org/3/howto/unicode.html)
- [RFC 3629: UTF-8](https://www.rfc-editor.org/rfc/rfc3629)
