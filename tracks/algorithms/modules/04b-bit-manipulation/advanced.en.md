---
title: "Bit manipulation: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Bit manipulation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## XOR

```python
def single(values: list[int]) -> int:
    result = 0
    for v in values:
        result ^= v
    return result


print(single([4, 1, 2, 1, 2]))
```

```text
4
```

XOR is commutative and `a ^ a = 0`, so pairs vanish in any order. O(1) memory instead of a hash table.

Two single values are separated by any differing bit:

```python
def two_singles(values: list[int]) -> tuple[int, int]:
    both = 0
    for v in values:
        both ^= v
    bit = both & -both
    a = 0
    for v in values:
        if v & bit:
            a ^= v
    return tuple(sorted((a, both ^ a)))


print(two_singles([1, 2, 1, 3, 2, 5]))
```

```text
(3, 5)
```

## Enumerating subsets

```python
items = ["tea", "cup", "pot"]
for mask in range(1 << len(items)):
    print(format(mask, "03b"), [x for i, x in enumerate(items) if mask >> i & 1])
```

```text
000 []
001 ['tea']
010 ['cup']
011 ['tea', 'cup']
100 ['pot']
101 ['tea', 'pot']
110 ['cup', 'pot']
111 ['tea', 'cup', 'pot']
```

There are 2ⁿ subsets: about a million for n = 20, already a trillion for n = 40.

## Submasks of a mask

```python
def submasks(mask: int):
    sub = mask
    while sub:
        yield sub
        sub = (sub - 1) & mask
    yield 0


print([format(s, "04b") for s in submasks(0b1011)])
```

```text
['1011', '1010', '1001', '1000', '0011', '0010', '0001', '0000']
```

## Best practices

- Name bits with constants or `enum.Flag`.
- Put parentheses around bit expressions.
- Comment non-obvious tricks.

## Common mistakes

- ❌ Enumerating 2ⁿ for large n.
- ❌ The XOR trick when elements repeat three times.
- ❌ XOR swap instead of `a, b = b, a`.

## Comparison with other tracks

At the processor level these are [single instructions](../../../computer-architecture/modules/03-cpu-and-instructions/overview.en.md); a [Bloom filter](../15-probabilistic-structures/overview.en.md) is built on a bit array.

## Related materials

- [Backtracking](../12-backtracking/advanced.en.md)

## Sources

- [enum.Flag](https://docs.python.org/3/library/enum.html#enum.Flag)
