---
title: "String algorithms: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# String algorithms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [complexity analysis](../01-complexity-analysis/basics.en.md) · **Time:** ~1 h

## What this module is about

[Complexity analysis](../01-complexity-analysis/basics.en.md) showed that `O(n · m)` on long data hurts. Searching for a pattern in a text is a frequent operation: logs, editors, virus signatures, genomes. By the end of the module the reader can:

- estimate the cost of naive substring search and find its worst input;
- build the prefix function and explain how KMP avoids moving back in the text;
- choose between built-in string methods and a custom algorithm.

## The model: reading with a bookmark

A person looks for a word in a book. The naive way: after every mismatch start over from the next letter. The smart way: if `abac` already matched and the rest did not, the part `a` is already read and need not be read again. The **prefix function** `pi[i]` is the length of the longest proper prefix of the string `s[:i+1]` that is also its suffix; it hints to which pattern position to fall back on a mismatch. A **substring** is a contiguous fragment of a string; a **pattern** is the substring being searched for.

```mermaid
flowchart LR
  A["text: a a a a b"] --> B["pattern: a a b"]
  B --> C{"mismatch?"}
  C -- yes --> D["pi[k-1]: fall back in the pattern"]
  C -- no --> E["advance in both"]
```

## Why it matters

Log search, editors, antivirus signatures, genomes — all need to find patterns in long strings.

## Naive search

Try every position. On adversarial strings this is almost `n·m` comparisons.

```python
def naive_find(text, pattern):
    comparisons = 0
    for i in range(len(text) - len(pattern) + 1):
        for j, ch in enumerate(pattern):
            comparisons += 1
            if text[i + j] != ch:
                break
        else:
            return i, comparisons
    return -1, comparisons

print(naive_find("a" * 1000 + "b", "a" * 100 + "b"))
```

```text
(900, 91001)
```

## Prefix function

`pi[i]` is the length of the longest proper prefix that is also a suffix of `s[:i+1]`. It tells where to fall back on a mismatch.

```python
def prefix_function(s):
    pi = [0] * len(s)                    # longest proper prefix that is also a suffix of s[:i+1]
    for i in range(1, len(s)):
        k = pi[i - 1]
        while k and s[i] != s[k]:
            k = pi[k - 1]
        pi[i] = k + (s[i] == s[k])
    return pi

print(prefix_function("abacaba"))
```

```text
[0, 0, 1, 0, 1, 2, 3]
```

## Built-in tools

```python
text = "to be or not to be"
print(text.find("be"), text.rfind("be"), text.count("be"), "not" in text)
```

```text
3 16 2 True
```

## A scenario: searching for a signature in a log

The worst input for naive search is a text of nearly identical characters and a similar pattern. The Knuth–Morris–Pratt algorithm (KMP) uses the prefix function of the pattern to never move back in the text.

```python
def naive_find(text, pattern):
    comparisons = 0
    for i in range(len(text) - len(pattern) + 1):
        for j, ch in enumerate(pattern):
            comparisons += 1
            if text[i + j] != ch:
                break
        else:
            return i, comparisons
    return -1, comparisons

def prefix_function(s):
    pi = [0] * len(s)
    for i in range(1, len(s)):
        k = pi[i - 1]
        while k and s[i] != s[k]:
            k = pi[k - 1]
        pi[i] = k + (s[i] == s[k])
    return pi

def kmp_find(text, pattern):
    pi, k, comparisons = prefix_function(pattern), 0, 0
    for i, ch in enumerate(text):
        while k:
            comparisons += 1
            if ch == pattern[k]:
                break
            k = pi[k - 1]                 # fall back, never move left in the text
        else:
            comparisons += 1
        if ch == pattern[k]:
            k += 1
        if k == len(pattern):
            return i - k + 1, comparisons
    return -1, comparisons

text, pattern = "a" * 1000 + "b", "a" * 100 + "b"
print("naive:", naive_find(text, pattern))
print("kmp:  ", kmp_find(text, pattern))
print("same answer as str.find:", text.find(pattern))

# Overlapping occurrences: count() skips them
print("aaaa".count("aa"), [i for i in range(3) if "aaaa".startswith("aa", i)])
```

```text
naive: (900, 91001)
kmp:   (900, 1901)
same answer as str.find: 900
2 [0, 1, 2]
```

### Walkthrough

- Naive search found the pattern at position 900 with 91,001 comparisons: at each of the 900 positions it goes through almost the whole pattern before meeting `b`. The complexity is `O(n · m)`.
- KMP found the same position with 1,901 comparisons, that is about `n + m` (1001 + 101 characters) instead of 91,001. The text pointer only grows and on a mismatch the pattern is "shifted" through `pi`: the longest proper prefix equal to a suffix of the already matched part stays matched.
- Built-in `str.find` gives the same position. In practice it is the one to use: it is written in C and is faster than hand-written code; KMP is needed for understanding, for character streams and for tasks where the method is unavailable.
- `count("aa")` in `"aaaa"` gives 2 while there are three occurrence positions (0, 1, 2): `count` does not count overlapping occurrences.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| find a substring in a string in Python | `in`, `str.find` | custom KMP |
| a character stream, no going back | KMP | naive search with going back |
| many patterns at once | Aho–Corasick | KMP for each |
| patterns with wildcards | regular expressions (`re`) | `find` |
| typos, approximate match | Levenshtein distance (DP, [module 11](../11-dynamic-programming/basics.en.md)) | exact search |

Comparison with analogues: Naive search is `O(n · m)` in the worst case and KMP is `O(n + m)`; Boyer–Moore is often faster on real text thanks to skips; Rabin–Karp uses hashes ([module 03](../03-stacks-queues-hash-tables/basics.en.md)) and suits many patterns. Built-in `str.find` is optimised in C. See the [advanced theory](advanced.en.md).

## Try it yourself

1. What is `prefix_function("aaaa")` and why?
2. How many comparisons does naive search make for `"b"` in `"a" * 1000 + "b"`?
3. How to find all (including overlapping) occurrences with `str.find`?

<details>
<summary>Answers</summary>

1. `[0, 1, 2, 3]`: for every prefix of length `k` the longest proper prefix equal to a suffix has length `k - 1`.
2. 1001: a one-character pattern is compared once at every position and `b` is found at the last one.
3. A loop: `i = text.find(p)`; while `i != -1`, record `i` and search again with `text.find(p, i + 1)`.

</details>

## Beginner mistakes

- ❌ Writing your own search instead of `in` → ✅ the built-in C code is almost always faster.
- ❌ Building a string character by character in a loop → ✅ a list and `join`.
- ❌ Assuming `count` finds overlapping occurrences → ✅ it does not.

## Summary

- Naive substring search is `O(n · m)` in the worst case (nearly identical characters).
- The prefix function gives the length of the longest prefix equal to a suffix; KMP in `O(n + m)` is built on it.
- The text pointer in KMP never moves back so the algorithm suits streams.
- In Python plain search uses `in` and `str.find`: they are faster than hand-written code.
- `str.count` does not count overlapping occurrences.

**Next:** how to answer range queries over an array faster than by brute force — in [module 14](../14-range-queries/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Binary search](../04-recursion-and-binary-search/overview.en.md)

## Sources

- [Python: String Methods](https://docs.python.org/3/library/stdtypes.html#string-methods)
- [cp-algorithms: Prefix function](https://cp-algorithms.com/string/prefix-function.html)
