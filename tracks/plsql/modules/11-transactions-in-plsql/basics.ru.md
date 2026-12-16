---
title: "Транзакции в PL/SQL: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции в PL/SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Исключения](../04-exceptions/basics.ru.md), [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/basics.ru.md) · **Время:** ~3 ч

Модуль о границах транзакций, конфликтах и повторах. Второй сеанс в примерах изображает автономная транзакция. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER NOT NULL CHECK (balance >= 0), version NUMBER DEFAULT 0 NOT NULL);
INSERT INTO acc (id, balance) VALUES (1, 100);
INSERT INTO acc (id, balance) VALUES (2, 50);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

Commit complete.
```

## Атомарность вызова

```sql
CREATE OR REPLACE PROCEDURE add_two IS
BEGIN
  UPDATE acc SET balance = balance + 1 WHERE id = 1;
  UPDATE acc SET balance = balance - 1000 WHERE id = 2;
END;
/
UPDATE acc SET balance = balance + 5 WHERE id = 1;
EXEC add_two
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

```text
Procedure created.

1 row updated.

BEGIN add_two; END;

*
ERROR at line 1:
ORA-02290: check constraint (LEARN.SYS_C008997) violated
ORA-06512: at "LEARN.ADD_TWO", line 4
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-02290/

        ID    BALANCE
---------- ----------
         1        105
         2         50

Rollback complete.
```

Процедура упала: её первое изменение отменено, а `UPDATE`, сделанный до вызова, остался. Транзакция не завершена.

## Перехват меняет всё

```sql
BEGIN
  UPDATE acc SET balance = balance + 1 WHERE id = 1;
  UPDATE acc SET balance = balance - 1000 WHERE id = 2;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE('swallowed: ' || SQLCODE);
END;
/
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

```text
swallowed: -2290

PL/SQL procedure successfully completed.

        ID    BALANCE
---------- ----------
         1        101
         2         50

Rollback complete.
```

Обработчик «проглотил» ошибку, и половина операции осталась в транзакции: при следующем `COMMIT` деньги начислятся без списания. Либо не ловите, либо пробрасывайте `RAISE`.

## `SAVEPOINT`

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_debits t_num := t_num(30, 500, 20);
BEGIN
  FOR i IN 1..v_debits.COUNT LOOP
    SAVEPOINT before_item;
    BEGIN
      UPDATE acc SET balance = balance + v_debits(i) WHERE id = 2;
      UPDATE acc SET balance = balance - v_debits(i) WHERE id = 1;
    EXCEPTION
      WHEN OTHERS THEN
        ROLLBACK TO before_item;
        DBMS_OUTPUT.PUT_LINE('item ' || i || ' skipped: ' || SQLCODE);
    END;
  END LOOP;
END;
/
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

```text
item 2 skipped: -2290

PL/SQL procedure successfully completed.

        ID    BALANCE
---------- ----------
         1         50
         2        100

Rollback complete.
```

Неудачный элемент отменён целиком, остальные сохранены.

## Что запомнить

- Границу задаёт вызывающий
- Перехват отменяет автоматический откат
- `SAVEPOINT` — частичный откат
- Deadlock отменяет оператор
- Повторяют всю транзакцию
- Автономная — только для журнала

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Transaction Processing and Control](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
