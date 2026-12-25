---
title: "Data representation: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Data representation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic programming · **Time:** ~1 h

## What this module is about

The module opens the track: it explains how a computer stores numbers, text and floating-point values. Everything else, the processor, memory, caches, works over these bits. By the end of the module the reader can:

- write numbers in binary, octal and hexadecimal;
- explain two's complement and integer overflow;
- understand byte order and the structure of floating-point numbers;
- use bit flags.

## The model: bits without meaning

Memory and the processor operate on **bits** (0 or 1) and groups of 8 bits, **bytes**. A type is an agreement on how to read bits. The analogy is a note without a clef: the same signs are read differently. An unsigned integer is an ordinary binary record. For signed ones **two's complement** is used: the top bit has a negative weight (−128 for 8 bits) and addition works the same for signed and unsigned. A number takes a fixed number of bits so it **overflows**: after the maximum comes the minimum. A multi-byte number lies in memory in one of two **byte orders** (endianness). A floating-point number is stored by the IEEE 754 standard: a sign, an **exponent** and a **fraction** (mantissa).

```mermaid
flowchart LR
  B["bits 11100010"] --> U["unsigned: 226"]
  B --> S["signed (two's complement): -30"]
  B --> T["byte of a UTF-8 character"]
```

## Preparation

Ordinary Python 3.12 or newer is needed; the example runs with `python app.py`.

## Why it matters

The processor and memory know nothing about types. The same byte `0xE2` is 226, −30 or part of the `€` character depending on how it is read.

## Number bases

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

## Two's complement

The top bit has a negative weight: −128 in 8 bits. Addition is therefore the same for signed and unsigned numbers.

```python
def encode(x, bits=8):
    return format(x & ((1 << bits) - 1), f"0{bits}b")

def decode(s):
    value = int(s, 2)
    return value - (1 << len(s)) if s[0] == "1" else value

print(encode(5), encode(-5), encode(-128))
print(decode("11111011"), decode("01111111"))
```

```text
00000101 11111011 10000000
-5 127
```

## Overflow

In 32 bits the value after the maximum is the minimum. Python integers grow as needed, while C# and Java types are fixed.

```python
def wrap_int32(x):
    return (x + 2**31) % 2**32 - 2**31

print(wrap_int32(2**31 - 1 + 1))
print(2**31 - 1 + 1)                 # Python integers do not overflow
```

```text
-2147483648
2147483648
```

## Bit flags

```python
READ, WRITE, EXEC = 4, 2, 1
mode = READ | WRITE
print(mode, bool(mode & WRITE), bool(mode & EXEC))
mode &= ~WRITE
print(mode)
```

```text
6 True False
4
```

## Beginner mistakes

- ❌ Assuming `int` is unbounded in every language → ✅ check the type's range.
- ❌ Confusing a value with its notation → ✅ `0xff` and `255` are one number.
- ❌ Assuming a symmetric range → ✅ `int8` spans −128 to 127.

## A scenario: the same bits are read in different ways

Four experiments: the byte `0xE2` as an unsigned number, a signed number and part of a character in UTF-8; the byte order of a number in memory; splitting a floating-point number into sign, exponent and fraction; the reason for the inexact sum `0.1 + 0.2`.

`app.py`:

```python
import struct

# 1. one byte, three readings
byte = 0xE2
print("unsigned:", byte, "| signed:", struct.unpack("b", bytes([byte]))[0],
      "| part of the euro sign:", "\u20ac".encode("utf-8").hex(" "))

# 2. byte order: the same 32-bit number in memory
number = 0x12345678
print("little-endian:", struct.pack("<I", number).hex(" "), "| big-endian:", struct.pack(">I", number).hex(" "))

# 3. a float is sign, exponent and fraction
def float_bits(x):
    bits = format(struct.unpack(">I", struct.pack(">f", x))[0], "032b")
    return bits[0], bits[1:9], bits[9:]

for x in (1.0, -2.5, 0.1):
    sign, exponent, fraction = float_bits(x)
    print(f"{x:5} sign={sign} exponent={exponent} fraction={fraction}")

# 4. why 0.1 + 0.2 != 0.3
print(0.1 + 0.2 == 0.3, "|", 0.1 + 0.2, "| difference:", abs(0.1 + 0.2 - 0.3))
```

```text
unsigned: 226 | signed: -30 | part of the euro sign: e2 82 ac
little-endian: 78 56 34 12 | big-endian: 12 34 56 78
  1.0 sign=0 exponent=01111111 fraction=00000000000000000000000
 -2.5 sign=1 exponent=10000000 fraction=01000000000000000000000
  0.1 sign=0 exponent=01111011 fraction=10011001100110011001101
False | 0.30000000000000004 | difference: 5.551115123125783e-17
```

### Walkthrough

- The byte `0xE2` is 226 as unsigned, −30 as signed (the top bit has a negative weight) and the first byte of the three-byte record of the euro sign `e2 82 ac` in UTF-8: the meaning is given not by the bits but by how they are read.
- The number `0x12345678` lies in memory as `78 56 34 12` in “least significant byte first” order (little-endian, as x86 and ARM in the usual mode) and as `12 34 56 78` in network order (big-endian). Network protocols and files therefore state the order explicitly.
- A floating-point number is stored as a sign, an exponent (with a bias) and a fraction: `1.0` is a zero fraction and the exponent `01111111` (127 is the zero power of two), `-2.5` has sign 1. The fraction of `0.1` is a repeating pattern `1001 1001…` that is cut at the last bit (hence `…101` at the end): in binary decimal 0.1 is an infinite fraction.
- Because of the cut `0.1 + 0.2` equals `0.30000000000000004` and not 0.3 and the `==` comparison gives `False`; the difference is tiny (about 5.5·10⁻¹⁷). A tolerance is used for comparisons and integers or decimal types for money.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| counters, identifiers | integers of a suitable width | floating-point |
| money | integer cents or `Decimal` | `float` |
| a set of boolean features | bit flags | a separate field for each |
| data exchange between systems | an explicit byte order and format | copying a structure from memory |
| comparing floating-point values | a tolerance (`math.isclose`) | `==` |

Comparison with analogues: Python integers do not overflow while in [C#](../../../csharp/overview.en.md), [Go](../../../golang/overview.en.md) and [Rust](../../../rust/overview.en.md) the width is fixed and overflow gives different results: wrapping, a panic in a debug build or explicit methods. The same storage questions arise in [databases](../../../postgresql/overview.en.md): the choice of a column type decides size and precision. Text encodings and byte order in a network are covered in detail in the [networks](../../../networks/overview.en.md) track.

## Try it yourself

1. What is the byte `0xFF` as a signed number in two's complement?
2. Why does `0.1 + 0.2 == 0.3` give `False`?
3. What will `bool(mode & WRITE)` show after `mode &= ~WRITE`?

<details>
<summary>Answers</summary>

1. −1: all ones in two's complement is −1 (section “Two's complement”).
2. Decimal 0.1 in binary is an infinite fraction and has to be cut; the sum differs by about 5.5·10⁻¹⁷ (scenario).
3. `False`: the write flag is cleared (section “Bit flags”).

</details>

## Summary

- Bits have no meaning without a type: one byte is read in different ways.
- Two's complement: the top bit has a negative weight.
- Fixed-width integers overflow; Python does not.
- Byte order says which byte lies first; it is stated in exchange.
- Floating-point values are approximations: compare with a tolerance and keep money as integers.

**Next:** how logic is built from bits, gates, an adder and memory, is in [module 02](../02-digital-logic/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Digital logic](../../overview.en.md)

## Sources

- [Python: int.to_bytes](https://docs.python.org/3/library/stdtypes.html#int.to_bytes)
- [Python: Bitwise operations on integer types](https://docs.python.org/3/library/stdtypes.html#bitwise-operations-on-integer-types)
