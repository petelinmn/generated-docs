---
title: "Балансировка, прокси и CDN: упражнения"
lang: ru
track: networks
kind: module
doc: exercises
slug: 11-load-balancing-and-cdn
part: 4
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Балансировка, прокси и CDN: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Упражнение 1 (🟢). Плавный взвешенный round robin

Реализуйте функцию `smooth_weighted_round_robin(weights, count)`, которая возвращает список выбранных серверов. При весах `a=5, b=1, c=1` сервер `a` не должен выбираться пять раз подряд, а за 14 выборов он должен получить ровно 10.

<details>
<summary>Подсказка</summary>

Храните «текущий счёт» каждого сервера. На каждом шаге прибавьте всем их вес, выберите максимальный счёт и вычтите из выбранного сумму весов.
</details>

<details>
<summary>Решение</summary>

```python
def smooth_weighted_round_robin(weights, count):
    """Spread picks evenly: add each weight to a running score, take the max, subtract the total."""
    current = {name: 0 for name in weights}
    total = sum(weights.values())
    picks = []
    for _ in range(count):
        for name, weight in weights.items():
            current[name] += weight
        best = max(current, key=current.get)
        current[best] -= total
        picks.append(best)
    return picks


print("".join(smooth_weighted_round_robin({"a": 5, "b": 1, "c": 1}, 7)))
print("".join(smooth_weighted_round_robin({"a": 5, "b": 1, "c": 1}, 14)).count("a"))
```

```text
aabacaa
10
```

Первые семь выборов — `aabacaa`: `a` чередуется с остальными, а за 14 выборов получает 10 из 14 (5/7 доли).
</details>

## Упражнение 2 (🟡). Реплики на кольце

Добавьте функцию, возвращающую первые `n` **различных** серверов по часовой стрелке от ключа (для репликации кэша). Виртуальные точки одного сервера считаются один раз. Первый сервер должен совпадать с `server_for`.

<details>
<summary>Подсказка</summary>

Найдите позицию ключа бинарным поиском и идите по кольцу по кругу, пропуская уже найденные серверы. Классы `Ring` и `h` — те же, что в [квизе](quiz.ru.md#подготовка).
</details>

<details>
<summary>Решение</summary>

Класс `Ring` и функция `h` — подготовка:

```python
import bisect
import hashlib


def h(text):
    return int(hashlib.sha256(text.encode()).hexdigest()[:12], 16)


class Ring:
    """Consistent hash ring: each server owns many points (virtual nodes) on a circle."""

    def __init__(self, servers, vnodes=100):
        self.points = sorted((h(f"{s}#{i}"), s) for s in servers for i in range(vnodes))
        self.keys = [p for p, _ in self.points]

    def server_for(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)    # the next point clockwise
        return self.points[i][1]

```

```python
import bisect


def replicas(ring, key, n):
    """The first n DISTINCT servers clockwise from the key (virtual nodes of one server count once)."""
    start = bisect.bisect(ring.keys, h(key))
    found = []
    for step in range(len(ring.points)):
        server = ring.points[(start + step) % len(ring.points)][1]
        if server not in found:
            found.append(server)
        if len(found) == n:
            break
    return found


ring = Ring(["a", "b", "c", "d"])
result = replicas(ring, "user-42", 3)
print(len(result), len(set(result)), result[0] == ring.server_for("user-42"))
```

```text
3 3 True
```

Выведены: число реплик, число различных серверов и признак того, что первая реплика — владелец ключа.
</details>

## Упражнение 3 (🔴). Размер кэша и hit ratio

Реализуйте LRU-кэш и измерьте hit ratio на последовательности запросов `a b a c a b d a c a` при ёмкости 1, 2 и 3.

<details>
<summary>Подсказка</summary>

Используйте `OrderedDict`: при обращении переместите ключ в конец, при переполнении удалите первый.
</details>

<details>
<summary>Решение</summary>

```python
from collections import OrderedDict


class LruCache:
    def __init__(self, capacity):
        self.capacity, self.items = capacity, OrderedDict()
        self.hits = self.misses = 0

    def get(self, key):
        if key in self.items:
            self.items.move_to_end(key)             # most recently used goes to the end
            self.hits += 1
        else:
            self.misses += 1
            self.items[key] = f"content of {key}"
            if len(self.items) > self.capacity:
                self.items.popitem(last=False)      # evict the least recently used
        return self.items[key]


requests = ["a", "b", "a", "c", "a", "b", "d", "a", "c", "a"]
for capacity in (1, 2, 3):
    cache = LruCache(capacity)
    for key in requests:
        cache.get(key)
    print(capacity, f"{cache.hits / len(requests):.0%}")
```

```text
1 0%
2 30%
3 50%
```

Рост ёмкости с 1 до 3 поднимает hit ratio с 0% до 50%: популярный ключ `a` перестаёт вытесняться. Это объясняет, почему размер кэша на узле CDN влияет на нагрузку источника.
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [квиз](quiz.ru.md)
