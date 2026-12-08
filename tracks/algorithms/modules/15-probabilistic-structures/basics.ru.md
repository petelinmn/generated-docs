---
title: "Вероятностные структуры и рандомизация: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Вероятностные структуры и рандомизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хеш-таблицы](../03-stacks-queues-hash-tables/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Точное множество всех увиденных значений растёт вместе с потоком: сто тысяч коротких строк — уже мегабайты.

```python
import sys

items = {f"user-{i}" for i in range(100_000)}
total = sys.getsizeof(items) + sum(map(sys.getsizeof, items))
print(total > 5_000_000)
```

```text
True
```

## Фильтр Блума

Битовый массив и несколько хеш-функций. При добавлении биты ставятся; элемент «возможно есть», если все его биты установлены. Пропусков не бывает.

```python
from hashlib import blake2b

class Bloom:
    def __init__(self, bits, hashes):
        self.m, self.k, self.value = bits, hashes, 0

    def _positions(self, item):
        d = blake2b(item.encode(), digest_size=16).digest()
        h1, h2 = int.from_bytes(d[:8]), int.from_bytes(d[8:]) | 1
        return [(h1 + i * h2) % self.m for i in range(self.k)]

    def add(self, item):
        for p in self._positions(item):
            self.value |= 1 << p

    def __contains__(self, item):
        return all(self.value >> p & 1 for p in self._positions(item))

seen = Bloom(10_000, 7)
for i in range(1000):
    seen.add(f"user-{i}")

print(all(f"user-{i}" in seen for i in range(1000)))
false_positives = sum(f"other-{i}" in seen for i in range(10_000))
print(0.003 < false_positives / 10_000 < 0.015)
```

```text
True
True
```

## Выбор размера

Для `n` элементов и доли ложных срабатываний `p`: `m = −n·ln p / (ln 2)²` бит и `k = (m/n)·ln 2` хешей.

```python
from math import log, ceil

def bloom_size(n, p):
    bits = ceil(-n * log(p) / log(2) ** 2)
    return bits, round(bits / n * log(2))

for p in (0.01, 0.001):
    bits, hashes = bloom_size(1_000_000, p)
    print(p, bits // 8 // 1024, "KiB", hashes, "hashes")
```

```text
0.01 1170 KiB 7 hashes
0.001 1755 KiB 10 hashes
```

## Ошибки новичка

- ❌ Считать «возможно есть» точным ответом → ✅ перепроверять в источнике.
- ❌ Добавить больше элементов, чем рассчитано → ✅ следить за заполнением.
- ❌ Брать `hash()` для хранимых структур → ✅ стабильный хеш.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: hashlib.blake2b](https://docs.python.org/3/library/hashlib.html#hashlib.blake2b)
- [Redis: Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/)
