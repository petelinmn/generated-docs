---
title: "Иерархия памяти и кеши: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Иерархия памяти и кеши: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Процессор способен выполнить сотни инструкций за время одного обращения к оперативной памяти.

| Уровень | Порядок задержки |
|---|---|
| регистр | доли нс |
| L1 | ~1 нс |
| L2 | несколько нс |
| L3 | десятки нс |
| оперативная память | ~100 нс |
| SSD | десятки–сотни мкс |

Это ориентиры, а не характеристики конкретной машины.

## Модель кеша

При последовательном чтении по 4 байта промах случается раз на линию: остальные 15 чтений попадают.

```python
from collections import OrderedDict

class Cache:
    def __init__(self, size=1024, line=64, ways=2):
        self.line, self.ways = line, ways
        self.sets = [OrderedDict() for _ in range(size // line // ways)]
        self.hits = self.misses = 0

    def access(self, address):
        tag = address // self.line                    # which memory line
        s = self.sets[tag % len(self.sets)]           # which set it may live in
        if tag in s:
            self.hits += 1
            s.move_to_end(tag)
        else:
            self.misses += 1
            if len(s) == self.ways:
                s.popitem(last=False)                  # evict least recently used
            s[tag] = True

    def hit_rate(self):
        return round(self.hits / (self.hits + self.misses), 3)

c = Cache()
for i in range(1024):
    c.access(i * 4)             # sequential 4-byte reads
print(c.hit_rate(), c.misses)
```

```text
0.938 64
```

## Порядок обхода

Матрица лежит в памяти строками. Обход по столбцам прыгает через всю строку и не использует соседей.

```python
from collections import OrderedDict

def misses(addresses, size=4096, line=64):
    cache, count = OrderedDict(), 0                 # fully associative LRU
    for a in addresses:
        tag = a // line
        if tag in cache:
            cache.move_to_end(tag)
        else:
            count += 1
            cache[tag] = True
            if len(cache) > size // line:
                cache.popitem(last=False)
    return count

N = 128                                              # N x N matrix of 4-byte ints, stored row by row
rows = [(r * N + c) * 4 for r in range(N) for c in range(N)]
cols = [(r * N + c) * 4 for c in range(N) for r in range(N)]
print(misses(rows), misses(cols))
```

```text
1024 16384
```

## Средняя задержка

```python
def amat(hit_ns, miss_rate, miss_penalty_ns):
    return hit_ns + miss_rate * miss_penalty_ns

for rate in (0.01, 0.05, 0.20):
    print(rate, round(amat(1, rate, 100), 1))
```

```text
0.01 2.0
0.05 6.0
0.2 21.0
```

## Ошибки новичка

- ❌ Считать все обращения к памяти равными → ✅ разница на два порядка.
- ❌ Обходить матрицу по столбцам при построчном хранении → ✅ по строкам.
- ❌ Мерить на крошечных данных → ✅ они целиком помещаются в кеш.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)

## Источники

- [Python: collections.OrderedDict](https://docs.python.org/3/library/collections.html#collections.OrderedDict)
- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
