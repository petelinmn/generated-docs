---
title: "Упражнения: строковые алгоритмы"
lang: ru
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

# Упражнения: строковые алгоритмы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Период строки

**Задача:** найди длину наименьшего блока, повторением которого получается строка.

**Ожидаемый результат:**

```text
3 5
```

<details><summary>Подсказка</summary>

Посмотри на последнее значение префикс-функции.

</details>

<details><summary>Решение</summary>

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

Если кандидат не делит длину, период равен всей строке.

</details>

## 2. 🟡 Самый длинный палиндром

**Задача:** найди самую длинную палиндромную подстроку.

**Ожидаемый результат:**

```text
geeksskeeg
```

<details><summary>Подсказка</summary>

Расширяйся от каждого центра, включая позиции между символами.

</details>

<details><summary>Решение</summary>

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

`O(n²)`; алгоритм Манакера делает это за `O(n)`.

</details>

## 3. 🔴 Позиции анаграмм

**Задача:** найди начала подстрок, являющихся перестановкой слова.

**Ожидаемый результат:**

```text
[0, 6]
```

<details><summary>Подсказка</summary>

Поддерживай счётчик символов в окне.

</details>

<details><summary>Решение</summary>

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

Окно обновляется за постоянное число операций на символ.

</details>
