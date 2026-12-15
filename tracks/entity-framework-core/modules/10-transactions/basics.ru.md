---
title: "Транзакции: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [сохранение данных](../04-saving-data/basics.ru.md). Код: [Ex02_Explicit.cs](code/Examples/Ex02_Explicit.cs).

## Неявная транзакция

Один вызов `SaveChanges()` выполняет все команды в одной транзакции: либо все, либо ни одной (проверено в [сохранении данных](../04-saving-data/advanced.ru.md)). Для одной операции этого достаточно.

## Явная транзакция

Нужна, когда атомарными должны быть несколько шагов: несколько `SaveChanges`, `ExecuteUpdate`, `ExecuteSql`.

```csharp
using var transaction = context.Database.BeginTransaction();
context.Products.Add(new Product { Name = "A", CategoryId = 1 });
context.SaveChanges();
context.Products.Add(new Product { Name = "B", CategoryId = 1 });
context.SaveChanges();
transaction.Commit();     // or transaction.Rollback()
```

Результаты запусков:

- внутри транзакции в базе видно 8 товаров, после `Rollback` — снова 6: откатились **оба** `SaveChanges`;
- после `Commit` — 8;
- если выйти без `Commit` (`Dispose`), транзакция откатывается: 6.

Привычка: `using var transaction`, `Commit()` — в самом конце успешного пути.

## Смешивание ExecuteUpdate и SaveChanges

```csharp
using var tx = context.Database.BeginTransaction();
context.Products.Where(p => p.Name == "Robot").ExecuteUpdate(s => s.SetProperty(p => p.Price, 1m));
chess.Stock = 0;
context.SaveChanges();
tx.Commit();
```

С `Commit`: цена `1`, остаток `0`. С `Rollback`: цена `25`, остаток `5` — отмена коснулась и массовой команды, и сохранения сущностей. Без явной транзакции `ExecuteUpdate` выполняется сразу и откату вместе с `SaveChanges` не подлежит ([сохранение данных](../04-saving-data/advanced.ru.md)).

## Частые ошибки

- ❌ Забыть `Commit` → ✅ транзакция откатится при `Dispose`.
- ❌ Оборачивать один `SaveChanges` в `BeginTransaction` → ✅ лишний код.
- ❌ Держать транзакцию открытой во время HTTP-вызова → ✅ держите её короткой.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [PostgreSQL — транзакции и изоляция](../../../postgresql/overview.ru.md)
- [Microsoft SQL Server — транзакции и изоляция](../../../mssql/overview.ru.md)

## Источники

- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Saving Data: Basic](https://learn.microsoft.com/en-us/ef/core/saving/basic)
