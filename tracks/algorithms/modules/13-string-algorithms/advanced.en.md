---
title: "String algorithms: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# String algorithms: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Knuth–Morris–Pratt

The text is traversed only forward; on mismatch the pattern is shifted using the table.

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

## Rabin–Karp

The next window's hash comes from the previous one in `O(1)`. A hash match must be rechecked.

```python
def rabin_karp(text, pattern, base=257, mod=1_000_000_007):
    m = len(pattern)
    if m > len(text):
        return []
    high = pow(base, m - 1, mod)
    target = window = 0
    for i in range(m):
        target = (target * base + ord(pattern[i])) % mod
        window = (window * base + ord(text[i])) % mod
    found = []
    for i in range(len(text) - m + 1):
        if window == target and text[i:i + m] == pattern:      # hashes may collide
            found.append(i)
        if i + m < len(text):
            window = ((window - ord(text[i]) * high) * base + ord(text[i + m])) % mod
    return found

print(rabin_karp("abracadabra", "abra"))
```

```text
[0, 7]
```

## Trie

Each edge is a character; words with a common start share a path. Prefix lookup does not depend on the number of words.

```python
END = "$"

def build(words):
    root = {}
    for word in words:
        node = root
        for ch in word:
            node = node.setdefault(ch, {})
        node[END] = True
    return root

def complete(root, prefix):
    node = root
    for ch in prefix:
        if ch not in node:
            return []
        node = node[ch]
    out = []
    def walk(n, s):
        if END in n:
            out.append(s)
        for ch in sorted(k for k in n if k != END):
            walk(n[ch], s + ch)
    walk(node, prefix)
    return out

trie = build(["car", "cart", "carbon", "cat", "dog"])
print(complete(trie, "car"))
```

```text
['car', 'carbon', 'cart']
```

## Aho–Corasick

A trie plus suffix links — KMP generalized to a dictionary of patterns.

```python
from collections import deque

def aho_corasick(text, patterns):
    goto, fail, out = [{}], [0], [[]]
    for p in patterns:
        state = 0
        for ch in p:
            if ch not in goto[state]:
                goto.append({}); fail.append(0); out.append([])
                goto[state][ch] = len(goto) - 1
            state = goto[state][ch]
        out[state].append(p)
    queue = deque(goto[0].values())
    while queue:                                   # BFS: shorter suffixes are ready first
        state = queue.popleft()
        for ch, nxt in goto[state].items():
            f = fail[state]
            while f and ch not in goto[f]:
                f = fail[f]
            fail[nxt] = goto[f].get(ch, 0)
            out[nxt] += out[fail[nxt]]
            queue.append(nxt)
    found, state = [], 0
    for i, ch in enumerate(text):
        while state and ch not in goto[state]:
            state = fail[state]
        state = goto[state].get(ch, 0)
        found += [(i - len(p) + 1, p) for p in out[state]]
    return found

print(aho_corasick("ushers", ["he", "she", "his", "hers"]))
```

```text
[(1, 'she'), (2, 'he'), (2, 'hers')]
```

## Best practices

- For many patterns build one automaton instead of searching one by one.
- Normalize Unicode and case at the system boundary.
- Limit time for regular expressions on user input: catastrophic backtracking is possible.

## Common mistakes

- ❌ Trusting a hash without comparing strings → ✅ verify the occurrence.
- ❌ A dict-based trie for millions of words → ✅ mind the memory, consider compressed structures.

## Comparison with other tracks

Full-text engines such as [OpenSearch](../../../opensearch/overview.en.md) do not scan text but build an inverted index over words.

## Related materials

- Next: [expert theory](expert.en.md)
- [Trees](../06-trees/overview.en.md)

## Sources

- [cp-algorithms: Rabin-Karp](https://cp-algorithms.com/string/rabin-karp.html)
- [cp-algorithms: Aho-Corasick](https://cp-algorithms.com/string/aho_corasick.html)
- [Python: re](https://docs.python.org/3/library/re.html)
