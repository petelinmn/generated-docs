---
title: "Транзакции в PL/SQL: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции в PL/SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что видит автономная транзакция

```sql
UPDATE acc SET balance = 777 WHERE id = 1;
DECLARE
  PROCEDURE look IS
    PRAGMA AUTONOMOUS_TRANSACTION;
    v NUMBER;
  BEGIN
    SELECT balance INTO v FROM acc WHERE id = 1;
    DBMS_OUTPUT.PUT_LINE('autonomous transaction sees ' || v);
    COMMIT;
  END;
BEGIN
  look;
END;
/
ROLLBACK;
```

```text
1 row updated.

autonomous transaction sees 100

PL/SQL procedure successfully completed.

Rollback complete.
```

Это отдельная транзакция: незафиксированные изменения вызывающей ей не видны, а её `COMMIT` не зависит от его исхода. Она годится для журнала ошибок, не для бизнес-данных.

## `SERIALIZABLE` и повтор

```sql
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
DECLARE
  v NUMBER;
  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    UPDATE acc SET balance = balance + 1 WHERE id = 2;
    COMMIT;
  END;
BEGIN
  SELECT balance INTO v FROM acc WHERE id = 2;
  other_session;
  UPDATE acc SET balance = v - 10 WHERE id = 2;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 80));
END;
/
ROLLBACK;
```

```text
Transaction set.

ORA-08177: can't serialize access for this transaction

PL/SQL procedure successfully completed.

Rollback complete.
```

Строка изменена после начала транзакции — ORA-08177. Правильная реакция — откатить и повторить **всю** транзакцию:

```sql
DECLARE
  e_serialize EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_serialize, -8177);
  v_attempt PLS_INTEGER := 0;

  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    UPDATE acc SET balance = balance + 1 WHERE id = 2;
    COMMIT;
  END;

  PROCEDURE debit(p_amount NUMBER) IS
    v NUMBER;
  BEGIN
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    SELECT balance INTO v FROM acc WHERE id = 2;
    IF v_attempt = 1 THEN
      other_session;  -- a concurrent change, only on the first attempt
    END IF;
    UPDATE acc SET balance = v - p_amount WHERE id = 2;
    COMMIT;
  END;
BEGIN
  LOOP
    v_attempt := v_attempt + 1;
    BEGIN
      debit(10);
      DBMS_OUTPUT.PUT_LINE('done on attempt ' || v_attempt);
      EXIT;
    EXCEPTION
      WHEN e_serialize THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('attempt ' || v_attempt || ' failed: ORA-08177');
        IF v_attempt >= 3 THEN RAISE; END IF;
    END;
  END LOOP;
END;
/
SELECT balance FROM acc WHERE id = 2;
```

```text
attempt 1 failed: ORA-08177
done on attempt 2

PL/SQL procedure successfully completed.

   BALANCE
----------
        42
```

Число повторов ограничено, а повторяется вся операция вместе с чтением: повтор одного `UPDATE` записал бы устаревшее значение.

## Ограничения `COMMIT`

`COMMIT` недоступен в триггере и в функции, вызванной из DML. DDL фиксирует неявно. По сети вызовы с `COMMIT` из распределённой транзакции тоже запрещены.

## Справочник

| Оператор | Что делает |
|---|---|
| `COMMIT` | фиксирует и снимает блокировки |
| `ROLLBACK` | отменяет всё |
| `SAVEPOINT x`, `ROLLBACK TO x` | частичный откат |
| `SET TRANSACTION ISOLATION LEVEL SERIALIZABLE` | снимок на всю транзакцию |
| `SET TRANSACTION READ ONLY` | согласованное чтение |
| `FOR UPDATE [NOWAIT, WAIT n, SKIP LOCKED]` | блокировка строк |
| `PRAGMA AUTONOMOUS_TRANSACTION` | независимая транзакция |

| Ошибка | Значение | Действие |
|---|---|---|
| ORA-00054 | ресурс занят | повторить позже |
| ORA-00060 | deadlock | откатить и повторить транзакцию |
| ORA-08177 | не сериализуется | откатить и повторить |
| ORA-01555 | снимок слишком старый | сократить запрос, увеличить undo |

## Подвохи

### Подвох 1. Перехват оставляет половину

См. пример с `swallow`: атомарность вызова работает только для **необработанной** ошибки.

### Подвох 2. После deadlock транзакция жива

Отменён лишь оператор; без `ROLLBACK` блокировки остаются.

### Подвох 3. `ROLLBACK TO` не освобождает ждущих

Сеанс, уже вставший в очередь на строку, может продолжать ждать конца всей транзакции.

## Чек-лист code review

- [ ] `COMMIT` делает только вызывающий верхнего уровня
- [ ] Нет обработчиков, оставляющих половину операции
- [ ] Частичный откат — через `SAVEPOINT`
- [ ] Строки блокируются в одном порядке
- [ ] Есть ограниченный повтор при ORA-00060 и ORA-08177
- [ ] Автономные транзакции только для журналов

## Вопросы с собеседований

**1. Кто должен делать `COMMIT`?**

<details><summary>Ответ</summary>

Код, знающий границу бизнес-операции.

</details>

**2. Что откатывается при необработанной ошибке процедуры?**

<details><summary>Ответ</summary>

Изменения этого вызова, а не вся транзакция.

</details>

**3. Что такое `SAVEPOINT`?**

<details><summary>Ответ</summary>

Отметка для частичного отката.

</details>

**4. Подвох: deadlock откатывает транзакцию?**

<details><summary>Ответ</summary>

Нет, только оператор.

</details>

**5. Что такое автономная транзакция?**

<details><summary>Ответ</summary>

Независимая транзакция внутри другой.

</details>

**6. Почему `COMMIT` в цикле опасен?**

<details><summary>Ответ</summary>

Теряется атомарность, возможны ORA-01555 и ORA-01002.

</details>

**7. Оптимистическая против пессимистической блокировки?**

<details><summary>Ответ</summary>

Проверка версии при записи против захвата строки заранее.

</details>

**8. Что делать при ORA-08177?**

<details><summary>Ответ</summary>

Повторить всю транзакцию.

</details>

**9. Зачем `SKIP LOCKED`?**

<details><summary>Ответ</summary>

Разбор очереди несколькими обработчиками.

</details>

**10. Как избежать deadlock?**

<details><summary>Ответ</summary>

Брать блокировки в одном порядке и держать транзакции короткими.

</details>

## Шпаргалка

```text
no COMMIT inside reusable code
unhandled error: the call is undone
handled error: you decide -> ROLLBACK TO / RAISE
retry the whole transaction (ORA-00060, ORA-08177)
autonomous = logging only
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Transaction Processing and Control](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
