---
title: "Паттерны и архитектура: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Паттерны и архитектура: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) и [перехватчики](../16-interceptors-and-auditing/advanced.ru.md). Код: [Domain.cs](code/Examples/Domain.cs), [Ex01_AggregateAndRepository.cs](code/Examples/Ex01_AggregateAndRepository.cs), [Ex02_Cqrs.cs](code/Examples/Ex02_Cqrs.cs).

## Спецификации

Спецификация (specification) — объект с условием запроса: имя, повторное использование, отдельный тест. Условие хранится как `Expression`, поэтому EF Core переводит его в SQL ([внутреннее устройство](../15-internals/basics.ru.md)):

```csharp
var open = new Spec<Cart>(c => c.Status == CartStatus.Open);
var ofAda = new Spec<Cart>(c => c.Customer == "Ada");
IQueryable<Cart> query = open.And(ofAda).Apply(context.Carts);
```

Две спецификации склеиваются в одно условие (параметр второго выражения подменяется параметром первого): `WHERE "c"."Status" = 0 AND "c"."Customer" = 'Ada'`. Из трёх корзин (Ada открытая и оформленная, Linus открытая) вернулась одна — `Ada1`. Объединять через `Expression.Invoke` не стоит: не все провайдеры переводят вызов лямбды.

## Доменные события

Агрегат не знает про EF Core и не рассылает события сам: он складывает их в список (`CartCheckedOut` при `CheckOut`). Отдаёт события перехватчик **после** успешной фиксации:

```csharp
public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
{
    foreach (var entry in eventData.Context!.ChangeTracker.Entries<IEventSource>().ToList())
    {
        sink.AddRange(entry.Entity.Events);
        entry.Entity.ClearEvents();
    }
    return result;
}
```

Проверено: до `SaveChanges` получателю доставлено `0` событий, после — `1` (`Ada 90`: покупатель и сумма). Если запись не удалась, `SavedChanges` не вызывается и события не уходят.

## Разделение чтения и записи (CQRS)

Запись идёт через агрегат и репозиторий, чтение — мимо них. Экран-список читает не агрегат, а проекцию:

```csharp
context.Carts.AsNoTracking()
    .Select(c => new CartSummary(c.Id, c.Customer, c.Lines.Count));
```

Проверено: вернулись `(1, Ada, 2)` и `(2, Linus, 1)`, в трекере `0` сущностей, в SQL — подзапрос `COUNT(*)` вместо загрузки строк. См. [производительность](../13-performance/basics.ru.md).

## Dapper рядом с EF Core

Когда нужен ручной SQL (отчёты, сложные соединения), Dapper берёт соединение у EF Core:

```csharp
var connection = context.Database.GetDbConnection();
connection.Query<CartRow>("SELECT c.Id, c.Customer, COUNT(l.Id) AS Items FROM Carts c LEFT JOIN CartLines l ON l.CartId = c.Id GROUP BY c.Id, c.Customer");
```

Два нюанса из проверки. Во-первых, тип параметра конструктора записи должен совпасть с типом столбца: SQLite отдаёт целые как 64-битные, и `record CartSummary(int Id, string Customer, int Items)` даёт `InvalidOperationException: A parameterless default constructor or one matching signature (System.Int64 Id, ...) is required` — поэтому для Dapper заведён `CartRow(long Id, string Customer, long Items)`. Во-вторых, ручную команду можно включить в транзакцию EF Core, передав `tx.GetDbTransaction()`: при `Commit` итог `(3 корзины, 0 строк у корзины 2)`, при `Rollback` откатываются и EF-запись, и ручной `DELETE` — `(2 корзины, 1 строка)`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Сырой SQL](../12-raw-sql/advanced.ru.md), [производительность](../13-performance/advanced.ru.md).
- [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md).

## Источники

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [Using transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Dapper](https://github.com/DapperLib/Dapper)
- [Domain events: design and implementation](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
