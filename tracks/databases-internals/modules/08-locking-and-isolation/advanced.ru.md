---
title: "Блокировки и изоляция: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Блокировки и изоляция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Взаимная блокировка

Если транзакция T1 ждёт блокировку, которую держит T2, а T2 ждёт блокировку T1, они никогда не продолжат: это **взаимная блокировка** (deadlock). Менеджер строит **граф ожиданий** (wait-for graph) и ищет в нём цикл:

```python
# (class LockManager from above)
lm = LockManager()
lm.request("T1", "a", "X")
lm.request("T2", "b", "X")
print("T1 X(b):", lm.request("T1", "b", "X"))      # T1 waits for T2
print("deadlock?", lm.find_deadlock())
print("T2 X(a):", lm.request("T2", "a", "X"))      # T2 waits for T1: a cycle
print("deadlock?", lm.find_deadlock())
lm.release_all("T2")                                # the victim is aborted, its locks are freed
print("T1 X(b) retry:", lm.request("T1", "b", "X"), " deadlock?", lm.find_deadlock())
```

```text
T1 X(b): False
deadlock? None
T2 X(a): False
deadlock? ['T1', 'T2']
T1 X(b) retry: True  deadlock? None
```

После первого запроса T1 ждёт T2, но цикла нет. Когда T2 запросила блокировку T1, граф замкнулся: цикл `['T1', 'T2']`. Одну транзакцию (жертву) отменяют, её блокировки освобождаются, и вторая продолжает. В PostgreSQL то же самое между двумя сеансами:

```text
S1> BEGIN;
S2> BEGIN;
S1> UPDATE acc SET bal = bal - 10 WHERE id = 1;
S2> UPDATE acc SET bal = bal - 10 WHERE id = 2;
S1> UPDATE acc SET bal = bal + 10 WHERE id = 2;
    -- S1 is waiting ...
S2> UPDATE acc SET bal = bal + 10 WHERE id = 1;
    -- S1 resumed:
ERROR:  deadlock detected
DETAIL:  Process 22924 waits for ShareLock on transaction 2517; blocked by process 1912.
Process 1912 waits for ShareLock on transaction 2516; blocked by process 22924.
HINT:  See server log for query details.
CONTEXT:  while updating tuple (0,2) in relation "acc"
```

Каждая транзакция взяла по строке, затем потребовала строку соседа. PostgreSQL обнаружил цикл и отменил одну транзакцию (здесь ею оказалась S1): `ERROR: deadlock detected`, а в `DETAIL` описана цепочка ожидания. Вторая транзакция сразу продолжила (её `UPDATE` завершился после отмены S1). Номера процессов в сообщении меняются от запуска к запуску; какая из транзакций станет жертвой, заранее неизвестно.

Обнаружение не мгновенное: оно запускается, когда ожидание длится дольше `deadlock_timeout`:

```sql
SHOW deadlock_timeout; SHOW lock_timeout; SHOW max_locks_per_transaction;
```

```text
 deadlock_timeout
------------------
 1s
(1 row)

 lock_timeout
--------------
 0
(1 row)

 max_locks_per_transaction
---------------------------
 64
(1 row)
```

По умолчанию 1 секунда: так проверка цикла не тратит время при коротких ожиданиях. `lock_timeout = 0` значит «без ограничения».

**Как избегать.** Все транзакции берут блокировки в **одном порядке** (например, по возрастанию `id`): тогда цикл невозможен. Держите транзакции короткими. Приложение обязано повторять транзакцию после `deadlock detected` (SQLSTATE `40P01`).

## Перекос записи и как его предотвратить

Из [модуля 06](../06-transactions-and-acid/advanced.ru.md): две транзакции читают общее, пишут разное и вместе нарушают инвариант. Правило «хотя бы один врач дежурит». Оба врача дежурят; каждый проверяет, что дежурных двое, и снимает себя. Сначала `REPEATABLE READ`:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S2> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE id = 1;
S2> UPDATE doctors SET on_call = false WHERE id = 2;
S1> COMMIT;
S2> COMMIT;
S1> SELECT count(*) AS on_call_after FROM doctors WHERE on_call;
 on_call_after
---------------
             0
(1 row)
```

Обе транзакции видели двух дежурных и зафиксировали свои обновления разных строк — конфликта записи нет, — а в итоге дежурных **нет**. Инвариант нарушен. Тот же сценарий на `SERIALIZABLE`:

```text
S1> BEGIN ISOLATION LEVEL SERIALIZABLE;
S2> BEGIN ISOLATION LEVEL SERIALIZABLE;
S1> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S2> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE id = 1;
S2> UPDATE doctors SET on_call = false WHERE id = 2;
S1> COMMIT;
S2> COMMIT;
ERROR:  could not serialize access due to read/write dependencies among transactions
DETAIL:  Reason code: Canceled on identification as a pivot, during commit attempt.
HINT:  The transaction might succeed if retried.
S1> SELECT count(*) AS on_call_after FROM doctors WHERE on_call;
 on_call_after
---------------
             1
(1 row)
```

Вторая фиксация отклонена: `could not serialize access due to read/write dependencies among transactions`, `Canceled on identification as a pivot`. Остался один дежурный, и транзакцию можно повторить (теперь она увидит одного дежурного). PostgreSQL отслеживает зависимости «чтение-запись» между транзакциями (**SSI**, serializable snapshot isolation) и отменяет одну из них, если нашёл опасную структуру. Цена — возможные отказы и накладные расходы на слежение; повторять транзакции надо всегда.

Второй способ — **явная блокировка**: прочитать строки с `FOR UPDATE`, чтобы вторая транзакция дождалась первой:

```text
S1> BEGIN;
S1> SELECT id FROM doctors WHERE on_call ORDER BY id FOR UPDATE;
 id
----
  1
  2
(2 rows)
S2> BEGIN;
S2> SELECT id FROM doctors WHERE on_call ORDER BY id FOR UPDATE;
    -- S2 is waiting ...
S1> UPDATE doctors SET on_call = false WHERE id = 1;
S1> COMMIT;
    -- S2 resumed:
 id
----
  2
(1 row)
S2> COMMIT;
```

S2 на `FOR UPDATE` встал в очередь за S1. Когда S1 снял дежурство и зафиксировался, S2 продолжила и увидела **только врача 2**: условие `WHERE on_call` перепроверено на новой версии строки. Теперь она знает, что остался один дежурный, и сможет отказаться уходить. Это работает и на `READ COMMITTED`, без `SERIALIZABLE`, но требует, чтобы **все** конкурирующие транзакции блокировали одно и то же множество строк.

## Какой способ выбрать

| Способ | Плюсы | Минусы |
|---|---|---|
| `SERIALIZABLE` + повтор | не нужно угадывать, что блокировать; защищает от всех аномалий | возможны отказы; надо повторять |
| `FOR UPDATE` на проверяемых строках | предсказуемо, нет отказов сериализации | ожидания; легко забыть в одном из путей кода; не защищает от вставки новых строк |
| ограничения БД (`UNIQUE`, `EXCLUDE`, `CHECK`) | проверяются базой всегда | выражают не любой инвариант |
| консультативная блокировка на ключ | защищает произвольный инвариант, в том числе вставки | все обязаны брать её |

## Оптимистичная и пессимистичная блокировка

**Пессимистичная** — заблокировать заранее (`FOR UPDATE`): надёжно, но ждёт. **Оптимистичная** — не блокировать, а при записи проверить, что строка не менялась (столбец `version` или `UPDATE … WHERE id = ? AND version = ?`): если затронуто 0 строк, повторить. Оптимистичная лучше при редких конфликтах, пессимистичная — при частых.

## Чек-лист эксплуатации

- Блокировки берутся в едином порядке; транзакции короткие.
- Миграции выполняются с `lock_timeout` и повтором.
- Очередь задач: `FOR UPDATE SKIP LOCKED`.
- Инварианты на нескольких строках защищены `SERIALIZABLE` с повтором, явной блокировкой или ограничением.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL 17: Transaction Isolation (Serializable Isolation Level)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-SERIALIZABLE)
- [PostgreSQL 17: The SELECT command (The Locking Clause)](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL 17: The pg_locks view](https://www.postgresql.org/docs/17/view-pg-locks.html)
- [PostgreSQL 17: Lock Management settings (deadlock_timeout)](https://www.postgresql.org/docs/17/runtime-config-locks.html)
- Cahill, Röhm, Fekete. Serializable Isolation for Snapshot Databases, SIGMOD 2008
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
