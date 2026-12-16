---
title: "Секционирование и хеширование: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Секционирование и хеширование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы репликации](../05-replication-basics/basics.ru.md), [Основы распределённых систем](../01-fundamentals/basics.ru.md) · **Время:** ~3 ч

Когда данные не помещаются на один узел или он не успевает принимать записи, их делят на **секции** (partitions, shards). Это не репликация: копии повышают доступность, секции — ёмкость; на практике применяют обе. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## Почему не hash mod N

Самое простое назначение: `hash(key) % N`. Нагрузка ровная, но посмотрите, что происходит при добавлении узла.

```python
import hashlib, bisect

def h(s):
    return int.from_bytes(hashlib.md5(s.encode()).digest()[:8], "big")   # stable across runs, unlike hash()

keys = [f"user:{i}" for i in range(10_000)]

def mod_owner(key, nodes):
    return nodes[h(key) % len(nodes)]

def moved(owner, before, after):
    return sum(owner(k, before) != owner(k, after) for k in keys) / len(keys)

four, five = ["n1", "n2", "n3", "n4"], ["n1", "n2", "n3", "n4", "n5"]
print(f"hash mod N, 4 -> 5 nodes: {moved(mod_owner, four, five):.1%} of keys move")
```

```text
hash mod N, 4 -> 5 nodes: 80.3% of keys move
```

Переехали четыре ключа из пяти: весь кеш промахивается, а кластер занят копированием. Хеш берётся из MD5, а не из встроенной `hash()`, потому что та для строк различается между запусками.

## Consistent hashing

Узлы и ключи отображаются на **кольцо** хешей; ключ принадлежит первому узлу по часовой стрелке. Новый узел забирает только участки перед своими точками.

```python
def make_ring(nodes, vnodes):
    ring = sorted((h(f"{n}#{i}"), n) for n in nodes for i in range(vnodes))
    return [p for p, _ in ring], [n for _, n in ring]

def ring_owner(key, ring):
    points, owners = ring
    return owners[bisect.bisect(points, h(key)) % len(points)]

r4, r5 = make_ring(four, 100), make_ring(five, 100)
share = sum(ring_owner(k, r4) != ring_owner(k, r5) for k in keys) / len(keys)
print(f"consistent hashing, 4 -> 5 nodes: {share:.1%} of keys move")
print("moved keys that went anywhere but n5:",
      sum(ring_owner(k, r4) != ring_owner(k, r5) and ring_owner(k, r5) != "n5" for k in keys))
```

```text
consistent hashing, 4 -> 5 nodes: 22.0% of keys move
moved keys that went anywhere but n5: 0
```

Переехало около пятой части, причём **только на новый узел** — между старыми ничего не перекладывалось.

## Виртуальные узлы

С одной точкой на узел участки кольца получаются неравными. Каждому узлу дают много точек — **виртуальных узлов** (vnodes).

```python
from collections import Counter

for vnodes in (1, 10, 100, 1000):
    ring = make_ring(five, vnodes)
    load = Counter(ring_owner(k, ring) for k in keys)
    print(f"{vnodes:4} vnodes: min {min(load.values()):5}  max {max(load.values()):5}  max/avg {max(load.values()) / 2000:.2f}")
```

```text
   1 vnodes: min   873  max  3221  max/avg 1.61
  10 vnodes: min  1207  max  3722  max/avg 1.86
 100 vnodes: min  1607  max  2198  max/avg 1.10
1000 vnodes: min  1929  max  2044  max/avg 1.02
```

Тенденция видна, но не монотонна: на этом наборе 10 точек оказались даже хуже одной. Ровная нагрузка появляется при сотнях точек.

## Rendezvous hashing

Альтернатива без кольца: для ключа считают оценку каждого узла и выбирают максимальную.

```python
def hrw_owner(key, nodes):
    return max(nodes, key=lambda n: h(f"{n}|{key}"))      # rendezvous: highest score wins

print(f"rendezvous, 4 -> 5 nodes: {moved(hrw_owner, four, five):.1%} of keys move")
load = Counter(hrw_owner(k, five) for k in keys)
print("max/avg:", round(max(load.values()) / 2000, 2))
```

```text
rendezvous, 4 -> 5 nodes: 20.6% of keys move
max/avg: 1.03
```

Перемещается та же минимальная доля, баланс ровный без vnodes; цена — перебор всех узлов на каждый ключ.

## Что запомнить

- Секция — часть данных; у каждого ключа есть ровно одна секция-владелец.
- `hash mod N` перемещает большинство ключей при изменении N.
- Consistent hashing и rendezvous перемещают только долю нового узла.
- Виртуальные узлы выравнивают нагрузку.
- Диапазоны дают эффективные range-запросы, но создают горячий край.
- Горячий ключ требует отдельного решения: разбить, кешировать, перенаправить чтения.

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
