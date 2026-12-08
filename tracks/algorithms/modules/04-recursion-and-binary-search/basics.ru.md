---
title: "Рекурсия и бинарный поиск: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Рекурсия и бинарный поиск: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** функции и [анализ сложности](../01-complexity-analysis/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Многие данные вложены сами в себя: папки, комментарии с ответами, выражения в скобках. Их удобно обрабатывать функцией, которая вызывает себя.

## Базовый случай и шаг

```python
def total(node):
    if isinstance(node, int):                    # base case
        return node
    return sum(total(child) for child in node)   # recursive step

print(total([1, [2, [3, 4]], 5]))
```

```text
15
```

Без базового случая вызовы не закончатся.

## Стек вызовов

Каждый вызов ждёт результата вложенного и хранит свои переменные в кадре стека.

```python
def factorial(n, depth=0):
    print("  " * depth + f"factorial({n})")
    if n <= 1:
        return 1
    return n * factorial(n - 1, depth + 1)

print(factorial(3))
```

```text
factorial(3)
  factorial(2)
    factorial(1)
6
```

## Бинарный поиск

Смотрим на середину и отбрасываем половину, где ответа быть не может.

```python
def binary_search(a, target):
    lo, hi = 0, len(a)              # search in [lo, hi)
    while lo < hi:
        mid = (lo + hi) // 2
        if a[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    return lo if lo < len(a) and a[lo] == target else -1

a = [2, 5, 8, 12, 16, 23]
print(binary_search(a, 12), binary_search(a, 7))
```

```text
3 -1
```

На каждом шаге отрезок уменьшается вдвое: `O(log n)` шагов.

## Ошибки новичка

- ❌ Нет базового случая или шаг не уменьшает задачу → ✅ проверь оба.
- ❌ Забыт `return` перед рекурсивным вызовом → ✅ функция вернёт `None`.
- ❌ `lo = mid` вместо `mid + 1` → ✅ при `hi = lo + 1` цикл не закончится.

## Связанные материалы

- [Функции в Python](../../../python/modules/03-control-flow-and-functions/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: Defining Functions](https://docs.python.org/3/tutorial/controlflow.html#defining-functions)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
