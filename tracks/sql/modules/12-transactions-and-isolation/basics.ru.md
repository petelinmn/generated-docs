---
title: "Транзакции и изоляция: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Транзакции и изоляция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Изменение данных](../05-data-modification/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 05](../05-data-modification/basics.ru.md) каждая команда изменения выполнялась отдельно, а в [модуле 11](../11-query-plans/basics.ru.md) запросы читали данные, которые никто не менял. В реальной системе работают одновременно десятки пользователей. К концу модуля читатель умеет:

- группировать команды в транзакцию и откатывать её целиком или частично (`SAVEPOINT`);
- выбирать уровень изоляции и знать, какие аномалии он допускает;
- защищаться от потерянного обновления и перекоса записи.

## Модель: банковская операция

**Транзакция** (transaction) — группа команд, которая выполняется как одно целое: перевод денег — это списание с одного счёта и зачисление на другой, и нельзя оставить только половину. Свойства **ACID** описывают, что гарантирует база. **Изоляция** (isolation) — степень, в которой одновременные транзакции «не видят» друг друга. Идеальная изоляция (последовательное выполнение) дорога, поэтому стандарт SQL определяет **уровни изоляции**: чем он выше, тем меньше аномалий и тем больше случаев, когда транзакцию придётся повторить. Аналогия — очередь в отделение банка: можно обслуживать клиентов по одному (строго, но медленно) или параллельно у нескольких окон (быстро, но нужны правила, чтобы два кассира не изменили один счёт вслепую).

```mermaid
sequenceDiagram
  participant S1 as session 1
  participant DB as database
  participant S2 as session 2
  S1->>DB: BEGIN, read balance
  S2->>DB: BEGIN, read balance
  S1->>DB: write, COMMIT
  S2->>DB: write, COMMIT
  Note over DB: isolation level decides what S2 sees and whether it fails
```

## Подготовка

В модуле используются две таблицы. `acc(id, owner, balance)` с ограничением `balance >= 0` хранит счета Ann (100) и Bob (50); `doctors(name, on_call)` — двух дежурных врачей, Alice и Bob. Эксперименты с двумя сеансами выполняются в двух одновременно открытых окнах `psql`, подключённых к одной базе: строки `S1>` и `S2>` — команды первого и второго окна в порядке выполнения, под ними — реальный вывод. Номера процессов и транзакций в сообщении о взаимоблокировке на другой машине будут другими.

```sql
CREATE TABLE acc (id int PRIMARY KEY, owner text, balance int CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 'Ann', 100), (2, 'Bob', 50);
CREATE TABLE doctors (name text PRIMARY KEY, on_call boolean NOT NULL);
INSERT INTO doctors VALUES ('Alice', true), ('Bob', true);
```

## BEGIN, COMMIT, ROLLBACK

Если одна из команд транзакции падает, транзакция в PostgreSQL переходит в состояние «прервана»: остальные команды отвергаются до `ROLLBACK`. Попытка списать 80 дважды с баланса 100 нарушает `CHECK`:

```sql
BEGIN;
UPDATE acc SET balance = balance - 80 WHERE id = 1;
UPDATE acc SET balance = balance - 80 WHERE id = 1;
SELECT balance FROM acc WHERE id = 1;
COMMIT;
SELECT balance FROM acc WHERE id = 1;
```

```text
ERROR:  new row for relation "acc" violates check constraint "acc_balance_check"
DETAIL:  Failing row contains (1, Ann, -60).
ERROR:  current transaction is aborted, commands ignored until end of transaction block
 balance
---------
     100
(1 row)
```

Обратите внимание: ошибка, затем «current transaction is aborted», и `COMMIT` откатил всё — баланс остался 100. Без явной транзакции каждая команда фиксируется сама (autocommit).

## SAVEPOINT

Точка сохранения позволяет откатить часть транзакции, не теряя остальное:

```sql
BEGIN;
UPDATE acc SET balance = balance - 30 WHERE id = 1;
SAVEPOINT s1;
UPDATE acc SET balance = balance - 999 WHERE id = 2;
ROLLBACK TO s1;
UPDATE acc SET balance = balance + 30 WHERE id = 2;
COMMIT;
SELECT * FROM acc ORDER BY id;
```

```text
ERROR:  new row for relation "acc" violates check constraint "acc_balance_check"
DETAIL:  Failing row contains (2, Bob, -949).
 id | owner | balance
----+-------+---------
  1 | Ann   |      70
  2 | Bob   |      80
(2 rows)
```

Неудачный `UPDATE ... - 999` откатили до `s1`, остальные изменения (минус 30 у Ann, плюс 30 у Bob) зафиксированы.

## Уровни изоляции

Стандарт SQL определяет четыре уровня по тому, каких аномалий они допускают. В PostgreSQL:

| Уровень | Dirty read | Non-repeatable read | Phantom | Serialization anomaly |
|---|---|---|---|---|
| `READ UNCOMMITTED` | нет (как `READ COMMITTED`) | возможен | возможен | возможна |
| `READ COMMITTED` (умолчание) | нет | возможен | возможен | возможна |
| `REPEATABLE READ` | нет | нет | нет | возможна |
| `SERIALIZABLE` | нет | нет | нет | нет |

Уровень по умолчанию:

```sql
SHOW transaction_isolation;
```

```text
 transaction_isolation
-----------------------
 read committed
(1 row)
```

### Грязное чтение невозможно

Сессия 1 изменила строку, но не зафиксировала; сессия 2 видит старое значение:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = 0 WHERE id = 1;
S2> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S1> ROLLBACK;
```

Даже явный `READ UNCOMMITTED` в PostgreSQL ведёт себя как `READ COMMITTED`:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = 0 WHERE id = 1;
S2> BEGIN ISOLATION LEVEL READ UNCOMMITTED;
S2> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> COMMIT;
S1> ROLLBACK;
```

### Read Committed: неповторяющееся чтение

Каждая команда видит данные, зафиксированные к её началу. Поэтому два одинаковых `SELECT` в одной транзакции могут дать разный результат:

```text
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> UPDATE acc SET balance = 200 WHERE id = 1;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     200
(1 row)
S1> COMMIT;
```

### Repeatable Read: снимок

Транзакция работает с единым снимком данных на момент первой команды:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> UPDATE acc SET balance = 200 WHERE id = 1;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S1> UPDATE acc SET balance = balance + 1 WHERE id = 1;
ERROR:  could not serialize access due to concurrent update
S1> ROLLBACK;
```

Второй `SELECT` по-прежнему показывает 100. А попытка изменить строку, которую другая транзакция уже изменила и зафиксировала, — ошибка сериализации: транзакцию нужно **повторить**. Фантомов на этом уровне в PostgreSQL тоже нет:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM acc;
 count
-------
     2
(1 row)
S2> INSERT INTO acc VALUES (3,'Cid',10);
S1> SELECT count(*) FROM acc;
 count
-------
     2
(1 row)
S1> COMMIT;
S1> SELECT count(*) FROM acc;
 count
-------
     3
(1 row)
```

## Сценарий: потерянное обновление и перекос записи

Два сеанса работают с одной базой: `S1>` — первое окно `psql`, `S2>` — второе, команды идут в порядке выполнения. Четыре эксперимента: потерянное обновление при «прочитал — посчитал — записал», его исправление через `SELECT ... FOR UPDATE`, перекос записи (write skew) на `REPEATABLE READ` и тот же сценарий на `SERIALIZABLE`.

```text
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     130
(1 row)
S2> BEGIN;
S2> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     130
(1 row)
S1> UPDATE acc SET balance = 100 + 10 WHERE id = 1;
S1> COMMIT;
S2> UPDATE acc SET balance = 100 + 20 WHERE id = 1;
S2> COMMIT;
S1> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     120
(1 row)
S1> UPDATE acc SET balance = 100 WHERE id = 1;
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
 balance 
---------
     100
(1 row)
S2> BEGIN;
S2> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
-- waits for S1 ...
S1> UPDATE acc SET balance = 100 + 10 WHERE id = 1;
S1> COMMIT;
-- S2: the waiting command now returns
 balance 
---------
     110
(1 row)
S2> UPDATE acc SET balance = 110 + 20 WHERE id = 1;
S2> COMMIT;
S1> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     130
(1 row)
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     1
(1 row)
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     1
(1 row)
S1> UPDATE doctors SET on_call = false WHERE name = 'Alice';
S2> UPDATE doctors SET on_call = false WHERE name = 'Bob';
S1> COMMIT;
S2> COMMIT;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     0
(1 row)
S1> UPDATE doctors SET on_call = true;
S1> BEGIN ISOLATION LEVEL SERIALIZABLE;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     2
(1 row)
S2> BEGIN ISOLATION LEVEL SERIALIZABLE;
S2> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE name = 'Alice';
S2> UPDATE doctors SET on_call = false WHERE name = 'Bob';
S1> COMMIT;
S2> COMMIT;
ERROR:  could not serialize access due to read/write dependencies among transactions
DETAIL:  Reason code: Canceled on identification as a pivot, during commit attempt.
HINT:  The transaction might succeed if retried.
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     1
(1 row)
```

### Разбор

- Эксперимент 1: оба сеанса прочитали 100, первый записал 110 и зафиксировал, второй записал 120. Итог 120: прибавка первого сеанса (+10) потеряна. На `READ COMMITTED` `UPDATE` не видит, что значение изменили после чтения.
- Эксперимент 2: `FOR UPDATE` блокирует строку. Второй сеанс ждёт (`waits for S1`), пока первый не сделает `COMMIT`, и затем читает уже новое значение 110. Итог 130 = 100 + 10 + 20: обе прибавки учтены.
- Эксперимент 3: оба врача проверили, что на дежурстве двое, и каждый снялся с дежурства. Сеансы изменили разные строки, конфликта записи нет, поэтому на `REPEATABLE READ` обе транзакции зафиксированы и на дежурстве осталось 0 врачей: инвариант «кто-то дежурит» нарушен.
- Эксперимент 4: на `SERIALIZABLE` вторая фиксация отклонена: `could not serialize access due to read/write dependencies among transactions`. Транзакцию нужно повторить; после повтора она увидит, что дежурный остался один. Итог 1 врач на дежурстве.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| перевод между счетами, заказ с несколькими строками | транзакция `BEGIN … COMMIT` | отдельные команды с автокоммитом |
| частичный откат в цикле или при ошибке одной строки | `SAVEPOINT` | откат всей транзакции |
| счётчик, баланс, прибавка | атомарный `UPDATE … SET x = x + 1` | «прочитал — посчитал — записал» в приложении |
| прочитать строку и затем изменить её | `SELECT … FOR UPDATE` | обычный `SELECT` на `READ COMMITTED` |
| согласованные отчёты за один момент | `REPEATABLE READ` | `READ COMMITTED`: два запроса увидят разные данные |
| инвариант по нескольким строкам (дежурные врачи) | `SERIALIZABLE` с повтором | `REPEATABLE READ`: перекос записи |
| очень долгая транзакция | избегать: держит блокировки и мешает очистке | транзакция на всю сессию пользователя |

Сравнение с аналогами: Уровни изоляции в разных СУБД устроены по-разному: по умолчанию в PostgreSQL и Oracle — `READ COMMITTED`, в MySQL (InnoDB) — `REPEATABLE READ`, а в SQL Server — `READ COMMITTED` с блокировками, если не включён режим версионирования ([диалекты](../15-dialects/basics.ru.md)). В PostgreSQL чтение не блокирует запись благодаря версиям строк (MVCC, [подробнее](../../../databases-internals/modules/07-mvcc/basics.ru.md)). Блокировки и изоляцию изнутри разбирает [трек о внутреннем устройстве БД](../../../databases-internals/modules/08-locking-and-isolation/basics.ru.md); распределённые транзакции — в [распределённых системах](../../../distributed-systems/overview.ru.md). В [MongoDB](../../../mongodb/overview.ru.md) многодокументные транзакции есть, но обычно операция над одним документом атомарна и без них.

## Попробуйте сами

1. Что произойдёт с командами после ошибки внутри транзакции, и чем закончится `COMMIT`?
2. Почему на `READ COMMITTED` два одинаковых `SELECT` в одной транзакции могут вернуть разное?
3. Чем `SERIALIZABLE` отличается от `REPEATABLE READ` в сценарии с дежурными врачами?

<details>
<summary>Ответы</summary>

1. Транзакция становится «прерванной»: команды отклоняются до `ROLLBACK`, а `COMMIT` откатывает всё (раздел «BEGIN, COMMIT, ROLLBACK»).
2. Каждая команда видит данные, зафиксированные к её началу; между двумя `SELECT` другой сеанс мог сделать `COMMIT` (раздел «Read Committed: неповторяемое чтение»).
3. `REPEATABLE READ` пропускает перекос записи: обе транзакции зафиксированы и дежурных 0. `SERIALIZABLE` отклоняет одну из них, и её нужно повторить (эксперименты 3 и 4 сценария).

</details>

## Итоги

- Транзакция группирует команды: всё выполняется или ничего; ошибка переводит её в прерванное состояние, `SAVEPOINT` позволяет откатить часть.
- ACID: атомарность, согласованность, изоляция, долговечность.
- `READ COMMITTED` (по умолчанию) видит данные на начало каждой команды; `REPEATABLE READ` — на начало транзакции; `SERIALIZABLE` исключает все аномалии ценой повторов.
- Потерянное обновление предотвращают атомарным `UPDATE` или `SELECT … FOR UPDATE`.
- Транзакции, отклонённые с ошибкой сериализации, нужно повторять.

**Дальше:** транзакции защищают данные при одновременной работе, но не определяют, как таблицы организованы. Как проектировать схему — в [модуле 13](../13-schema-design/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
