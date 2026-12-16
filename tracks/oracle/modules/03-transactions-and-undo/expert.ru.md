---
title: "Транзакции и undo: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции и undo: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Undo, redo и SCN

Каждое изменение пишет в undo прежнее значение, а в redo — как повторить и само изменение, и запись undo. Момент фиксации получает номер SCN (system change number). Запрос запоминает SCN своего начала и, встретив более новый блок, восстанавливает прежнюю версию из undo.

```sql
SELECT COUNT(*) AS active FROM v$transaction t JOIN v$session s ON t.addr = s.taddr
WHERE s.sid = SYS_CONTEXT('USERENV', 'SID');
UPDATE acc SET balance = balance + 1;
SELECT t.used_urec AS undo_records FROM v$transaction t JOIN v$session s ON t.addr = s.taddr
WHERE s.sid = SYS_CONTEXT('USERENV', 'SID');
ROLLBACK;
SELECT balance FROM acc;
```

```text
    ACTIVE
----------
         0

1 row updated.

UNDO_RECORDS
------------
           1

Rollback complete.

   BALANCE
----------
         0
```

Тем же механизмом работает flashback query — чтение «из прошлого»:

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER);
INSERT INTO acc VALUES (1, 100);
COMMIT;
-- a table that has just been created cannot be read "in the past" (ORA-01466)
BEGIN
  DBMS_SESSION.SLEEP(10);
END;
/
DECLARE
  v_scn  NUMBER;
  v_now  NUMBER;
  v_past NUMBER;
BEGIN
  SELECT current_scn INTO v_scn FROM v$database;
  UPDATE acc SET balance = 0 WHERE id = 1;
  COMMIT;
  SELECT balance INTO v_now FROM acc WHERE id = 1;
  SELECT balance INTO v_past FROM acc AS OF SCN v_scn WHERE id = 1;
  DBMS_OUTPUT.PUT_LINE('now=' || v_now || ' past=' || v_past);
END;
/
```

```text
Table created.

1 row created.

Commit complete.

PL/SQL procedure successfully completed.

now=0 past=100

PL/SQL procedure successfully completed.
```

Undo хранится не вечно: если нужную версию уже перезаписали, долгий запрос получает **ORA-01555 snapshot too old**. Лечат размер undo, `undo_retention` и сокращение долгих запросов; особенно провоцирует её выборка в цикле с частыми `COMMIT`.

Блокировки строк не лежат в отдельной таблице блокировок: признак хранится в самом блоке данных, поэтому их число не ограничено памятью и Oracle не укрупняет их до блокировки таблицы.

## Ошибка на `COMMIT`

```sql
CREATE TABLE d (id NUMBER CONSTRAINT d_pk PRIMARY KEY DEFERRABLE INITIALLY DEFERRED);
INSERT INTO d VALUES (1);
INSERT INTO d VALUES (1);
COMMIT;
SELECT COUNT(*) AS rows_left FROM d;
```

```text
Table created.

1 row created.

1 row created.

COMMIT
*
ERROR at line 1:
ORA-02091: transaction rolled back
ORA-00001: unique constraint (LEARN.D_PK) violated on table LEARN.D columns (ID)
Help: https://docs.oracle.com/error-help/db/ora-02091/

 ROWS_LEFT
----------
         0
```

Нарушение отложенного ограничения откатывает всю транзакцию.

## Справочник

| Оператор | Действие |
|---|---|
| `COMMIT`, `ROLLBACK` | конец транзакции |
| `SAVEPOINT s`, `ROLLBACK TO s` | частичный откат |
| `SET TRANSACTION ISOLATION LEVEL READ COMMITTED` | по умолчанию: снимок на начало **оператора** |
| `SET TRANSACTION ISOLATION LEVEL SERIALIZABLE` | снимок на начало транзакции |
| `SET TRANSACTION READ ONLY` | снимок и запрет изменений |
| `FOR UPDATE [NOWAIT \| WAIT n \| SKIP LOCKED]` | блокировка строк |
| `LOCK TABLE … IN EXCLUSIVE MODE` | блокировка таблицы, нужна редко |

| Блокировка | Что защищает |
|---|---|
| `TX` | транзакцию и изменённые ею строки |
| `TM` | таблицу от DDL и конфликтующих операций на время DML |

| Ошибка | Причина | Что делать |
|---|---|---|
| ORA-00054 | ресурс занят при `NOWAIT`/`WAIT` | повторить позже |
| ORA-00060 | deadlock | откатить и повторить |
| ORA-01555 | нет нужной версии в undo | короче запросы, больше undo |
| ORA-08177 | конфликт в `SERIALIZABLE` | повторить транзакцию |

Уровней `READ UNCOMMITTED` и `REPEATABLE READ` в Oracle нет.

## Подвохи

### Подвох 1. `SERIALIZABLE` допускает write skew

Правило «сумма не меньше 0»: обе транзакции видят 100 и снимают по 100 с **разных** строк. Конфликта по строке нет.

```text
A> SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
   -- ok
B> SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 100
B> SELECT SUM(balance) FROM acc;
   -- 100
A> UPDATE acc SET balance = balance - 100 WHERE id = 1;
   -- 1 row(s)
B> UPDATE acc SET balance = balance - 100 WHERE id = 2;
   -- 1 row(s)
A> COMMIT;
   -- ok
B> COMMIT;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- -100
```

Итог −100. Защита: `FOR UPDATE` на все строки, участвующие в правиле, или сводная строка, которую обе изменяют.

### Подвох 2. ORA-00060 не откатывает транзакцию

Отменён только оператор: прежние изменения и их блокировки на месте. Если приложение просто продолжит, оно зафиксирует половину операции.

### Подвох 3. DDL внутри транзакции

Фиксирует всё сделанное ранее (см. [модуль 02](../02-tables-and-data-types/advanced.ru.md)); «временная таблица посреди расчёта» разрывает транзакцию.

## Чек-лист code review

- [ ] Изменение по прочитанному значению защищено `FOR UPDATE`, условием в `UPDATE` или номером версии
- [ ] Транзакции короткие, внутри нет ожидания пользователя и сетевых вызовов
- [ ] Строки и таблицы блокируются в одном порядке
- [ ] ORA-00060 и ORA-08177 обрабатываются откатом и повтором
- [ ] Внешние ключи проиндексированы
- [ ] Правила по нескольким строкам не полагаются на `SERIALIZABLE`

## Вопросы с собеседований

**1. Блокирует ли `SELECT` обновление?**

<details><summary>Ответ</summary>

Нет (без `FOR UPDATE`): читает прежнюю версию из undo.

</details>

**2. Чем undo отличается от redo?**

<details><summary>Ответ</summary>

Undo — прежние значения для отката и согласованного чтения; redo — журнал изменений для восстановления.

</details>

**3. Какой уровень изоляции по умолчанию?**

<details><summary>Ответ</summary>

`READ COMMITTED`, согласованность на уровне оператора.

</details>

**4. Есть ли в Oracle грязное чтение?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Что такое SCN?**

<details><summary>Ответ</summary>

Монотонный номер, которым упорядочены изменения; снимок запроса задан SCN.

</details>

**6. Когда возникает ORA-01555?**

<details><summary>Ответ</summary>

Долгому запросу нужна версия, уже вытесненная из undo.

</details>

**7. Подвох: `SERIALIZABLE` в Oracle действительно сериализуемый?**

<details><summary>Ответ</summary>

Нет, это snapshot isolation: write skew возможен.

</details>

**8. Как Oracle решает deadlock?**

<details><summary>Ответ</summary>

Обнаруживает и отменяет один оператор с ORA-00060; откатывать транзакцию должно приложение.

</details>

**9. Зачем индекс по внешнему ключу?**

<details><summary>Ответ</summary>

Без него удаление и изменение ключа родителя блокирует таблицу потомка и сканирует её.

</details>

**10. Как сделать очередь на таблице?**

<details><summary>Ответ</summary>

`SELECT … FOR UPDATE SKIP LOCKED`: каждый обработчик берёт свободные строки.

</details>

**11. Укрупняет ли Oracle блокировки строк?**

<details><summary>Ответ</summary>

Нет: признак блокировки хранится в блоке.

</details>

## Шпаргалка

```text
readers never block writers (undo)
statement-level snapshot by default; SERIALIZABLE = transaction snapshot
SERIALIZABLE still allows write skew -> FOR UPDATE
NOWAIT / WAIT n / SKIP LOCKED
ORA-00060: rollback + retry; lock rows in one order
ORA-01555: long query, undo overwritten
index foreign keys
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
- [Database Concepts: Logical Storage Structures (undo segments)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
