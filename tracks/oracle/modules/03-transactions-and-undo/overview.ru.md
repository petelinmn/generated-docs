---
title: "Транзакции и undo"
lang: ru
track: oracle
kind: module
doc: overview
slug: 03-transactions-and-undo
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Транзакции и undo

🌐 **Русский** · [English](overview.en.md)

## Коротко

Oracle хранит прежние значения в **undo** и строит из них согласованную картину: читатели не блокируют писателей, писатели — читателей. Запрос видит данные на момент своего начала, строки блокируются до конца транзакции, уровни изоляции — `READ COMMITTED` (по умолчанию) и `SERIALIZABLE`, который на деле является snapshot isolation и допускает write skew.

## Ключевые идеи

- Читатели и писатели не блокируют друг друга
- Писатели одной строки выстраиваются в очередь
- Снимок по умолчанию — на начало оператора
- `SERIALIZABLE` не защищает от write skew
- После ORA-00060 нужен откат
- Индекс по внешнему ключу убирает блокировку таблицы

## Минимальный пример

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

## Когда это нужно

- **Нужно:** любому, кто пишет код, меняющий общие данные.
- **Особенно:** деньги, остатки, бронирования, очереди.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | согласованное чтение, ожидание писателей, `FOR UPDATE` |
| [2. Продвинутая](advanced.ru.md) | deadlock, `SERIALIZABLE`, `READ ONLY`, внешние ключи |
| [3. Экспертная](expert.ru.md) | undo, SCN, flashback, write skew, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: таблицы и типы](../02-tables-and-data-types/overview.ru.md)
- [SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Устройство баз данных: MVCC](../../../databases-internals/modules/07-mvcc/overview.ru.md)
- [Устройство баз данных: блокировки и изоляция](../../../databases-internals/modules/08-locking-and-isolation/overview.ru.md)
- [PostgreSQL: транзакции](../../../postgresql/modules/06-transactions/overview.ru.md)
- [PL/SQL: курсоры](../../../plsql/modules/03-cursors/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
