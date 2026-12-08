---
title: "Exercises: string algorithms"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: string algorithms

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Period of a string

**Task:** find the length of the smallest block whose repetition gives the string.

**Expected result:**

```text
3 5
```

<details><summary>Hint</summary>

Look at the last value of the prefix function.

</details>

<details><summary>Solution</summary>

```python
def smallest_period(s):
    pi = [0] * len(s)
    for i in range(1, len(s)):
        k = pi[i - 1]
        while k and s[i] != s[k]:
            k = pi[k - 1]
        pi[i] = k + (s[i] == s[k])
    p = len(s) - pi[-1]
    return p if len(s) % p == 0 else len(s)

print(smallest_period("abcabcabc"), smallest_period("abcab"))
```

```text
3 5
```

If the candidate does not divide the length, the period is the whole string.

</details>

## 2. 🟡 Longest palindrome

**Task:** find the longest palindromic substring.

**Expected result:**

```text
geeksskeeg
```

<details><summary>Hint</summary>

Expand from every center, including positions between characters.

</details>

<details><summary>Solution</summary>

```python
def longest_palindrome(s):
    best = ""
    for center in range(2 * len(s) - 1):
        left, right = center // 2, (center + 1) // 2
        while left >= 0 and right < len(s) and s[left] == s[right]:
            left -= 1
            right += 1
        best = max(best, s[left + 1:right], key=len)
    return best

print(longest_palindrome("forgeeksskeegfor"))
```

```text
geeksskeeg
```

`O(n²)`; Manacher's algorithm does it in `O(n)`.

</details>

## 3. 🔴 Anagram positions

**Task:** find the starts of substrings that are a permutation of the word.

**Expected result:**

```text
[0, 6]
```

<details><summary>Hint</summary>

Maintain a character counter over a window.

</details>

<details><summary>Solution</summary>

```python
def anagram_positions(text, word):
    from collections import Counter
    need, window = Counter(word), Counter()
    out = []
    for i, ch in enumerate(text):
        window[ch] += 1
        if i >= len(word):
            window[text[i - len(word)]] -= 1
        if window == need:                  # Counter equality ignores zero counts
            out.append(i - len(word) + 1)
    return out

print(anagram_positions("cbaebabacd", "abc"))
```

```text
[0, 6]
```

The window is updated in a constant number of operations per character.

</details>
