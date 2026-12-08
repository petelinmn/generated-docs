---
title: "Иерархия памяти и кеши: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Иерархия памяти и кеши: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Адрес по частям

Младшие биты — смещение в линии, следующие — номер набора, остальное — тег.

```python
def split(address, line=64, sets=64):
    offset = address % line
    index = address // line % sets
    tag = address // line // sets
    return tag, index, offset

print(split(0x12345))
print(split(0x12345 + 64 * 64))      # same set, different tag
```

```text
(18, 13, 5)
(19, 13, 5)
```

## Конфликтные промахи

Два адреса из одного набора вытесняют друг друга при прямом отображении, хотя кеш почти пуст.

```python
from collections import OrderedDict

def hit_rate(addresses, ways, size=4096, line=64):
    sets = [OrderedDict() for _ in range(size // line // ways)]
    hits = 0
    for a in addresses:
        tag = a // line
        s = sets[tag % len(sets)]
        if tag in s:
            hits += 1
            s.move_to_end(tag)
        else:
            if len(s) == ways:
                s.popitem(last=False)
            s[tag] = True
    return round(hits / len(addresses), 2)

alternating = [0, 4096] * 100                 # two addresses that map to the same set
print(hit_rate(alternating, ways=1), hit_rate(alternating, ways=2))
```

```text
0.0 0.99
```

## Блочный обход

Обработка матрицы квадратами, помещающимися в кеш, резко сокращает промахи.

```python
from collections import OrderedDict

def misses(addresses, lines=64, line=64):
    cache, count = OrderedDict(), 0
    for a in addresses:
        tag = a // line
        if tag in cache:
            cache.move_to_end(tag)
        else:
            count += 1
            cache[tag] = True
            if len(cache) > lines:
                cache.popitem(last=False)
    return count

N, B = 128, 16
def transpose(order):
    out = []
    for r, c in order:
        out += [(r * N + c) * 4, 100_000 + (c * N + r) * 4]      # read src[r][c], write dst[c][r]
    return out

plain = ((r, c) for r in range(N) for c in range(N))
blocked = ((r, c) for br in range(0, N, B) for bc in range(0, N, B)
           for r in range(br, br + B) for c in range(bc, bc + B))
print(misses(transpose(plain)) > 4 * misses(transpose(blocked)))
```

```text
True
```

## Запись

При write-back изменённая линия пишется в память при вытеснении, при write-through — сразу. Современные кеши данных обычно write-back.

## Лучшие практики

- Класть вместе данные, которые читаются вместе.
- Предпочитать непрерывные массивы цепочкам указателей.
- Сжимать горячие структуры: больше элементов в линии.

## Частые ошибки

- ❌ Шаг, кратный большой степени двойки → ✅ линии попадают в одни наборы.
- ❌ Объект на каждый элемент в горячем цикле → ✅ массив значений.

## Сравнение с другими треками

В C# массив структур лежит непрерывно, а массив объектов — это массив ссылок.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [C#: типы-значения и ссылки](../../../csharp/modules/02-types-and-variables/overview.ru.md)

## Источники

- [Python: array](https://docs.python.org/3/library/array.html)
- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
