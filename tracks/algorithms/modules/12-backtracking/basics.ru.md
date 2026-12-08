---
title: "Перебор с возвратом: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Перебор с возвратом: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Некоторые задачи не имеют быстрой формулы: нужно пробовать варианты. Вопрос лишь в том, чтобы делать это без повторов и лишней работы.

## Подмножества

Для каждого элемента два решения: взять или нет. После возврата выбор отменяется.

```python
def subsets(items):
    result, current = [], []
    def go(i):
        if i == len(items):
            result.append(current.copy())
            return
        go(i + 1)                      # skip
        current.append(items[i])
        go(i + 1)                      # take
        current.pop()                  # undo
    go(0)
    return result

print(subsets("abc"))
```

```text
[[], ['c'], ['b'], ['b', 'c'], ['a'], ['a', 'c'], ['a', 'b'], ['a', 'b', 'c']]
```

## Перестановки

На каждом шаге выбираем любой ещё не использованный элемент.

```python
def permutations(items):
    result, current, used = [], [], [False] * len(items)
    def go():
        if len(current) == len(items):
            result.append("".join(current))
            return
        for i, x in enumerate(items):
            if not used[i]:
                used[i] = True
                current.append(x)
                go()
                current.pop()
                used[i] = False
    go()
    return result

print(permutations("abc"))
```

```text
['abc', 'acb', 'bac', 'bca', 'cab', 'cba']
```

## Готовые инструменты

Для простого перечисления есть `itertools`; свой перебор нужен, когда есть отсечения.

```python
from itertools import combinations, permutations, product

print(len(list(permutations("abcd"))), len(list(combinations("abcd", 2))), len(list(product("01", repeat=4))))
```

```text
24 6 16
```

## Ошибки новичка

- ❌ Добавить в результат сам список `current` → ✅ его копию.
- ❌ Забыть отменить выбор → ✅ симметричные действия до и после рекурсии.
- ❌ Проверять ограничения только в листьях → ✅ на каждом шаге.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Графы и DFS](../08-graphs/overview.ru.md)

## Источники

- [Python: itertools](https://docs.python.org/3/library/itertools.html)
