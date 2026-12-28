---
title: "Memory hierarchy and caches: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Memory hierarchy and caches: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Splitting an address

The low bits are the offset within a line, the next ones the set index, the rest the tag.

For 64-byte lines and 64 sets:

| Address | Tag | Set | Offset in the line |
|---|---|---|---|
| `0x12345` | 18 | 13 | 5 |
| `0x13345` (64 × 64 bytes further) | 19 | 13 | 5 |

Both addresses compete for the same set and differ only in the tag.

## Conflict misses

Two addresses in one set evict each other in a direct-mapped cache although it is nearly empty.

A 4096-byte cache, alternating accesses to addresses 0 and 4096 (200 accesses), both mapping to set 0:

| Associativity | What happens | Hit rate |
|---|---|---|
| direct-mapped | each address evicts the other | 0% |
| 2-way | both lines fit into the set | 99% |

## Blocking

Processing a matrix in squares that fit in cache cuts misses sharply.

Transposing a 128 × 128 matrix of 4-byte numbers, a cache of 64 lines of 64 bytes, both arrays aligned to a line boundary:

| Order | Working set | Read misses | Write misses | Total |
|---|---|---|---|---|
| a whole row at a time | 128 destination lines per row, which do not fit | 1024 | 16,384 | 17,408 |
| 16 × 16 blocks | 16 source lines + 16 destination lines | 1024 | 1024 | 2048 |

## Writes

With write-back a modified line goes to memory on eviction, with write-through immediately. Modern data caches are usually write-back.

## Best practices

- Keep together data that is read together.
- Prefer contiguous arrays to pointer chains.
- Shrink hot structures: more elements per line.

## Common mistakes

- ❌ A stride that is a large power of two → ✅ lines map to the same sets.
- ❌ An object per element in a hot loop → ✅ an array of values.

## Comparison with other tracks

In C# an array of structs is contiguous, while an array of objects is an array of references.

## Related materials

- Next: [expert theory](expert.en.md)
- [C#: value and reference types](../../../csharp/modules/02-types-and-variables/overview.en.md)

## Sources

- [Python: array](https://docs.python.org/3/library/array.html)
- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
