---
title: "Вероятностные структуры и рандомизация"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 15-probabilistic-structures
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Вероятностные структуры и рандомизация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Вероятностные структуры отвечают приближённо, зато занимают крошечную долю памяти точных. Фильтр Блума проверяет принадлежность, Count-Min считает частоты, HyperLogLog оценивает число уникальных, reservoir sampling берёт честную выборку из потока. Ошибка не случайна «как повезёт», а управляется параметрами.

## Ключевые идеи

- Обмениваем точность на память.
- Фильтр Блума: «точно нет» или «возможно, да».
- Count-Min только завышает частоту.
- HyperLogLog считает уникальные в килобайтах памяти.
- Многие из этих структур можно объединять.
- Качество зависит от хеш-функции.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Огромные потоки: дедупликация, аналитика, защита от лишних обращений к диску.
- ✅ Малая ошибка приемлема.
- ❌ Деньги, права доступа, всё, где нужен точный ответ.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | фильтр Блума и выбор размера |
| [2. Продвинутая теория](advanced.ru.md) | Count-Min, HyperLogLog, выборка из потока |
| [3. Экспертная теория](expert.ru.md) | MinHash, точность, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 15-probabilistic-structures level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 15-probabilistic-structures level 6` |

## Связанные материалы

- Готовые реализации в Redis: [вероятностные и специальные типы](../../../redis/modules/11-probabilistic-and-special-types/overview.ru.md)
- Пререквизиты: [03 · Хеш-таблицы](../03-stacks-queues-hash-tables/overview.ru.md)
- Дальше: [16 · Потоки и паросочетания](../16-flows-and-matching/overview.ru.md)
- Хеш-функции: [криптографические хеши](../../../cryptography/modules/02-hashes-and-mac/overview.ru.md)
- Фильтр Блума в индексах пропуска ClickHouse: [Производительность запросов](../../../clickhouse/modules/10-query-performance/overview.ru.md)
