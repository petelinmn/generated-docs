---
title: "String algorithms"
lang: en
track: algorithms
kind: module
doc: overview
slug: 13-string-algorithms
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# String algorithms

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

String algorithms search patterns in text, complete words and compare sequences. Their common idea is not to recompare what is already known about the string: for that they build prefix tables, hashes, trees and suffix arrays.

## Key ideas

- Naive search is `O(n·m)` in the worst case.
- The prefix function gives `O(n + m)` search (KMP).
- A rolling hash (Rabin–Karp) compares windows in `O(1)`.
- A trie stores shared prefixes once.
- Aho–Corasick searches many patterns in one pass.
- In Unicode, strings that look alike may differ.

## Minimal example

```python
def kmp_find_all(text, pattern):
    pi = [0] * len(pattern)
    for i in range(1, len(pattern)):
        k = pi[i - 1]
        while k and pattern[i] != pattern[k]:
            k = pi[k - 1]
        pi[i] = k + (pattern[i] == pattern[k])
    found, k = [], 0
    for i, ch in enumerate(text):          # the text index never moves back
        while k and ch != pattern[k]:
            k = pi[k - 1]
        k += ch == pattern[k]
        if k == len(pattern):
            found.append(i - k + 1)
            k = pi[k - 1]
    return found

print(kmp_find_all("abababacaba", "aba"))
```

```text
[0, 2, 4, 8]
```

## When to use and when not

- ✅ Repeated search, many patterns, autocomplete, sequence analysis.
- ✅ A stream you cannot rewind.
- ❌ Ordinary substring search: use the built-in `in` and `find`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | naive search, prefix function, KMP |
| [2. Advanced](advanced.en.md) | Rabin–Karp, trie, Aho–Corasick |
| [3. Expert](expert.en.md) | Z-function, suffix array, Unicode, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 13-string-algorithms level 5` |
| 6. Tests | not generated yet — `/learn algorithms 13-string-algorithms level 6` |

## Related materials

- Prerequisites: [03 · Hash tables](../03-stacks-queues-hash-tables/overview.en.md), [06 · Trees](../06-trees/overview.en.md)
- Next: [14 · Range queries and tries](../14-range-queries/overview.en.md)
- String comparison: [edit distance](../11-dynamic-programming/overview.en.md)
- Theory: [finite automata and regular languages](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)
- C#: [strings and text in .NET](../../../csharp/modules/02a-strings-and-text/overview.en.md)
