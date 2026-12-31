---
title: "Транзакции и изоляция"
lang: ru
track: sql
kind: module
doc: overview
slug: 12-transactions-and-isolation
part: 2
levels: [1, 2, 3, 4]
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Транзакции и изоляция

🌐 **Русский** · [English](overview.en.md)

## Коротко

Транзакция объединяет команды в одно целое (ACID), а уровень изоляции определяет, какие эффекты параллельных транзакций вы увидите. В PostgreSQL по умолчанию `READ COMMITTED`: каждая команда видит свежие данные, поэтому возможны потерянные обновления; `REPEATABLE READ` даёт снимок, `SERIALIZABLE` ловит аномалии вроде write skew, но требует повторов. Блокировки (`FOR UPDATE`) и атомарные обновления решают гонки, а несогласованный порядок блокировок ведёт к deadlock.

## Ключевые идеи

- ACID: атомарность, согласованность, изолированность, долговечность.
- После ошибки транзакция PostgreSQL прервана до `ROLLBACK`; `SAVEPOINT` откатывает часть.
- `READ COMMITTED` (умолчание) — каждая команда видит свежие данные; `REPEATABLE READ` — снимок.
- Потерянное обновление лечат атомарным `SET x = x + n` или `SELECT ... FOR UPDATE`.
- Write skew ловит только `SERIALIZABLE`; транзакции с ошибкой сериализации повторяют.
- Deadlock — циклическое ожидание: блокируйте в едином порядке и держите транзакции короткими.
- `NOWAIT`, `SKIP LOCKED`, `lock_timeout` управляют ожиданием.

## Минимальный пример

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT balance FROM acc WHERE id = 1;     -- 100
S2> UPDATE acc SET balance = 200 WHERE id = 1;
S1> SELECT balance FROM acc WHERE id = 1;     -- still 100
```

## Когда применять, а когда нет

- ✅ Любые связанные изменения (перевод денег, заказ + позиции): одна транзакция.
- ✅ `SERIALIZABLE` + повтор, когда инвариант охватывает несколько строк.
- ❌ Длинные транзакции с ожиданием пользователя или внешнего вызова.
- ❌ «Прочитать, посчитать в коде, записать» без блокировки или атомарного `UPDATE`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | ACID, `BEGIN`/`COMMIT`/`ROLLBACK`, `SAVEPOINT`, уровни изоляции |
| [2. Продвинутая](advanced.ru.md) | потерянное обновление, `FOR UPDATE`, `NOWAIT`, `SKIP LOCKED` |
| [3. Экспертная](expert.ru.md) | write skew, `SERIALIZABLE`, deadlock, `lock_timeout` |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: планы запросов](../11-query-plans/overview.ru.md)
- [Следующий модуль: проектирование схемы](../13-schema-design/overview.ru.md)
- [Изменение данных](../05-data-modification/overview.ru.md)
- [Транзакции в Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Устройство баз данных](../../../databases-internals/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
- [04 · Транзакции (Go databases)](../../../go-databases/modules/04-transactions/overview.ru.md)
- [03 · Транзакции (Rust databases)](../../../rust-databases/modules/03-transactions/overview.ru.md)
