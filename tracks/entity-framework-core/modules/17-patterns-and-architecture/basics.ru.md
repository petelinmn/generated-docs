---
title: "Паттерны и архитектура: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Паттерны и архитектура: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [сохранение данных](../04-saving-data/basics.ru.md) и [транзакции](../10-transactions/basics.ru.md). Паттерны в общем виде — в треке [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md). Код: [Domain.cs](code/Examples/Domain.cs), [Ex01_AggregateAndRepository.cs](code/Examples/Ex01_AggregateAndRepository.cs).

## DbContext уже Unit of Work

Единица работы (Unit of Work) собирает изменения нескольких объектов и записывает их вместе. Именно это делает `DbContext`: изменения копятся в трекере, `SaveChanges` отправляет их одной транзакцией. Проверено счётчиком фиксаций: два репозитория поверх одного контекста, две корзины, один `SaveChanges` — одна фиксация (`TransactionCommitted` сработал `1` раз), в таблице `2` корзины.

`DbSet<T>` — это репозиторий: вход в запросы к типу и операции `Add`/`Remove`. Поэтому универсальный `IRepository<T>` с методами `GetAll`, `Add`, `Save` почти ничего не добавляет, а прячет `Include`, проекции и массовые операции.

## Репозиторий на агрегат

Оправданный репозиторий — не «на таблицу», а на корень агрегата, и говорит на языке предметной области:

```csharp
public interface ICartRepository
{
    Cart? Find(int id);
    IReadOnlyList<Cart> OpenCartsOf(string customer);
    void Add(Cart cart);
}
```

Что даёт такой интерфейс: запрос с `Include` написан один раз, вызывающий не знает про EF Core, в тестах репозиторий можно подменить. Фильтрация выполняется в базе: на запрос «корзины Ada» в трекере оказалась `1` корзина, а не все `3` (в варианте с `GetAll().Where(...)` — `3`).

## Агрегат с инвариантами

Агрегат (aggregate) — группа объектов, меняющаяся как единое целое через корень. Корень сам хранит правила:

```csharp
public void CheckOut()
{
    if (_lines.Count == 0) throw new InvalidOperationException("An empty cart cannot be checked out.");
    Status = CartStatus.CheckedOut;
}
```

Проверено: повторный `AddItem("book", ...)` объединяет строки (корзина из `book×1`, `book×2`, `pen×3` — `2` строки, `book` — `3` штуки, сумма `141`); нулевое количество, пустое оформление и добавление в уже оформленную корзину отклоняются.

## Как EF Core работает с закрытым состоянием

- **Закрытые сеттеры** (`private set`) EF Core использует при чтении из базы.
- **Закрытый конструктор без параметров** нужен EF Core для создания объекта.
- **Коллекция за полем:** публичное свойство отдаёт `IReadOnlyList`, а EF Core заполняет закрытое поле `_lines`: `HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field)`.
- **Только корень в `DbSet`:** строки доступны через агрегат; таблица `CartLines` задана через `ToTable`.

После записи и чтения в новом контексте корзина вернулась с `2` строками и статусом `CheckedOut`.

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md): спецификации, события, CQRS.
- [Связи](../05-relationships/basics.ru.md), [Транзакции](../10-transactions/basics.ru.md).
- [Предметно-ориентированное проектирование](../../../software-design/modules/11-domain-driven-design/overview.ru.md).

## Источники

- [Implementing the infrastructure persistence layer with Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field)
