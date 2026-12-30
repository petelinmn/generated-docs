---
title: "Упражнения: Два указателя и скользящее окно"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Упражнения: Два указателя и скользящее окно

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Палиндром

**Задача:** проверить палиндром без копии строки.

**Ожидаемый результат:** `True` для `"level"`.

<details><summary>Подсказка</summary>

Встречные указатели.

</details>

<details><summary>Решение</summary>

```python
def is_palindrome(text: str) -> bool:
    left, right = 0, len(text) - 1
    while left < right:
        if text[left] != text[right]:
            return False
        left, right = left + 1, right - 1
    return True


print(is_palindrome("level"), is_palindrome("tea"))
```

</details>

## 2. 🟡 Слияние

**Задача:** слить два отсортированных списка.

**Ожидаемый результат:** `[1, 2, 3, 4, 9]`.

<details><summary>Подсказка</summary>

По указателю на список.

</details>

<details><summary>Решение</summary>

```python
def merge(a: list[int], b: list[int]) -> list[int]:
    i = j = 0
    out = []
    while i < len(a) and j < len(b):
        if a[i] <= b[j]:
            out.append(a[i])
            i += 1
        else:
            out.append(b[j])
            j += 1
    return out + a[i:] + b[j:]


print(merge([1, 3, 9], [2, 4]))
```

</details>

## 3. 🔴 Не больше двух категорий

**Задача:** самый длинный отрезок покупок не более чем из двух категорий.

**Ожидаемый результат:** `4` для `"abaccc"`.

<details><summary>Подсказка</summary>

Счётчик в окне.

</details>

<details><summary>Решение</summary>

```python
def longest_two(items: str) -> int:
    counts: dict[str, int] = {}
    left = best = 0
    for right, item in enumerate(items):
        counts[item] = counts.get(item, 0) + 1
        while len(counts) > 2:
            counts[items[left]] -= 1
            if counts[items[left]] == 0:
                del counts[items[left]]
            left += 1
        best = max(best, right - left + 1)
    return best


print(longest_two("abaccc"))
```

</details>
