---
title: "Стеки, очереди и хеш-таблицы: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Стеки, очереди и хеш-таблицы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Монотонный стек

Стек, в котором значения убывают (или растут). Находит «следующий больший элемент» за `O(n)`: каждый индекс кладётся и снимается не более одного раза.

```python
def next_greater(a):
    result, stack = [None] * len(a), []     # stack holds indexes
    for i, x in enumerate(a):
        while stack and a[stack[-1]] < x:
            result[stack.pop()] = x
        stack.append(i)
    return result

print(next_greater([2, 1, 3, 2, 4]))
```

```text
[3, 3, 4, 4, None]
```

## Максимум в скользящем окне

Монотонный дек: в начале — максимум окна, устаревшие индексы уходят слева, бесполезные меньшие — справа.

```python
from collections import deque

def window_max(a, k):
    d, result = deque(), []
    for i, x in enumerate(a):
        while d and a[d[-1]] <= x:
            d.pop()
        d.append(i)
        if d[0] <= i - k:
            d.popleft()
        if i >= k - 1:
            result.append(a[d[0]])
    return result

print(window_max([1, 3, -1, -3, 5, 3, 6, 7], 3))
```

```text
[3, 3, 5, 5, 6, 7]
```

## Коллизии

| Способ | Идея | Особенности |
|---|---|---|
| цепочки | в ячейке список пар | просто удалять, лишние ссылки |
| открытая адресация | ищем другую свободную ячейку | лучше локальность, при удалении нужны метки |

Минимальная таблица с цепочками:

```python
class HashMap:
    def __init__(self):
        self.buckets, self.size = [[] for _ in range(8)], 0

    def _bucket(self, key):
        return self.buckets[hash(key) % len(self.buckets)]

    def put(self, key, value):
        bucket = self._bucket(key)
        for pair in bucket:
            if pair[0] == key:
                pair[1] = value
                return
        bucket.append([key, value])
        self.size += 1
        if self.size > len(self.buckets) * 0.75:
            self._grow()

    def get(self, key, default=None):
        for k, v in self._bucket(key):
            if k == key:
                return v
        return default

    def _grow(self):
        pairs = [p for bucket in self.buckets for p in bucket]
        self.buckets = [[] for _ in range(len(self.buckets) * 2)]
        for key, value in pairs:
            self._bucket(key).append([key, value])

m = HashMap()
for i in range(20):
    m.put(f"k{i}", i)
print(m.get("k7"), m.get("zzz"), m.size, len(m.buckets))
```

```text
7 None 20 32
```

**Коэффициент заполнения** (load factor) — отношение числа элементов к числу ячеек. Расширение стоит `O(n)`, но происходит редко.

## Свои ключи

Объект годится в ключи, если `a == b` влечёт `hash(a) == hash(b)` и хеш не меняется, пока объект в таблице.

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Point:
    x: int
    y: int

visited = {Point(1, 2)}
print(Point(1, 2) in visited)
```

```text
True
```

## Лучшие практики

- `defaultdict` и `Counter` вместо ручной инициализации.
- Ключи — неизменяемые объекты.
- Для ограниченного кеша бери `functools.lru_cache`.

## Частые ошибки

- ❌ Изменять словарь во время обхода → ✅ обходить `list(d)`.
- ❌ Полагаться на порядок обхода `set` → ✅ сортировать, если порядок важен.
- ❌ Переопределить `__eq__` и забыть `__hash__` → ✅ Python сделает объект нехешируемым; определяй оба.

## Сравнение с другими треками

В C# это `Stack<T>`, `Queue<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>`. Требование то же: `Equals` и `GetHashCode` должны быть согласованы.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Коллекции C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [Python: collections](https://docs.python.org/3/library/collections.html)
- [Python: `object.__hash__`](https://docs.python.org/3/reference/datamodel.html#object.__hash__)
