---
title: "Транзакции"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 10-transactions
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Транзакции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Каждый `SaveChanges` уже выполняется в транзакции. Явная транзакция (`BeginTransaction`) нужна, когда в одну атомарную единицу входит несколько `SaveChanges`, `ExecuteUpdate` или сырой SQL. Для облачных баз добавляется стратегия выполнения: она повторяет единицу работы целиком при временных сбоях.

## Ключевые идеи

- **Неявная транзакция:** один `SaveChanges` — всё или ничего.
- **Явная:** `BeginTransaction()`, затем `Commit()` или `Rollback()`; без `Commit` при `Dispose` откат.
- **Точки сохранения:** `CreateSavepoint` / `RollbackToSavepoint`.
- **Общая транзакция:** `UseTransaction` для двух контекстов на одном соединении.
- **Уровни изоляции:** `BeginTransaction(IsolationLevel...)`; поддержка зависит от СУБД.
- **Стратегия выполнения:** `CreateExecutionStrategy().Execute(...)` повторяет всю единицу при временных ошибках.
- **`AutoTransactionBehavior`:** можно отключить неявную транзакцию, но тогда возможен частичный результат.

## Минимальный пример

```csharp
using var tx = context.Database.BeginTransaction();
context.Products.Add(a); context.SaveChanges();
context.Products.Where(p => p.Stock == 0).ExecuteDelete();
tx.Commit();   // both steps or neither
```

## Когда использовать и когда нет

- ✅ Явная транзакция — несколько шагов, которые должны быть атомарны.
- ✅ Стратегия выполнения — облачные базы с временными сбоями.
- ❌ Явная транзакция вокруг одного `SaveChanges`: он уже атомарен.
- ❌ Длинные транзакции с вызовами внешних сервисов: блокировки и таймауты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | неявная и явная транзакции, откат, `Commit` |
| [2. Продвинутая](advanced.ru.md) | точки сохранения, общая транзакция, изоляция, `AutoTransactionBehavior` |
| [3. Экспертная](expert.ru.md) | стратегии выполнения, подвохи повторов, `TransactionScope`, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [11 · Продвинутое моделирование](../11-advanced-modeling/overview.ru.md)
- Предыдущий модуль: [Конкурентный доступ](../09-concurrency/overview.ru.md)
- [PostgreSQL — транзакции и изоляция](../../../postgresql/overview.ru.md)
- [Microsoft SQL Server — транзакции и изоляция](../../../mssql/overview.ru.md)
- [Паттерны и архитектура](../17-patterns-and-architecture/overview.ru.md): Unit of Work, репозиторий, события после фиксации
- [Словарь трека](../../glossary.ru.md)
