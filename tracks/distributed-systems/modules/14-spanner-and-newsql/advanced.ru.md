---
title: "Spanner и NewSQL: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Spanner и NewSQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Чтение снимка

Все изменения транзакции получают **одну** метку, а старые версии сохраняются ([MVCC](../../../databases-internals/modules/07-mvcc/basics.ru.md)). Чтение «на момент `t`» видит согласованное состояние без блокировок.

```python
class Versioned:
    def __init__(self):
        self.versions = {}                   # key -> [(commit_ts, value)], ascending
    def write(self, ts, **changes):
        for k, v in changes.items():
            self.versions.setdefault(k, []).append((ts, v))
    def read(self, key, ts):
        return [v for t, v in self.versions[key] if t <= ts][-1]

db = Versioned()
db.write(10, alice=100, bob=0)
db.write(20, alice=70, bob=30)               # a transfer: both rows get ONE commit timestamp
for ts in (15, 20, 25):
    a, b = db.read("alice", ts), db.read("bob", ts)
    print(f"snapshot at {ts}: alice={a} bob={b} total={a + b}")
```

```text
snapshot at 15: alice=100 bob=0 total=100
snapshot at 20: alice=70 bob=30 total=100
snapshot at 25: alice=70 bob=30 total=100
```

Сумма сохраняется при любой метке: перевод виден целиком или не виден вовсе. Такие чтения можно выполнять на ближайшей реплике, если она уже догнала метку `t` (в Spanner это называют safe time ⚠️).

## Цена фиксации в географии

Задержка определяется расстоянием до большинства реплик.

```python
def quorum_rtt(leader, replicas, rtt):
    """Time until a Paxos group leader has a majority (itself plus the fastest followers)."""
    others = sorted(rtt[frozenset((leader, r))] for r in replicas if r != leader)
    return others[len(replicas) // 2 - 1]

rtt = {frozenset(p): ms for p, ms in {("eu", "us"): 90, ("eu", "asia"): 160, ("us", "asia"): 110,
                                      ("eu", "eu2"): 10, ("eu2", "us"): 95, ("eu2", "asia"): 165}.items()}
for name, group in (("3 regions", ["eu", "us", "asia"]), ("2 close + 1 far", ["eu", "eu2", "us"])):
    q = quorum_rtt("eu", group, rtt)
    print(f"{name:16} one-group commit ~{q} ms, two-group 2PC (prepare + commit record) ~{2 * q} ms")
```

```text
3 regions        one-group commit ~90 ms, two-group 2PC (prepare + commit record) ~180 ms
2 close + 1 far  one-group commit ~10 ms, two-group 2PC (prepare + commit record) ~20 ms
```

Две близкие реплики и одна дальняя дают быструю фиксацию, но потеря региона с двумя репликами лишает группу большинства. 2PC добавляет ещё раунд репликации. Числа в модели — условные RTT; реальные системы совмещают и распараллеливают раунды (например, parallel commits в CockroachDB ⚠️). Подход к выбору — [PACELC](../07-cap-and-pacelc/basics.ru.md).

## Повтор транзакций

При сериализуемой изоляции система вправе отменить транзакцию из-за конфликта. Приложение должно повторить **всю** транзакцию, включая чтения.

```python
class Conflict(Exception):
    pass

class Store:
    def __init__(self):
        self.value, self.version = 0, 0
    def read(self):
        return self.value, self.version
    def commit(self, new, seen_version):
        if seen_version != self.version:
            raise Conflict
        self.value, self.version = new, self.version + 1

def transfer(store, interfere, attempts=3):
    for attempt in range(1, attempts + 1):
        value, version = store.read()        # the whole read-modify-write is inside the loop
        interfere(attempt)
        try:
            store.commit(value + 10, version)
            return attempt
        except Conflict:
            continue
    raise Conflict

s = Store()
def other(attempt):
    if attempt == 1:
        s.commit(s.value + 1, s.version)     # a concurrent transaction wins the first round

print("committed on attempt", transfer(s, other), "value:", s.value)
```

```text
committed on attempt 2 value: 11
```

Конкурент изменил значение в первой попытке; вторая прочитала заново и не потеряла его изменение. Внешние эффекты (письма, платежи) внутри такого цикла повторятся — их выносят через [outbox](../10-distributed-transactions/basics.ru.md).

## Без атомных часов

CockroachDB и YugabyteDB используют [гибридные логические часы](../02-time-and-ordering/basics.ru.md) и настроенную границу расхождения: при неоднозначности транзакция перезапускается или ждёт. TiDB получает метки у централизованного сервиса (timestamp oracle в PD). Это разные компромиссы и разные гарантии. ⚠️ по статьям и документации.

## Выбор ключа

Монотонный первичный ключ (автоинкремент, время) направляет все вставки в один диапазон — та же проблема, что в [секционировании](../12-partitioning-and-hashing/basics.ru.md). Используют UUIDv4, хеш-префикс или составной ключ.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
