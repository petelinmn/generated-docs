---
title: "String algorithms: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# String algorithms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Z-function:** `z[i]` is the length of the common prefix of the string and its suffix at `i`. It is equivalent in power to the prefix function.

```python
def z_function(s):
    z, left, right = [0] * len(s), 0, 0
    for i in range(1, len(s)):
        if i < right:
            z[i] = min(right - i, z[i - left])
        while i + z[i] < len(s) and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    return z

print(z_function("aaabaaab"))
```

```text
[0, 2, 1, 0, 4, 2, 1, 0]
```

A **suffix array** is the positions of suffixes in lexicographic order. Once built, any pattern is found by binary search.

```python
from bisect import bisect_left

text = "banana"
suffix_array = sorted(range(len(text)), key=lambda i: text[i:])     # simple, not for large texts
print(suffix_array)

def find_all(pattern):
    key = lambda i: text[i:i + len(pattern)]
    lo = bisect_left(suffix_array, pattern, key=key)
    result = []
    while lo < len(suffix_array) and key(suffix_array[lo]) == pattern:
        result.append(suffix_array[lo])
        lo += 1
    return sorted(result)

print(find_all("ana"))
```

```text
[5, 3, 1, 0, 4, 2]
[1, 3]
```

## Reference

| Algorithm | Preprocessing | Search | Note |
|---|---|---|---|
| naive | — | `O(n·m)` | simple |
| KMP | `O(m)` | `O(n)` | streams without rewinding |
| Z-function | `O(n + m)` | included | search on concatenation |
| Rabin–Karp | `O(m)` | `O(n)` average | many patterns of one length |
| Boyer–Moore | `O(m + alphabet)` | often sublinear | skips characters |
| Aho–Corasick | `O(total length)` | `O(n + matches)` | a dictionary of patterns |
| suffix array | `O(n log n)` or more | `O(m log n)` | many queries on one text |

CPython's `str.find` uses Boyer–Moore style heuristics and, for long inputs, the two-way algorithm with a linear worst case.

## Gotchas

### Look-alike strings are not equal

```python
import unicodedata

a = "caf\u00e9"
b = "cafe\u0301"
print(a == b, len(a), len(b))
print(unicodedata.normalize("NFC", b) == a)
```

```text
False 4 5
True
```

### `lower` is not `casefold`

```python
print("Straße".lower(), "Straße".casefold())
print("STRASSE".casefold() == "Straße".casefold())
```

```text
straße strasse
True
```

### Overlapping occurrences

```python
import re

text = "aaaa"
print(text.count("aa"), len(re.findall("aa", text)), len(re.findall("(?=aa)", text)))
```

```text
2 2 3
```

### A weak hash

```python
def weak_hash(s):
    return sum(map(ord, s)) % 101       # order is ignored

print(weak_hash("listen") == weak_hash("silent"))
```

```text
True
```

## Trade-offs and alternatives

- **Trie or hash set:** a set is simpler and smaller, a trie supports prefixes.
- **Suffix array or inverted index:** the former finds any substring, the latter is cheaper for words.
- **Own code or a library:** use a proven one in real work.

## Interview questions

**1. Why is KMP linear?**

<details><summary>Answer</summary>

The text pointer never goes back, and pattern fallbacks total no more than the advances.

</details>

**2. What does the prefix function store?**

<details><summary>Answer</summary>

The length of the longest proper border of every prefix.

</details>

**3. Worst case of Rabin–Karp?**

<details><summary>Answer</summary>

`O(n·m)` with constant collisions.

</details>

**4. When is a trie needed?**

<details><summary>Answer</summary>

Prefix queries, autocomplete, longest prefix match.

</details>

**5. Why is Aho–Corasick better than k KMP runs?**

<details><summary>Answer</summary>

One pass over the text regardless of the number of patterns.

</details>

**6. How do you find the period of a string?**

<details><summary>Answer</summary>

`n − pi[n−1]` if it divides `n`.

</details>

**7. Why normalize Unicode?**

<details><summary>Answer</summary>

One character can be encoded by different sequences.

</details>

**8. What is catastrophic backtracking?**

<details><summary>Answer</summary>

Exponential time of some regular expressions on a failing input.

</details>

**9. How do you find the longest repeated substring?**

<details><summary>Answer</summary>

The longest common prefix of neighbours in the suffix array.

</details>

**10. How do you protect hash search from crafted collisions?**

<details><summary>Answer</summary>

A random base and a large modulus.

</details>

## Cheat sheet

| Task | Tool |
|---|---|
| one substring | `in`, `find` |
| a stream | KMP |
| many patterns | Aho–Corasick |
| prefixes | trie |
| many queries on a text | suffix array |
| a template | `re` |

## Related materials

- [Finite automata](../../../theory-of-computation/overview.en.md)
- [Lexical analysis](../../../compilers/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: unicodedata.normalize](https://docs.python.org/3/library/unicodedata.html#unicodedata.normalize)
- [Python: str.casefold](https://docs.python.org/3/library/stdtypes.html#str.casefold)
- [cp-algorithms: Suffix Array](https://cp-algorithms.com/string/suffix-array.html)
- [cp-algorithms: Z-function](https://cp-algorithms.com/string/z-function.html)
