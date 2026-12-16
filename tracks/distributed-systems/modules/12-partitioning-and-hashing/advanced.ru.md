---
title: "Секционирование и хеширование: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Секционирование и хеширование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Горячий ключ

Хеширование распределяет **ключи**, а не **нагрузку**. Если 30% запросов идут к одному ключу, его владелец перегружен при любой схеме.

```python
import random
rng = random.Random(7)
traffic = ["user:42" if rng.random() < 0.3 else rng.choice(keys) for _ in range(20_000)]

def node_load(requests):
    return Counter(hrw_owner(k, five) for k in requests)

plain = node_load(traffic)
print("plain, max/avg:", round(max(plain.values()) / 4000, 2))
salted = node_load([f"{k}/{rng.randrange(10)}" if k == "user:42" else k for k in traffic])
print("hot key split into 10 sub-keys, max/avg:", round(max(salted.values()) / 4000, 2))
```

```text
plain, max/avg: 2.2
hot key split into 10 sub-keys, max/avg: 1.14
```

Разбиение ключа на 10 подключей выровняло нагрузку, но чтение теперь должно собрать все подключи, а запись — выбрать один. Это годится для счётчиков и лент, но не для значения, которое читают и перезаписывают целиком.

## Секционирование по диапазонам

```python
def range_partition(key, bounds):
    return bisect.bisect_right(bounds, key)

days = [f"2026-12-{d:02d}" for d in range(1, 31)]
bounds = ["2026-12-08", "2026-12-16", "2026-12-23"]
today = Counter(range_partition("2026-12-30", bounds) for _ in range(1000))
print("writes of today go to partitions:", dict(today))
print("a scan of 2026-12-09..12-12 touches partitions:", sorted({range_partition(d, bounds) for d in days[8:12]}))
print("with hashing it touches:", sorted({h(d) % 4 for d in days[8:12]}))
```

```text
writes of today go to partitions: {3: 1000}
a scan of 2026-12-09..12-12 touches partitions: [1]
with hashing it touches: [1, 3]
```

Диапазоны читают соседние ключи из одной секции, но ключ-время направляет всю запись в последнюю. Средство — составной ключ: сначала распределяющая часть (например, идентификатор устройства), затем время.

## Перебалансировка

| Стратегия | Как | Где встречается |
|---|---|---|
| Фиксированное число секций | секций намного больше узлов, переезжают целыми | Redis Cluster (16384 слота), Kafka (партиции топика) ⚠️ |
| Динамическое деление | большая секция делится, маленькие сливаются | HBase, Spanner, CockroachDB ⚠️ |
| Секции на узел | число секций растёт с числом узлов | Cassandra (vnodes) ⚠️ |

Перебалансировка конкурирует с рабочей нагрузкой за сеть и диск: её ограничивают по скорости. Полностью автоматическая вместе с автоматическим [обнаружением сбоев](../04-failure-detection/basics.ru.md) опасна: медленный узел объявляют мёртвым, начинается копирование, и нагрузка растёт ещё.

## Маршрутизация

Клиент должен узнать владельца: умный клиент с картой секций, прокси или любой узел, перенаправляющий запрос. Карту держат в согласованном хранилище ([консенсус](../08-consensus-and-raft/basics.ru.md)) или распространяют [gossip](../04-failure-detection/basics.ru.md).

## Вторичные индексы

- **Локальный** (по секции): запись дешёвая, чтение по индексу опрашивает все секции (scatter/gather).
- **Глобальный** (секционирован по значению индекса): чтение из одной секции, запись затрагивает несколько и обычно обновляет индекс асинхронно.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
