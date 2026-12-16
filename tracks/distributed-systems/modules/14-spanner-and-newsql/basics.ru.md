---
title: "Spanner и NewSQL: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Spanner и NewSQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Распределённые транзакции](../10-distributed-transactions/basics.ru.md), [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md), [Время и порядок событий](../02-time-and-ordering/basics.ru.md) · **Время:** ~3 ч

Шардирование вручную лишает базу транзакций и JOIN между шардами. Системы **NewSQL**, или distributed SQL (Spanner, CockroachDB, YugabyteDB, TiDB), сохраняют SQL и транзакции, а распределение берут на себя. Их строительные блоки вы уже видели: [секционирование](../12-partitioning-and-hashing/basics.ru.md), [консенсус](../08-consensus-and-raft/basics.ru.md) и [2PC](../10-distributed-transactions/basics.ru.md). Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## Архитектура за минуту

Таблица разбита на диапазоны ключей (в Spanner — splits, в CockroachDB — ranges, в TiKV — regions). Каждый диапазон реплицирован группой Paxos или Raft с лидером. Транзакция, затронувшая несколько диапазонов, проходит 2PC, где **участник — не машина, а группа**: отказ узла переживается выбором нового лидера, и решение не теряется.

## Проблема меток времени

Для MVCC и порядка транзакций каждой фиксации нужна метка. Взять её из локальных часов нельзя.

```python
def commit(true_time, clock_offset):
    return true_time + clock_offset          # a timestamp taken from the node's own clock, ms

t1 = commit(true_time=1000, clock_offset=+5)   # T1 commits first, on a fast clock
t2 = commit(true_time=1002, clock_offset=-4)   # T2 starts after T1 has committed, on a slow clock
print("T1 ts:", t1, " T2 ts:", t2, " T2 ordered before T1:", t2 < t1)
```

```text
T1 ts: 1005  T2 ts: 998  T2 ordered before T1: True
```

`T2` началась после подтверждения `T1`, но получила меньшую метку: читатель по меткам увидит `T2` без `T1`. Гарантия, что порядок меток совпадает с реальным порядком, называется **внешней согласованностью** (external consistency), то есть [строгой сериализуемостью](../06-consistency-models/expert.ru.md).

## TrueTime и commit wait

**TrueTime** возвращает не момент, а интервал `[earliest, latest]`, внутри которого лежит истинное время; `ε` — половина его ширины. Транзакция берёт метку `s = latest` и **ждёт**, пока `earliest > s`, прежде чем объявить фиксацию.

```python
import random

def run(eps, wait, seed, pairs=10_000):
    """Clock error is within [-eps, +eps]. Returns (ordering violations, average added latency)."""
    rng = random.Random(seed)
    violations, waited = 0, 0.0
    for _ in range(pairs):
        e1, e2 = rng.uniform(-eps, eps), rng.uniform(-eps, eps)
        now = 1000.0
        s1 = now + e1 + eps                  # s = TT.now().latest
        done = s1 - e1 + eps if wait else now  # wait until TT.now().earliest > s
        start2 = done + rng.uniform(0, 1)    # T2 starts after T1 is reported committed
        s2 = start2 + e2 + eps
        violations += s2 <= s1
        waited += done - now
    return violations, round(waited / pairs, 1)

for eps in (1, 7):
    for wait in (False, True):
        v, w = run(eps, wait, seed=1)
        print(f"eps={eps} ms commit_wait={wait!s:5} violations={v:5} added latency={w} ms")
```

```text
eps=1 ms commit_wait=False violations= 2933 added latency=0.0 ms
eps=1 ms commit_wait=True  violations=    0 added latency=2.0 ms
eps=7 ms commit_wait=False violations= 4641 added latency=0.0 ms
eps=7 ms commit_wait=True  violations=    0 added latency=14.0 ms
```

Без ожидания порядок нарушается часто, с ожиданием — никогда, а добавленная задержка равна `2ε`. Отсюда интерес к точным часам: чем меньше погрешность, тем дешевле гарантия.

## Что запомнить

- Данные делятся на диапазоны, каждый — отдельная группа консенсуса.
- Транзакция внутри группы дешевле, чем между группами.
- 2PC поверх реплицированных участников не зависает из-за отказа одной машины.
- Метки времени с разных часов без поправки нарушают порядок.
- Commit wait: не сообщать о фиксации, пока метка гарантированно не в прошлом.
- MVCC даёт согласованные чтения снимка без блокировок.

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
