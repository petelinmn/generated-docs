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
updated: 2026-12-08
---

# Data representation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic programming · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Digital logic](../../overview.en.md)

## Sources

- [Python: int.to_bytes](https://docs.python.org/3/library/stdtypes.html#int.to_bytes)
- [Python: Bitwise operations on integer types](https://docs.python.org/3/library/stdtypes.html#bitwise-operations-on-integer-types)
