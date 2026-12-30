---
title: "Bit manipulation: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Bit manipulation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Python integers and loops · **Time:** ~1.5 h

## What this module is about

An order has many attributes: paid, packed, shipped. You can have a field for each, or one set of bits. By the end you set, check and clear bits and can read other people's code with masks.

## Preparation

Python 3.10+ (the `int.bit_count` method).

## The model: a row of switches

Every bit is a switch. A number is the position of the whole panel, and an operation changes the needed switches at once.

```mermaid
flowchart LR
  N["5 = 101"] --> B2["bit 2: on"]
  N --> B1["bit 1: off"]
  N --> B0["bit 0: on"]
```

| Operation | A result bit is 1 if | For flags |
|---|---|---|
| `a & b` | both are 1 | check |
| `a \| b` | at least one is 1 | set |
| `a ^ b` | exactly one is 1 | toggle |
| `x & ~mask` | — | clear |
| `x << k` | left shift | multiply by 2ᵏ |

## Flags

```python
flags = 0
PAID, PACKED, SHIPPED = 1 << 0, 1 << 1, 1 << 2
flags |= PAID
flags |= SHIPPED
print(flags, bin(flags))
print(bool(flags & PAID), bool(flags & PACKED))
flags &= ~SHIPPED
flags ^= PACKED
print(flags, format(flags, "03b"))
```

```text
5 0b101
True False
3 011
```

Walkthrough: `|=` turns a bit on, `&=` with the inversion turns off only it, `^=` toggles.

## Lowest-bit techniques

```python
for x in (12, 16, 0):
    print(x, x & (x - 1), x & -x, x.bit_count(), x.bit_length())
```

```text
12 8 4 2 4
16 0 16 1 5
0 0 0 0 0
```

12 = `1100`: `x & (x - 1)` gives `1000`, `x & -x` gives `0100`. A power of two has one bit, so `x > 0 and x & (x - 1) == 0` tests for a power of two.

## When to use

| Task | Bit mask | Alternative |
|---|---|---|
| several flags in a database or protocol | compact | separate fields are clearer in queries |
| a set of ≤ 64 elements | very fast | `set` for arbitrary values |
| access permissions | customary | `enum.Flag` gives names |

## Try it yourself

<details>
<summary>Run <code>flags | PAID</code> twice.</summary>

Nothing changes: union is idempotent.

</details>

<details>
<summary>And <code>flags ^ PAID</code> twice?</summary>

The original value comes back.

</details>

## Beginner mistakes

- ❌ `flags & SHIPPED == True` → ✅ `bool(flags & SHIPPED)`: the result is 4, not 1.
- ❌ `2 ^ 3` as a power → ✅ `2 ** 3`: `^` is XOR.
- ❌ `flags - SHIPPED` to clear → ✅ `& ~SHIPPED`.

## Summary

- A mask is `1 << i`.
- `|` sets, `&` checks, `& ~` clears, `^` toggles.
- `x & (x - 1)` removes the lowest bit.

**Next:** XOR problems and subsets — in [advanced theory](advanced.en.md).

## Related materials

- [Complexity](../01-complexity-analysis/basics.en.md)

## Sources

- [Python: bitwise operations](https://docs.python.org/3/library/stdtypes.html#bitwise-operations-on-integer-types)
