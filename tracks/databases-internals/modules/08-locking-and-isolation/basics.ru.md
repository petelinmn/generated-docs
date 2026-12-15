---
title: "Блокировки и изоляция: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Блокировки и изоляция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MVCC](../07-mvcc/basics.ru.md), [Транзакции и ACID](../06-transactions-and-acid/basics.ru.md) · **Время:** ~2 ч

Версии строк ([MVCC](../07-mvcc/basics.ru.md)) избавляют читателей от ожидания, но писатели по-прежнему должны договариваться, кто меняет строку. Для этого служат **блокировки** (locks). Модуль строит менеджер блокировок на Python 3.14, затем исследует блокировки PostgreSQL 17.5 и показывает, как защититься от аномалий, которые изоляция снимков пропускает. Вывод скопирован из запуска.

## Два режима: разделяемая и исключительная

- **Разделяемая** (shared, S) блокировка нужна для чтения: её могут держать сразу несколько транзакций.
- **Исключительная** (exclusive, X) нужна для записи: пока она есть, никто другой не получит ни S, ни X.

Совместимы только S с S. Менеджер блокировок в модели:

```python
COMPAT = {("S", "S"): True, ("S", "X"): False, ("X", "S"): False, ("X", "X"): False}

class LockManager:
    """Shared (S) and exclusive (X) locks per item; waiting transactions form a wait-for graph."""
    def __init__(self):
        self.held = {}       # item -> {tx: mode}
        self.waits = {}      # tx -> set of transactions it waits for

    def request(self, tx, item, mode):
        holders = self.held.setdefault(item, {})
        blockers = {t for t, m in holders.items() if t != tx and not COMPAT[(m, mode)]}
        if blockers:
            self.waits[tx] = blockers
            return False                                     # the caller must wait
        self.waits.pop(tx, None)
        holders[tx] = "X" if "X" in (mode, holders.get(tx)) else "S"   # S -> X upgrade when alone
        return True

    def release_all(self, tx):
        """Strict 2PL: locks are released only at commit/abort."""
        for holders in self.held.values():
            holders.pop(tx, None)
        self.waits.pop(tx, None)

    def find_deadlock(self):
        """Return a cycle in the wait-for graph as a list of transactions, or None."""
        def dfs(node, path):
            if node in path:
                return path[path.index(node):]
            for nxt in sorted(self.waits.get(node, ())):
                cycle = dfs(nxt, path + [node])
                if cycle:
                    return cycle
            return None
        for start in sorted(self.waits):
            cycle = dfs(start, [])
            if cycle:
                return cycle
        return None
```

```python
# (class LockManager from above)
lm = LockManager()
print("T1 S(x):", lm.request("T1", "x", "S"))
print("T2 S(x):", lm.request("T2", "x", "S"), "  <- readers share")
print("T3 X(x):", lm.request("T3", "x", "X"), " <- a writer waits for both readers; waits-for:", sorted(lm.waits["T3"]))
lm.release_all("T1"); lm.release_all("T2")                       # commit of the readers
print("T3 X(x) again:", lm.request("T3", "x", "X"))
```

```text
T1 S(x): True
T2 S(x): True   <- readers share
T3 X(x): False  <- a writer waits for both readers; waits-for: ['T1', 'T2']
T3 X(x) again: True
```

Два читателя получили S одновременно, писатель X ждёт обоих (`waits-for: ['T1', 'T2']`). Когда читатели зафиксировались и освободили блокировки, писатель получил доступ.

## Двухфазная блокировка

Правило **двухфазной блокировки** (two-phase locking, 2PL): транзакция сначала только берёт блокировки (фаза роста), затем только отпускает (фаза сжатия); взяв после освобождения новую блокировку, она нарушила бы правило. Строгий вариант (**strict 2PL**), как в модели `release_all`, держит все блокировки до `COMMIT`/`ROLLBACK`: никто не прочитает незафиксированное. 2PL гарантирует сериализуемость, но платит ожиданиями: читатели и писатели блокируют друг друга. Поэтому PostgreSQL для чтения использует снимки ([модуль 07](../07-mvcc/basics.ru.md)), а блокировки оставляет для записи и явных запросов.

## Блокировки строк: `FOR UPDATE`

Чтобы прочитать строку **и гарантировать**, что никто её не изменит до конца транзакции, добавляют `FOR UPDATE`. Типичный случай — очередь задач: каждый обработчик берёт свою задачу.

```text
S1> BEGIN;
S1> SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED;
 id
----
  1
(1 row)
S2> BEGIN;
S2> SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED;
 id
----
  2
(1 row)
S3> SELECT id FROM jobs WHERE id = 1 FOR UPDATE NOWAIT;
ERROR:  could not obtain lock on row in relation "jobs"
S1> ROLLBACK;
S2> ROLLBACK;
```

`SKIP LOCKED` пропускает строки, заблокированные другими: S1 взял задачу 1, а S2 — следующую свободную, 2, и не ждал. `NOWAIT` вместо ожидания сразу возвращает ошибку `could not obtain lock on row`. Без этих слов второй обработчик встал бы в очередь на задаче 1.

## Где в PostgreSQL лежат блокировки

Обновим три строки и посмотрим представление `pg_locks`:

```text
S1> BEGIN;
S1> UPDATE jobs SET done = true WHERE id <= 3;
S2> SELECT locktype, relation::regclass AS rel, mode, granted FROM pg_locks
S2> WHERE pid = (SELECT pid FROM pg_stat_activity WHERE xact_start IS NOT NULL AND state = 'idle in transaction' AND query LIKE 'UPDATE jobs%')
S2> ORDER BY locktype, relation::regclass::text;
   locktype    |    rel    |       mode       | granted
---------------+-----------+------------------+---------
 relation      | jobs      | RowExclusiveLock | t
 relation      | jobs_pkey | RowExclusiveLock | t
 transactionid |           | ExclusiveLock    | t
 virtualxid    |           | ExclusiveLock    | t
(4 rows)
S1> ROLLBACK;
```

Тут нет трёх строк! PostgreSQL **не хранит блокировки строк в памяти**: признак блокировки записан в самой версии строки (`xmax`, [модуль 07](../07-mvcc/basics.ru.md)). Ожидающая транзакция ждёт не строку, а **завершения** транзакции-владельца (`transactionid`). В `pg_locks` видны только блокировки таблицы и индекса (`RowExclusiveLock` — обычная для `UPDATE`) и номер транзакции. Поэтому блокировка миллиона строк не расходует память менеджера блокировок.

## Блокировка таблицы и очередь

Даже обычный `SELECT` берёт на таблицу слабую блокировку `ACCESS SHARE`. Ей мешает только самая сильная, `ACCESS EXCLUSIVE`, которую запрашивает, например, `ALTER TABLE`. Сценарий с тремя сеансами:

```text
S1> BEGIN;
S1> SELECT count(*) FROM acc;
 count
-------
     2
(1 row)
S2> ALTER TABLE acc ADD COLUMN note text;
    -- S2 is waiting ...
S3> SELECT count(*) FROM acc;
    -- S3 is waiting ...
S1> COMMIT;
    -- S3 resumed:
 count
-------
     2
(1 row)
```

S1 читает таблицу в открытой транзакции. S2 хочет `ALTER TABLE` и ждёт S1. А S3 со **вторым простым `SELECT`** тоже ждёт: он встал в очередь **за** `ALTER`, хотя с S1 совместим. После `COMMIT` S1 выполнились сначала `ALTER`, потом `SELECT` S3. Вывод: длинная транзакция плюс миграция схемы способны остановить всю таблицу. Миграции выполняют с ограничением времени ожидания (`SET lock_timeout`), чтобы не вставать в очередь надолго.

## Консультативные блокировки

Иногда нужна блокировка не строки, а произвольного ресурса: «только один экземпляр сервиса выполняет задачу». Для этого есть **консультативные** (advisory) блокировки: PostgreSQL хранит числовой ключ, а смысл придаёт приложение.

```text
S1> SELECT pg_try_advisory_lock(42) AS got_it;
 got_it
--------
 t
(1 row)
S2> SELECT pg_try_advisory_lock(42) AS got_it;
 got_it
--------
 f
(1 row)
S1> SELECT pg_advisory_unlock(42);
 pg_advisory_unlock
--------------------
 t
(1 row)
S2> SELECT pg_try_advisory_lock(42) AS got_it;
 got_it
--------
 t
(1 row)
```

Первый сеанс получил блокировку 42, второй (`pg_try_advisory_lock`) — нет. После `pg_advisory_unlock` второй получил её.

## Что запомнить

- Блокировки S (чтение) и X (запись); совместимы только S с S.
- Строгая 2PL: блокировки держатся до конца транзакции; даёт сериализуемость ценой ожиданий.
- `FOR UPDATE` блокирует строки, `SKIP LOCKED` и `NOWAIT` избавляют от ожидания.
- Блокировки строк в PostgreSQL лежат в версии строки, а не в `pg_locks`.
- Ожидающий `ALTER TABLE` блокирует и последующие чтения: ставьте `lock_timeout`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL 17: Transaction Isolation (Serializable Isolation Level)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-SERIALIZABLE)
- [PostgreSQL 17: The SELECT command (The Locking Clause)](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL 17: The pg_locks view](https://www.postgresql.org/docs/17/view-pg-locks.html)
- [PostgreSQL 17: Lock Management settings (deadlock_timeout)](https://www.postgresql.org/docs/17/runtime-config-locks.html)
- Cahill, Röhm, Fekete. Serializable Isolation for Snapshot Databases, SIGMOD 2008
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
