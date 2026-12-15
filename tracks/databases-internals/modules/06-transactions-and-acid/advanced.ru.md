---
title: "Транзакции и ACID: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Транзакции и ACID: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что такое «правильное» чередование

Когда транзакции идут параллельно, их операции чередуются. Чередование (расписание, schedule) считается корректным, если результат такой же, как при выполнении транзакций **по одной** в каком-то порядке. Это свойство называется **сериализуемость** (serializability). Самый практичный критерий — **сериализуемость по конфликтам** (conflict serializability).

Две операции **конфликтуют**, если они из разных транзакций, работают с одним элементом и хотя бы одна из них — запись. Строим **граф предшествования**: ребро `Ti → Tj`, если операция `Ti` конфликтует с более поздней операцией `Tj`. Расписание сериализуемо по конфликтам тогда и только тогда, когда в графе **нет цикла**; порядок транзакций даёт топологическая сортировка.

```python
def precedence_graph(schedule):
    """schedule: list of (tx, op, item). Edge Ti -> Tj if an op of Ti conflicts with a LATER op of Tj."""
    edges = set()
    for i, (t1, op1, x1) in enumerate(schedule):
        for t2, op2, x2 in schedule[i + 1:]:
            if t1 != t2 and x1 == x2 and "w" in (op1, op2):     # same item, at least one write
                edges.add((t1, t2))
    return edges

def serial_order(txs, edges):
    """Topological sort: returns an equivalent serial order, or None if the graph has a cycle."""
    order, left = [], set(txs)
    while left:
        free = [t for t in sorted(left) if not any(b == t and a in left for a, b in edges)]
        if not free:
            return None
        order.append(free[0]); left.discard(free[0])
    return order

def check(name, schedule):
    txs = sorted({t for t, _, _ in schedule})
    edges = precedence_graph(schedule)
    order = serial_order(txs, edges)
    print(f"{name}: edges={sorted(edges)} -> " + (f"serializable as {order}" if order else "NOT serializable (cycle)"))

```

Проверим пять расписаний:

```python
# (functions from above)
check("serial        ", [("T1","r","x"),("T1","w","x"),("T2","r","x"),("T2","w","x")])
check("interleaved ok", [("T1","r","x"),("T2","r","y"),("T1","w","x"),("T2","w","y")])
check("lost update   ", [("T1","r","x"),("T2","r","x"),("T1","w","x"),("T2","w","x")])
check("write skew    ", [("T1","r","x"),("T1","r","y"),("T2","r","x"),("T2","r","y"),("T1","w","x"),("T2","w","y")])
check("dirty read    ", [("T1","w","x"),("T2","r","x"),("T2","w","y"),("T1","r","y")])
```

```text
serial        : edges=[('T1', 'T2')] -> serializable as ['T1', 'T2']
interleaved ok: edges=[] -> serializable as ['T1', 'T2']
lost update   : edges=[('T1', 'T2'), ('T2', 'T1')] -> NOT serializable (cycle)
write skew    : edges=[('T1', 'T2'), ('T2', 'T1')] -> NOT serializable (cycle)
dirty read    : edges=[('T1', 'T2'), ('T2', 'T1')] -> NOT serializable (cycle)
```

- «Последовательное» и «безопасное чередование» (транзакции трогают разные элементы) сериализуемы.
- **Потерянное обновление** (lost update): обе транзакции читают `x`, затем обе пишут — цикл, оба ребра `T1→T2` и `T2→T1`.
- **Перекос записи** (write skew): обе читают `x` и `y`, затем каждая пишет своё — цикл.
- «Грязное чтение» (`w1(x) r2(x) …`): цикл, потому что `T2` увидел то, что `T1` ещё не завершил.

Какая доля всех чередований корректна? Для двух транзакций по три операции:

```python
import itertools
# how many interleavings of two 3-operation transactions exist, and how many are conflict-serializable
def schedules(a, b):
    n = len(a) + len(b)
    for pos in itertools.combinations(range(n), len(a)):
        sa, sb, out = iter(a), iter(b), []
        for i in range(n):
            out.append(next(sa) if i in pos else next(sb))
        yield out
T1 = [("T1","r","x"),("T1","w","x"),("T1","w","y")]
T2 = [("T2","r","x"),("T2","w","x"),("T2","r","y")]
def cycle(s):
    e = {(a, b) for i, (a, o1, x1) in enumerate(s) for b, o2, x2 in s[i+1:] if a != b and x1 == x2 and "w" in (o1, o2)}
    return ("T1", "T2") in e and ("T2", "T1") in e
all_s = list(schedules(T1, T2))
print("interleavings:", len(all_s), " serializable:", sum(not cycle(s) for s in all_s))
```

```text
interleavings: 20  serializable: 6
```

Из 20 возможных чередований сериализуемы по конфликтам только 6. Остальные база обязана предотвратить блокировками, версиями строк или отменой одной из транзакций.

## Аномалии

Нарушения изоляции называют **аномалиями** (anomalies):

| Аномалия | Что происходит |
|---|---|
| Грязное чтение (dirty read) | читается незафиксированное чужое изменение |
| Неповторяемое чтение (non-repeatable read) | повторное чтение строки даёт другое значение |
| Фантом (phantom) | повторный запрос по условию возвращает другой набор строк |
| Потерянное обновление (lost update) | одно обновление затирает другое |
| Перекос записи (write skew) | две транзакции читают общее, пишут разное и вместе нарушают инвариант |

## Снимок данных

В PostgreSQL чтения не блокируют записи благодаря версиям строк ([модуль 07](../07-mvcc/basics.ru.md)): транзакция видит **снимок** (snapshot) — набор идентификаторов транзакций, чьи изменения ей видны. На уровне `REPEATABLE READ` снимок берётся один раз в начале транзакции. Посмотрим на него и на видимость строк трёх сеансов:

```text
S1> BEGIN;
S1> INSERT INTO acc VALUES (3, 5);
S1> SELECT pg_current_xact_id() AS s1_xid;
 s1_xid
--------
   2379
(1 row)
S3> INSERT INTO acc VALUES (4, 6);
S3> SELECT xmin AS s3_xid FROM acc WHERE id = 4;
 s3_xid
--------
   2380
(1 row)
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT pg_current_snapshot() AS snapshot;
    snapshot
----------------
 2379:2381:2379
(1 row)
S1> COMMIT;
S2> SELECT id FROM acc ORDER BY id;
 id
----
  1
  2
  4
(3 rows)
S2> COMMIT;
S2> SELECT id FROM acc ORDER BY id;
 id
----
  1
  2
  3
  4
(4 rows)
```

`pg_current_snapshot()` вернул `2379:2381:2379`. Формат `xmin:xmax:xip`: всё до `2379` завершено; всё от `2381` ещё не началось; `2379` — выполняется (это транзакция S1, `xid = 2379`). Строку S3 (`xid = 2380`) S2 видит, потому что S3 зафиксировалась до снимка, а строку S1 — нет, даже после её `COMMIT`: снимок зафиксирован. После своего `COMMIT` S2 берёт новый снимок и видит все четыре строки.

## Уровни изоляции в PostgreSQL

| Уровень | Снимок | Аномалии, которые возможны |
|---|---|---|
| `READ COMMITTED` (умолчание) | новый на каждую команду | неповторяемое чтение, фантом, потерянное обновление, перекос записи |
| `REPEATABLE READ` | один на транзакцию | перекос записи (фантомы и неповторяемые чтения в PostgreSQL невозможны) |
| `SERIALIZABLE` | один на транзакцию + слежение за зависимостями | нет; возможны отказы `could not serialize access` (SQLSTATE 40001) — транзакцию нужно повторить |

`READ UNCOMMITTED` в PostgreSQL = `READ COMMITTED`. Уровень `REPEATABLE READ` реализован как **изоляция снимков** (snapshot isolation): она сильнее требований стандарта, но не равна сериализуемости, потому что допускает перекос записи ([модуль 08](../08-locking-and-isolation/advanced.ru.md)). `SERIALIZABLE` в PostgreSQL использует SSI (serializable snapshot isolation): к снимку добавляется слежение за опасными зависимостями чтение-запись, и при подозрении на цикл одна из транзакций отменяется.

> ⚠️ Проверить: утверждения о допустимых аномалиях по уровням взяты из документации PostgreSQL 17 («Transaction Isolation»); в этом модуле запуском проверены `READ UNCOMMITTED` = `READ COMMITTED`, умолчание и поведение снимка.

## Как повторять отменённые транзакции

Отказ сериализации — штатная ситуация, а не ошибка: приложение должно перехватить код `40001` (и `40P01` — взаимоблокировка) и **повторить всю транзакцию** с начала, потому что при повторе она может увидеть другое состояние:

```python
def run_in_tx(conn, work, retries=5):
    for attempt in range(retries):
        try:
            with conn.transaction():
                return work(conn)          # the whole unit of work is retried
        except SerializationFailure:       # SQLSTATE 40001
            continue
    raise RuntimeError("too many retries")
```

Повтор безопасен только если вся работа внутри транзакции повторяема: без внешних побочных эффектов (письма, платежи) внутри неё.

> ⚠️ Проверить: фрагмент иллюстрирует схему повтора и не запускался (нужен драйвер с исключением `SerializationFailure`, например `psycopg`, который не установлен).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [PostgreSQL 17: CREATE TABLE (DEFERRABLE constraints)](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: System Information Functions (pg_current_snapshot)](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-PG-SNAPSHOT)
- [SQLite: Transaction (BEGIN IMMEDIATE, locking)](https://www.sqlite.org/lang_transaction.html)
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Bernstein, Hadzilacos, Goodman. Concurrency Control and Recovery in Database Systems, 1987
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
