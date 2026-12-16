---
title: "Транзакции в PL/SQL"
lang: ru
track: plsql
kind: module
doc: overview
slug: 11-transactions-in-plsql
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции в PL/SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

Процедура не открывает и не закрывает транзакцию сама: она работает внутри транзакции вызывающего. Поэтому фиксирует тот, кто знает границу бизнес-операции. Необработанная ошибка отменяет изменения упавшего вызова, а перехваченная — нет. Для частичного отката служат `SAVEPOINT`, для независимой записи — автономная транзакция, для конфликтов — блокировки, версии строк и повтор.

## Ключевые идеи

- Границу задаёт вызывающий
- Перехват отменяет автоматический откат
- `SAVEPOINT` — частичный откат
- Deadlock отменяет оператор
- Повторяют всю транзакцию
- Автономная — только для журнала

## Минимальный пример

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER NOT NULL CHECK (balance >= 0), version NUMBER DEFAULT 0 NOT NULL);
INSERT INTO acc (id, balance) VALUES (1, 100);
INSERT INTO acc (id, balance) VALUES (2, 50);
COMMIT;
```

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

## Когда это нужно

- **Нужно:** любая логика, меняющая больше одной строки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | атомарность вызова, перехват, `SAVEPOINT` |
| [2. Продвинутая](advanced.ru.md) | блокировки, deadlock, `SKIP LOCKED`, версии |
| [3. Экспертная](expert.ru.md) | автономные транзакции, изоляция и повтор |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: динамический SQL](../10-dynamic-sql/overview.ru.md)
- [Следующий модуль: производительность](../12-performance/overview.ru.md)
- [SQL: транзакции и уровни изоляции](../../../sql/overview.ru.md)
- [Устройство баз данных: транзакции](../../../databases-internals/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
