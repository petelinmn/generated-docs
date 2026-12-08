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
updated: 2026-12-08
---

# String algorithms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [complexity analysis](../01-complexity-analysis/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Writing your own search instead of `in` → ✅ the built-in C code is almost always faster.
- ❌ Building a string character by character in a loop → ✅ a list and `join`.
- ❌ Assuming `count` finds overlapping occurrences → ✅ it does not.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Binary search](../04-recursion-and-binary-search/overview.en.md)

## Sources

- [Python: String Methods](https://docs.python.org/3/library/stdtypes.html#string-methods)
- [cp-algorithms: Prefix function](https://cp-algorithms.com/string/prefix-function.html)
