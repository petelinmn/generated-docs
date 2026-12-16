---
title: "Транзакции и undo: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции и undo: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Таблицы и типы данных](../02-tables-and-data-types/basics.ru.md), [SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/basics.ru.md) · **Время:** ~4 ч

Модуль показывает на двух сеансах, что видит другой пользователь, кто кого ждёт и откуда берутся ошибки конкурентности. Протоколы с `A>` и `B>` получены скриптом с двумя соединениями; строка после `--` — ответ сервера. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Читатель не видит чужого и не ждёт

Транзакция начинается с первого изменяющего оператора и заканчивается `COMMIT` или `ROLLBACK`. Создадим таблицу `acc(id, balance)` с двумя счетами по 100.

```text
A> UPDATE acc SET balance = 50 WHERE id = 1;
   -- 1 row(s)
A> SELECT balance FROM acc WHERE id = 1;
   -- 50
B> SELECT balance FROM acc WHERE id = 1;
   -- 100
A> COMMIT;
   -- ok
B> SELECT balance FROM acc WHERE id = 1;
   -- 50
```

Сеанс `B` читает без ожидания и получает **старое** значение: оно восстановлено из undo. Новое он увидит после `COMMIT` сеанса `A`.

## Писатель ждёт писателя

```text
A> UPDATE acc SET balance = balance - 10 WHERE id = 1;
   -- 1 row(s)
B> UPDATE acc SET balance = balance - 10 WHERE id = 1;
   -- waits
A> COMMIT;
   -- ok
-- session B continues: 1 row(s)
B> COMMIT;
   -- ok
A> SELECT balance FROM acc WHERE id = 1;
   -- 30
```

Строку, изменённую незавершённой транзакцией, второй писатель изменить не может и ждёт. После `COMMIT` он работает уже с новым значением, поэтому оба списания учтены: 50 − 10 − 10 = 30.

## Блокировка заранее

```text
A> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
   -- 30
B> SELECT balance FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
   -- ORA-00054: Failed to acquire a lock
B> SELECT balance FROM acc WHERE id = 1 FOR UPDATE WAIT 1;
   -- ORA-00054: Failed to acquire a lock
B> SELECT id FROM acc ORDER BY id FOR UPDATE SKIP LOCKED;
   -- 2
B> ROLLBACK;
   -- ok
A> ROLLBACK;
   -- ok
```

`SELECT … FOR UPDATE` блокирует выбранные строки. `NOWAIT` и `WAIT n` не дают ждать бесконечно, `SKIP LOCKED` пропускает занятые — так делают очереди задач.

## Что запомнить

- Читатели и писатели не блокируют друг друга
- Писатели одной строки выстраиваются в очередь
- Снимок по умолчанию — на начало оператора
- `SERIALIZABLE` не защищает от write skew
- После ORA-00060 нужен откат
- Индекс по внешнему ключу убирает блокировку таблицы

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
- [Database Concepts: Logical Storage Structures (undo segments)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
