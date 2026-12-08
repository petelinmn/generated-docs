---
title: "Упражнения: динамическое программирование"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: динамическое программирование

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Грабитель

**Задача:** максимальная сумма, если нельзя брать соседние дома.

**Ожидаемый результат:**

```text
12 10
```

<details><summary>Подсказка</summary>

Два состояния: взял текущий или нет.

</details>

<details><summary>Решение</summary>

```python
def rob(houses):
    take, skip = 0, 0
    for money in houses:
        take, skip = skip + money, max(skip, take)
    return max(take, skip)

print(rob([2, 7, 9, 3, 1]), rob([5, 1, 1, 5]))
```

```text
12 10
```

Память постоянная: нужны только значения предыдущего шага.

</details>

## 2. 🟡 Разделить поровну

**Задача:** можно ли разбить числа на две части с равной суммой.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Это рюкзак по достижимым суммам.

</details>

<details><summary>Решение</summary>

```python
def can_split(a):
    total = sum(a)
    if total % 2:
        return False
    reachable = 1                         # bit k is set if sum k is reachable
    for x in a:
        reachable |= reachable << x
    return bool(reachable >> (total // 2) & 1)

print(can_split([1, 5, 11, 5]), can_split([1, 2, 3, 5]))
```

```text
True False
```

Целое число Python служит битовым множеством: один сдвиг обновляет все суммы сразу.

</details>

## 3. 🔴 Разбить на слова

**Задача:** разбей строку на слова из словаря или верни `None`.

**Ожидаемый результат:**

```text
['cat', 'sand', 'dog']
None
```

<details><summary>Подсказка</summary>

Состояние — позиция в строке.

</details>

<details><summary>Решение</summary>

```python
from functools import cache

def word_break(text, words):
    words = frozenset(words)

    @cache
    def solve(i):
        if i == len(text):
            return []
        for j in range(i + 1, len(text) + 1):
            if text[i:j] in words:
                rest = solve(j)
                if rest is not None:
                    return [text[i:j]] + rest
        return None

    return solve(0)

print(word_break("catsanddog", ["cat", "cats", "and", "sand", "dog"]))
print(word_break("catsandog", ["cats", "dog", "sand", "and", "cat"]))
```

```text
['cat', 'sand', 'dog']
None
```

Без кеша неудачные суффиксы перебирались бы экспоненциально много раз.

</details>
