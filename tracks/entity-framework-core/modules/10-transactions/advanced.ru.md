---
title: "Транзакции: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Транзакции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex02_Explicit.cs](code/Examples/Ex02_Explicit.cs), [Ex03_Behavior.cs](code/Examples/Ex03_Behavior.cs).

## Точки сохранения

```csharp
transaction.CreateSavepoint("after-keep");
// ... more work ...
transaction.RollbackToSavepoint("after-keep");
```

Откатывается только часть после точки: в примере остался `Keep`, а `Drop` — нет. EF Core сам использует точки сохранения внутри `SaveChanges`, если вызывается в уже открытой транзакции. Точки поддерживают не все провайдеры (SQLite и SQL Server — да).

## Общая транзакция для двух контекстов

```csharp
second.Database.UseTransaction(transaction.GetDbTransaction());
```

Оба контекста должны работать на одном соединении. Второй контекст видит незафиксированные данные первого: `Count(p => p.Name == "Shared") == 1`, после отката первого — ничего не осталось (проверено).

## AutoTransactionBehavior

| Значение | Поведение |
|---|---|
| `WhenNeeded` (по умолчанию) | `SaveChanges` открывает транзакцию, если команд больше одной |
| `Always` | всегда |
| `Never` | никогда: команды выполняются поодиночке |

Пример: сохраняем `Good` и `Bad` (неверная категория). По умолчанию — `DbUpdateException` и **0** добавленных. С `Never` — исключение и **1** добавленный: `Good` остался в базе. Отключать автотранзакцию стоит только вместе с явной.

## CurrentTransaction

`Database.CurrentTransaction` — `null` вне транзакции, объект внутри: `(False, True, False)`. Помогает во вспомогательных методах: «открыть транзакцию, если её ещё нет».

## Уровни изоляции

```csharp
context.Database.BeginTransaction(IsolationLevel.Serializable);
```

В примере все три уровня (`Serializable`, `ReadCommitted`, `ReadUncommitted`) запрошены без ошибки: SQLite принимает запрос, но реальную семантику определяет СУБД. В SQL Server и PostgreSQL уровни работают по-разному: подробности — в статьях по [PostgreSQL](../../../postgresql/overview.ru.md) и [SQL Server](../../../mssql/overview.ru.md).

> ⚠️ Проверить: как именно SQLite применяет `ReadCommitted`/`ReadUncommitted` (повышение до `Serializable`), описано по документации провайдера.

## Лучшие практики

- Транзакция короткая: без ввода-вывода внутри.
- Одна транзакция на единицу работы, границы — на уровне сервиса.
- `Commit` — только после успеха всех шагов.
- Для конкурентных изменений сочетайте транзакцию с [маркерами](../09-concurrency/basics.ru.md).

## Частые ошибки

- ❌ `AutoTransactionBehavior.Never` «для скорости» → ✅ частичный результат при ошибке.
- ❌ Общая транзакция для контекстов на разных соединениях → ✅ нужна `TransactionScope` или одно соединение.
- ❌ Ожидать одинаковой изоляции на разных СУБД → ✅ читайте документацию провайдера.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [PostgreSQL — транзакции и изоляция](../../../postgresql/overview.ru.md)
- [Microsoft SQL Server — транзакции и изоляция](../../../mssql/overview.ru.md)

## Источники

- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Connection Resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
