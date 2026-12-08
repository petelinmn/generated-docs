---
title: "Exercises: data representation"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: data representation

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Base conversion

**Task:** convert a non-negative number to a base from 2 to 16.

**Expected result:**

```text
FF 1010 0
```

<details><summary>Hint</summary>

Division remainders go right to left.

</details>

<details><summary>Solution</summary>

```python
def to_base(n, base):
    digits = "0123456789ABCDEF"
    out = ""
    while True:
        n, r = divmod(n, base)
        out = digits[r] + out
        if n == 0:
            return out

print(to_base(255, 16), to_base(10, 2), to_base(0, 8))
```

```text
FF 1010 0
```

Zero is a special case: the loop must run at least once.

</details>

## 2. 🟡 Your own UTF-8 encoder

**Task:** encode a single code point into bytes.

**Expected result:**

```text
True
```

<details><summary>Hint</summary>

The four ranges from the level 3 table.

</details>

<details><summary>Solution</summary>

```python
def utf8_encode(code):
    if code < 0x80:
        return bytes([code])
    if code < 0x800:
        return bytes([0xC0 | code >> 6, 0x80 | code & 0x3F])
    if code < 0x10000:
        return bytes([0xE0 | code >> 12, 0x80 | code >> 6 & 0x3F, 0x80 | code & 0x3F])
    return bytes([0xF0 | code >> 18, 0x80 | code >> 12 & 0x3F, 0x80 | code >> 6 & 0x3F, 0x80 | code & 0x3F])

print(all(utf8_encode(ord(c)) == c.encode() for c in "Aя€😀"))
```

```text
True
```

A real encoder also rejects surrogates U+D800–U+DFFF.

</details>

## 3. 🔴 Saturating addition

**Task:** addition that stops at the type boundary instead of wrapping.

**Expected result:**

```text
127 -128 2
```

<details><summary>Hint</summary>

Clamp between minimum and maximum.

</details>

<details><summary>Solution</summary>

```python
def add_saturating(a, b, bits=8):
    low, high = -(1 << bits - 1), (1 << bits - 1) - 1
    return max(low, min(high, a + b))

print(add_saturating(100, 100), add_saturating(-100, -100), add_saturating(5, -3))
```

```text
127 -128 2
```

Such arithmetic is used in audio and image processing.

</details>
