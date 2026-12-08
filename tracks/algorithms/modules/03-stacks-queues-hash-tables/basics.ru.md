---
title: "Стеки, очереди и хеш-таблицы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Стеки, очереди и хеш-таблицы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы и связные списки](../02-arrays-and-linked-lists/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Часто важен не произвольный доступ, а порядок: что обработать следующим — или быстрый поиск: что связано с этим ключом.

## Стек

LIFO (last in, first out): последним пришёл — первым ушёл. Классическая задача — проверка скобок:

```python
def balanced(text):
    pairs = {")": "(", "]": "[", "}": "{"}
    stack = []
    for ch in text:
        if ch in pairs.values():
            stack.append(ch)
        elif ch in pairs:
            if not stack or stack.pop() != pairs[ch]:
                return False
    return not stack

print(balanced("a[(b)]{}"), balanced("([)]"), balanced("(("))
```

```text
True False False
```

## Очередь

FIFO (first in, first out): обслуживаем в порядке прихода.

```python
from collections import deque

jobs = deque(["build", "test"])
jobs.append("deploy")
while jobs:
    print(jobs.popleft(), end=" ")
```

```text
build test deploy
```

`list.pop(0)` сдвигает все элементы и стоит `O(n)`; `deque.popleft` стоит `O(1)`.

## Хеш-таблица

Хеш-функция превращает ключ в число, число — в номер ячейки. Поэтому поиск не зависит от количества элементов (в среднем).

```mermaid
flowchart LR
    K["key"] --> H["hash(key)"] --> I["index = hash mod size"] --> S["slot"]
```

В Python это `dict` (ключ → значение) и `set` (только ключи).

```python
from collections import Counter

counts = {}
for word in "to be or not to be".split():
    counts[word] = counts.get(word, 0) + 1
print(counts)
print(Counter("to be or not to be".split()).most_common(2))
```

```text
{'to': 2, 'be': 2, 'or': 1, 'not': 1}
[('to', 2), ('be', 2)]
```

`dict` сохраняет порядок вставки ключей.

## Ошибки новичка

- ❌ `stack.pop()` без проверки пустоты → ✅ `if stack:`.
- ❌ `d[key]` для возможно отсутствующего ключа → ✅ `d.get(key, default)` или `defaultdict`.
- ❌ Список в качестве ключа → ✅ кортеж: список изменяем и не хешируется.

## Связанные материалы

- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: Using Lists as Stacks and Queues](https://docs.python.org/3/tutorial/datastructures.html#using-lists-as-stacks)
- [Python: Mapping Types — dict](https://docs.python.org/3/library/stdtypes.html#mapping-types-dict)
